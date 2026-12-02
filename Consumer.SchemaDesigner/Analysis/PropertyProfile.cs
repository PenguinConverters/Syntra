namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

/// <summary>
/// What every value of one property looked like across the entities analysed.
/// </summary>
public class PropertyProfile
{
    #region Fields

    private readonly long[] _counts = new long[Enum.GetValues<ValueKind>().Length];
    private readonly List<string> _samples = new List<string>();
    private HashSet<string>? _distinct = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="PropertyProfile"/> class.
    /// </summary>
    /// <param name="name">The property name as the source spells it.</param>
    public PropertyProfile(string name)
    {
        Name = name;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the property name as the source spells it.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the number of entities that carried the property, with or without a value.
    /// </summary>
    public long Present { get; private set; }

    /// <summary>
    /// Gets the number of entities whose property had no value.
    /// </summary>
    public long Nulls => _counts[(int)ValueKind.Null];

    /// <summary>
    /// Gets the number of entities whose property was an empty string.
    /// </summary>
    public long Empties => _counts[(int)ValueKind.Empty];

    /// <summary>
    /// Gets the number of entities whose property had a value.
    /// </summary>
    public long Values => Present - Nulls - Empties;

    /// <summary>
    /// Gets the kinds of value seen, leaving out missing and empty ones.
    /// </summary>
    public IReadOnlyList<ValueKind> Kinds
    {
        get
        {
            List<ValueKind> kinds = new List<ValueKind>();

            foreach (ValueKind kind in Enum.GetValues<ValueKind>())
            {
                if (kind != ValueKind.Null && kind != ValueKind.Empty && _counts[(int)kind] > 0)
                    kinds.Add(kind);
            }

            return kinds;
        }
    }

    /// <summary>
    /// Gets the fewest characters a value took as text, or <c>null</c> when no value was seen.
    /// </summary>
    public int? MinLength { get; private set; }

    /// <summary>
    /// Gets the most characters a value took as text.
    /// </summary>
    public int MaxLength { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a value held a character outside ASCII.
    /// </summary>
    public bool NonAscii { get; private set; }

    /// <summary>
    /// Gets the smallest whole or decimal number seen.
    /// </summary>
    public decimal? MinNumber { get; private set; }

    /// <summary>
    /// Gets the largest whole or decimal number seen.
    /// </summary>
    public decimal? MaxNumber { get; private set; }

    /// <summary>
    /// Gets the most digits a number had before the decimal point.
    /// </summary>
    public int MaxIntegerDigits { get; private set; }

    /// <summary>
    /// Gets the most digits a number had after the decimal point.
    /// </summary>
    public int MaxScale { get; private set; }

    /// <summary>
    /// Gets the smallest floating-point number seen.
    /// </summary>
    public double? MinReal { get; private set; }

    /// <summary>
    /// Gets the largest floating-point number seen.
    /// </summary>
    public double? MaxReal { get; private set; }

    /// <summary>
    /// Gets the earliest date seen.
    /// </summary>
    public DateTime? MinInstant { get; private set; }

    /// <summary>
    /// Gets the latest date seen.
    /// </summary>
    public DateTime? MaxInstant { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a date stated an offset from UTC other than zero.
    /// </summary>
    public bool AnyOffset { get; private set; }

    /// <summary>
    /// Gets the most digits a date had for the fraction of a second.
    /// </summary>
    public int MaxFractionDigits { get; private set; }

    /// <summary>
    /// Gets the number of values the provider delivered as text, whatever the text held.
    /// </summary>
    public long FromText { get; private set; }

    /// <summary>
    /// Gets the number of whole numbers the provider delivered as 64-bit integers.
    /// </summary>
    public long Wide { get; private set; }

    /// <summary>
    /// Gets the most bytes a binary value had.
    /// </summary>
    public int MaxBinaryLength { get; private set; }

    /// <summary>
    /// Gets the most values a multi-valued property carried at once.
    /// </summary>
    public int MaxElements { get; private set; }

    /// <summary>
    /// Gets the number of different values seen, or <c>null</c> when they were not all counted:
    /// values that are no candidate for a key, or more of them than the limit.
    /// </summary>
    public long? DistinctCount => _distinct?.Count;

    /// <summary>
    /// Gets a value indicating whether the same value was seen in two entities.
    /// </summary>
    public bool HasDuplicates { get; private set; }

    /// <summary>
    /// Gets a few of the values seen, as short text.
    /// </summary>
    public IReadOnlyList<string> Samples => _samples;

    #endregion

    #region Methods

    /// <summary>
    /// Gets the number of values of one kind.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The number of entities whose value was of that kind.</returns>
    public long Count(ValueKind kind)
    {
        return _counts[(int)kind];
    }

    /// <summary>
    /// Tells whether the property identified every entity analysed: present in each, never
    /// without a value, never the same twice.
    /// </summary>
    /// <param name="entityCount">The number of entities analysed.</param>
    /// <returns><c>true</c> if the property could serve as a key for these entities.</returns>
    public bool IsUnique(long entityCount)
    {
        return entityCount > 0 && Present == entityCount && Nulls == 0 && Empties == 0
            && _distinct is not null && !HasDuplicates;
    }

    /// <summary>
    /// Adds the value one entity carried.
    /// </summary>
    /// <param name="observation">What the value holds.</param>
    /// <param name="distinctLimit">The number of different values counted before counting stops.</param>
    /// <param name="sampleLimit">The number of values kept for a report.</param>
    public void Add(Observation observation, int distinctLimit, int sampleLimit)
    {
        Present++;
        _counts[(int)observation.Kind]++;

        if (observation.Kind == ValueKind.Null || observation.Kind == ValueKind.Empty)
            return;

        MinLength = MinLength is null ? observation.TextLength : Math.Min(MinLength.Value, observation.TextLength);
        MaxLength = Math.Max(MaxLength, observation.TextLength);
        NonAscii |= observation.NonAscii;

        if (observation.FromText)
            FromText++;

        if (observation.Wide)
            Wide++;

        switch (observation.Kind)
        {
            case ValueKind.Integer:
            case ValueKind.Decimal:
                MinNumber = MinNumber is null ? observation.Number : Math.Min(MinNumber.Value, observation.Number);
                MaxNumber = MaxNumber is null ? observation.Number : Math.Max(MaxNumber.Value, observation.Number);
                MaxIntegerDigits = Math.Max(MaxIntegerDigits, observation.IntegerDigits);
                MaxScale = Math.Max(MaxScale, observation.Scale);
                break;

            case ValueKind.Float:
                MinReal = MinReal is null ? observation.Real : Math.Min(MinReal.Value, observation.Real);
                MaxReal = MaxReal is null ? observation.Real : Math.Max(MaxReal.Value, observation.Real);
                break;

            case ValueKind.Date:
            case ValueKind.DateTime:
                MinInstant = MinInstant is null || observation.Instant < MinInstant ? observation.Instant : MinInstant;
                MaxInstant = MaxInstant is null || observation.Instant > MaxInstant ? observation.Instant : MaxInstant;
                AnyOffset |= observation.HasOffset;
                MaxFractionDigits = Math.Max(MaxFractionDigits, observation.FractionDigits);
                break;

            case ValueKind.Binary:
                MaxBinaryLength = Math.Max(MaxBinaryLength, observation.BinaryLength);
                break;

            case ValueKind.Array:
            case ValueKind.Json:
                MaxElements = Math.Max(MaxElements, observation.Elements);
                break;
        }

        if (_distinct is not null)
        {
            if (observation.Identity is null)
            {
                _distinct = null;
            }
            else if (!_distinct.Add(observation.Identity))
            {
                HasDuplicates = true;
            }
            else if (_distinct.Count > distinctLimit)
            {
                _distinct = null;
            }
        }

        if (observation.Sample is not null && _samples.Count < sampleLimit && !_samples.Contains(observation.Sample))
            _samples.Add(observation.Sample);
    }

    #endregion
}
