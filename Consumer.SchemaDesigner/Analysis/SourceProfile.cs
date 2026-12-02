using PenguinConverters.Syntra.Core.Entities;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

/// <summary>
/// What the entities of one source looked like: a profile of every property, and how well a
/// stated key told the entities apart.
/// </summary>
public class SourceProfile
{
    #region Constants

    /// <summary>
    /// Separates the values of a key made of several properties.
    /// </summary>
    private const char KeySeparator = '\u001F';

    #endregion

    #region Fields

    private readonly Dictionary<string, PropertyProfile> _byName = new Dictionary<string, PropertyProfile>(StringComparer.OrdinalIgnoreCase);
    private readonly List<PropertyProfile> _properties = new List<PropertyProfile>();
    private readonly int _distinctLimit;
    private readonly int _sampleLimit;
    private readonly string[] _keyProperties;
    private HashSet<string>? _keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SourceProfile"/> class.
    /// </summary>
    /// <param name="keyProperties">
    /// The properties that are stated to identify an entity together; empty when no key is stated.
    /// </param>
    /// <param name="distinctLimit">The number of different values counted before counting stops.</param>
    /// <param name="sampleLimit">The number of values of a property kept for a report.</param>
    public SourceProfile(IEnumerable<string> keyProperties, int distinctLimit, int sampleLimit)
    {
        _keyProperties = keyProperties.ToArray();
        _distinctLimit = distinctLimit;
        _sampleLimit = sampleLimit;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the number of entities analysed.
    /// </summary>
    public long EntityCount { get; private set; }

    /// <summary>
    /// Gets the number of entities the source reported as deleted, which carry a key and nothing
    /// to analyse.
    /// </summary>
    public long DeletedCount { get; private set; }

    /// <summary>
    /// Gets the profiles of the properties, in the order the properties were first seen.
    /// </summary>
    public IReadOnlyList<PropertyProfile> Properties => _properties;

    /// <summary>
    /// Gets the number of entities that lacked a value for a property of the stated key.
    /// </summary>
    public long KeyMissing { get; private set; }

    /// <summary>
    /// Gets the number of entities whose stated key had been seen before.
    /// </summary>
    public long KeyDuplicates { get; private set; }

    /// <summary>
    /// Gets a value indicating whether every entity was checked against the stated key.
    /// </summary>
    public bool KeyChecked => _keyProperties.Length > 0 && _keys is not null;

    #endregion

    #region Methods

    /// <summary>
    /// Finds the profile of a property.
    /// </summary>
    /// <param name="name">The property name, matched without regard to case.</param>
    /// <returns>The profile, or <c>null</c> when no entity carried the property.</returns>
    public PropertyProfile? Find(string name)
    {
        return _byName.TryGetValue(name, out PropertyProfile? profile) ? profile : null;
    }

    /// <summary>
    /// Adds one entity to the profile.
    /// </summary>
    /// <param name="entity">The entity.</param>
    public void Add(IEntity entity)
    {
        if (entity.State == EntityState.Deleted)
        {
            DeletedCount++;
            return;
        }

        EntityCount++;

        string?[] key = new string?[_keyProperties.Length];

        foreach (KeyValuePair<string, object?> property in entity.Properties)
        {
            if (!_byName.TryGetValue(property.Key, out PropertyProfile? profile))
            {
                profile = new PropertyProfile(property.Key);
                _byName.Add(property.Key, profile);
                _properties.Add(profile);
            }

            Observation observation = ValueClassifier.Classify(property.Value);
            profile.Add(observation, _distinctLimit, _sampleLimit);

            for (int index = 0; index < _keyProperties.Length; index++)
            {
                if (string.Equals(_keyProperties[index], property.Key, StringComparison.OrdinalIgnoreCase))
                    key[index] = observation.Identity;
            }
        }

        if (_keyProperties.Length == 0 || _keys is null)
            return;

        if (key.Any(part => part is null))
        {
            KeyMissing++;
        }
        else if (!_keys.Add(string.Join(KeySeparator, key)))
        {
            KeyDuplicates++;
        }
        else if (_keys.Count > _distinctLimit)
        {
            _keys = null;
        }
    }

    #endregion
}
