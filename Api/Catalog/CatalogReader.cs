using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// Reads the shape of database objects from the catalog views, on the session of the caller.
/// The catalog shows a caller only the objects that caller holds a permission on, so what is
/// read is what the caller may reach.
/// </summary>
public static class CatalogReader
{
    #region Constants

    /// <summary>
    /// Class of an extended property set on an object or a column.
    /// </summary>
    private const byte ObjectOrColumnClass = 1;

    /// <summary>
    /// Class of an extended property set on a parameter.
    /// </summary>
    private const byte ParameterClass = 2;

    #endregion

    #region Methods

    /// <summary>
    /// Reads one object.
    /// </summary>
    /// <param name="connection">An open connection of the caller.</param>
    /// <param name="schemas">The exposed schemas; the first is the default one.</param>
    /// <param name="schema">Name of the schema of the object.</param>
    /// <param name="name">Name of the object.</param>
    /// <param name="commandTimeoutSeconds">Number of seconds the read may run.</param>
    /// <param name="cancellationToken">Token that cancels the read.</param>
    /// <returns>The object, or <c>null</c> when the caller can see none of that name.</returns>
    public static async Task<CatalogObject?> ReadAsync(
        SqlConnection connection,
        IReadOnlyList<string> schemas,
        string schema,
        string name,
        int commandTimeoutSeconds,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<CatalogObject> objects = await ReadCoreAsync(
            connection, schemas, schema, name, commandTimeoutSeconds, cancellationToken);

        return objects.Count == 0 ? null : objects[0];
    }

    /// <summary>
    /// Reads every object of the exposed schemas the caller can see.
    /// </summary>
    /// <param name="connection">An open connection of the caller.</param>
    /// <param name="schemas">The exposed schemas; the first is the default one.</param>
    /// <param name="commandTimeoutSeconds">Number of seconds the read may run.</param>
    /// <param name="cancellationToken">Token that cancels the read.</param>
    /// <returns>The objects, ordered by schema and name.</returns>
    public static Task<IReadOnlyList<CatalogObject>> ReadAllAsync(
        SqlConnection connection,
        IReadOnlyList<string> schemas,
        int commandTimeoutSeconds,
        CancellationToken cancellationToken)
    {
        return ReadCoreAsync(connection, schemas, null, null, commandTimeoutSeconds, cancellationToken);
    }

    /// <summary>
    /// Builds the batch that reads objects, their columns, parameters, primary keys and
    /// extended properties.
    /// </summary>
    /// <param name="schemaCount">Number of exposed schemas.</param>
    /// <param name="single">Whether the batch reads one named object.</param>
    /// <returns>The statement text.</returns>
    internal static string BuildStatement(int schemaCount, bool single)
    {
        string schemaList = string.Join(", ", Enumerable.Range(0, schemaCount)
            .Select(index => "@Schema" + index.ToString(CultureInfo.InvariantCulture)));
        string named = single
            ? """

                AND
                    SCH.[name] = @Schema
                AND
                    OBJ.[name] = @Name
                """
            : string.Empty;

        return $"""
            DECLARE @Objects TABLE
            (
                [object_id] INT NOT NULL PRIMARY KEY,
                [SchemaName] SYSNAME NOT NULL,
                [ObjectName] SYSNAME NOT NULL,
                [ObjectType] CHAR(2) NOT NULL,
                [modify_date] DATETIME NOT NULL
            );

            INSERT INTO
                @Objects ([object_id], [SchemaName], [ObjectName], [ObjectType], [modify_date])
            SELECT
                OBJ.[object_id],
                SCH.[name],
                OBJ.[name],
                OBJ.[type],
                OBJ.[modify_date]
            FROM
                [sys].[objects] OBJ
            JOIN
                [sys].[schemas] SCH
            ON
                SCH.[schema_id] = OBJ.[schema_id]
            WHERE
                OBJ.[type] In ('U', 'V', 'IF', 'TF', 'P')
            AND
                OBJ.[is_ms_shipped] = 0
            AND
                SCH.[name] In ({schemaList}){named};

            SELECT
                OBJ.[object_id],
                OBJ.[SchemaName],
                OBJ.[ObjectName],
                OBJ.[ObjectType],
                OBJ.[modify_date]
            FROM
                @Objects OBJ
            ORDER By
                OBJ.[SchemaName],
                OBJ.[ObjectName];

            SELECT
                COL.[object_id],
                COL.[column_id],
                COL.[name],
                TYP.[name] As [TypeName],
                COL.[max_length],
                COL.[precision],
                COL.[scale],
                COL.[is_nullable]
            FROM
                [sys].[columns] COL
            JOIN
                @Objects OBJ
            ON
                OBJ.[object_id] = COL.[object_id]
            LEFT JOIN
                [sys].[types] TYP
            ON
                TYP.[user_type_id] = COL.[system_type_id]
            ORDER By
                COL.[object_id],
                COL.[column_id];

            SELECT
                PRM.[object_id],
                PRM.[parameter_id],
                PRM.[name],
                TYP.[name] As [TypeName],
                PRM.[max_length],
                PRM.[precision],
                PRM.[scale],
                PRM.[is_output],
                PRM.[is_readonly]
            FROM
                [sys].[parameters] PRM
            JOIN
                @Objects OBJ
            ON
                OBJ.[object_id] = PRM.[object_id]
            LEFT JOIN
                [sys].[types] TYP
            ON
                TYP.[user_type_id] = PRM.[system_type_id]
            WHERE
                PRM.[parameter_id] > 0
            ORDER By
                PRM.[object_id],
                PRM.[parameter_id];

            SELECT
                IDX.[object_id],
                COL.[name]
            FROM
                [sys].[indexes] IDX
            JOIN
                @Objects OBJ
            ON
                OBJ.[object_id] = IDX.[object_id]
            JOIN
                [sys].[index_columns] IXC
            ON
                IXC.[object_id] = IDX.[object_id]
            AND
                IXC.[index_id] = IDX.[index_id]
            JOIN
                [sys].[columns] COL
            ON
                COL.[object_id] = IXC.[object_id]
            AND
                COL.[column_id] = IXC.[column_id]
            WHERE
                IDX.[is_primary_key] = 1
            AND
                IXC.[key_ordinal] > 0
            ORDER By
                IDX.[object_id],
                IXC.[key_ordinal];

            SELECT
                EXP.[major_id],
                EXP.[minor_id],
                EXP.[class],
                EXP.[name],
                CAST(EXP.[value] As NVARCHAR(4000)) As [value]
            FROM
                [sys].[extended_properties] EXP
            JOIN
                @Objects OBJ
            ON
                OBJ.[object_id] = EXP.[major_id]
            WHERE
                EXP.[class] In (1, 2);
            """;
    }

    /// <summary>
    /// Reads the objects the batch selects and assembles them.
    /// </summary>
    /// <param name="connection">An open connection of the caller.</param>
    /// <param name="schemas">The exposed schemas; the first is the default one.</param>
    /// <param name="schema">Name of the schema of the one object to read, or <c>null</c>.</param>
    /// <param name="name">Name of the one object to read, or <c>null</c>.</param>
    /// <param name="commandTimeoutSeconds">Number of seconds the read may run.</param>
    /// <param name="cancellationToken">Token that cancels the read.</param>
    /// <returns>The objects, ordered by schema and name.</returns>
    private static async Task<IReadOnlyList<CatalogObject>> ReadCoreAsync(
        SqlConnection connection,
        IReadOnlyList<string> schemas,
        string? schema,
        string? name,
        int commandTimeoutSeconds,
        CancellationToken cancellationToken)
    {
        bool single = schema is not null && name is not null;

        await using SqlCommand command = new SqlCommand(BuildStatement(schemas.Count, single), connection)
        {
            CommandTimeout = commandTimeoutSeconds
        };

        for (int index = 0; index < schemas.Count; index++)
        {
            command.Parameters.Add(new SqlParameter("@Schema" + index.ToString(CultureInfo.InvariantCulture), SqlDbType.NVarChar, 128)
            {
                Value = schemas[index]
            });
        }

        if (single)
        {
            command.Parameters.Add(new SqlParameter("@Schema", SqlDbType.NVarChar, 128) { Value = schema });
            command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 128) { Value = name });
        }

        List<ObjectRow> objects = new List<ObjectRow>();
        Dictionary<int, ObjectRow> byId = new Dictionary<int, ObjectRow>();

        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            ObjectRow row = new ObjectRow(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3).Trim(),
                reader.GetDateTime(4));
            objects.Add(row);
            byId[row.ObjectId] = row;
        }

        await reader.NextResultAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            byId[reader.GetInt32(0)].Columns.Add(new MemberRow(
                reader.GetInt32(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.GetInt16(4),
                reader.GetByte(5),
                reader.GetByte(6),
                reader.GetBoolean(7),
                false,
                false));
        }

        await reader.NextResultAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            byId[reader.GetInt32(0)].Parameters.Add(new MemberRow(
                reader.GetInt32(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.GetInt16(4),
                reader.GetByte(5),
                reader.GetByte(6),
                true,
                reader.GetBoolean(7),
                reader.GetBoolean(8)));
        }

        await reader.NextResultAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
            byId[reader.GetInt32(0)].PrimaryKey.Add(reader.GetString(1));

        await reader.NextResultAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            if (reader.IsDBNull(4))
                continue;

            (byte Class, int MinorId) owner = (reader.GetByte(2), reader.GetInt32(1));
            ObjectRow row = byId[reader.GetInt32(0)];

            if (!row.Properties.TryGetValue(owner, out Dictionary<string, string>? properties))
            {
                properties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                row.Properties[owner] = properties;
            }

            properties[reader.GetString(3)] = reader.GetString(4);
        }

        string defaultSchema = schemas[0];

        return objects.Select(row => row.ToCatalogObject(defaultSchema)).ToList();
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// A column or a parameter as the catalog returns it.
    /// </summary>
    /// <param name="Id">Ordinal of the member within its object.</param>
    /// <param name="Name">Name of the member.</param>
    /// <param name="TypeName">Name of the system type, or <c>null</c> when it has none.</param>
    /// <param name="MaxLength">Maximum length in bytes.</param>
    /// <param name="Precision">Precision of the type.</param>
    /// <param name="Scale">Scale of the type.</param>
    /// <param name="IsNullable">Whether a column accepts <c>NULL</c>.</param>
    /// <param name="IsOutput">Whether a parameter returns a value.</param>
    /// <param name="IsReadOnly">Whether a parameter takes a table.</param>
    private sealed record MemberRow(
        int Id,
        string Name,
        string? TypeName,
        short MaxLength,
        byte Precision,
        byte Scale,
        bool IsNullable,
        bool IsOutput,
        bool IsReadOnly);

    /// <summary>
    /// An object as the catalog returns it, with everything read for it.
    /// </summary>
    /// <param name="ObjectId">Identifier of the object.</param>
    /// <param name="Schema">Name of the schema.</param>
    /// <param name="Name">Name of the object.</param>
    /// <param name="Type">Type code of the object.</param>
    /// <param name="ModifiedOn">When the object was last altered.</param>
    private sealed record ObjectRow(int ObjectId, string Schema, string Name, string Type, DateTime ModifiedOn)
    {
        #region Fields

        /// <summary>
        /// Shared empty set of extended properties.
        /// </summary>
        private static readonly IReadOnlyDictionary<string, string> NoProperties = new Dictionary<string, string>();

        #endregion

        #region Properties

        /// <summary>
        /// Gets the columns read for the object.
        /// </summary>
        public List<MemberRow> Columns { get; } = new List<MemberRow>();

        /// <summary>
        /// Gets the parameters read for the object.
        /// </summary>
        public List<MemberRow> Parameters { get; } = new List<MemberRow>();

        /// <summary>
        /// Gets the names of the primary key columns read for the object.
        /// </summary>
        public List<string> PrimaryKey { get; } = new List<string>();

        /// <summary>
        /// Gets the extended properties read for the object, by the class and the ordinal of
        /// the member they are set on.
        /// </summary>
        public Dictionary<(byte Class, int MinorId), Dictionary<string, string>> Properties { get; } =
            new Dictionary<(byte Class, int MinorId), Dictionary<string, string>>();

        #endregion

        #region Methods

        /// <summary>
        /// Assembles the catalog object.
        /// </summary>
        /// <param name="defaultSchema">The schema an object name without a schema refers to.</param>
        /// <returns>The catalog object.</returns>
        public CatalogObject ToCatalogObject(string defaultSchema)
        {
            CatalogObjectKind kind = Type switch
            {
                "U" => CatalogObjectKind.Table,
                "V" => CatalogObjectKind.View,
                "IF" => CatalogObjectKind.InlineFunction,
                "TF" => CatalogObjectKind.MultiStatementFunction,
                _ => CatalogObjectKind.Procedure
            };

            IReadOnlyList<string> columnNames = SqlIdentifier.ToExposedNames(Columns.Select(column => column.Name));
            List<CatalogColumn> columns = new List<CatalogColumn>(Columns.Count);

            for (int index = 0; index < Columns.Count; index++)
            {
                MemberRow column = Columns[index];
                columns.Add(new CatalogColumn(
                    column.Name,
                    columnNames[index],
                    new CatalogType(column.TypeName, column.MaxLength, column.Precision, column.Scale),
                    column.IsNullable,
                    GetProperties(ObjectOrColumnClass, column.Id)));
            }

            IReadOnlyList<string> parameterNames = SqlIdentifier.ToExposedNames(
                Parameters.Select(parameter => parameter.Name.TrimStart('@')));
            List<CatalogParameter> parameters = new List<CatalogParameter>(Parameters.Count);

            for (int index = 0; index < Parameters.Count; index++)
            {
                MemberRow parameter = Parameters[index];
                parameters.Add(new CatalogParameter(
                    parameter.Name.TrimStart('@'),
                    parameterNames[index],
                    new CatalogType(parameter.TypeName, parameter.MaxLength, parameter.Precision, parameter.Scale),
                    parameter.IsOutput,
                    parameter.IsReadOnly,
                    GetProperties(ParameterClass, parameter.Id)));
            }

            return new CatalogObject(
                Schema, Name, kind, ModifiedOn, columns, parameters, PrimaryKey, GetProperties(ObjectOrColumnClass, 0), defaultSchema);
        }

        /// <summary>
        /// Gets the extended properties set on one member.
        /// </summary>
        /// <param name="propertyClass">Class of the properties.</param>
        /// <param name="minorId">Ordinal of the member; zero for the object itself.</param>
        /// <returns>The properties by name; empty when none are set.</returns>
        private IReadOnlyDictionary<string, string> GetProperties(byte propertyClass, int minorId)
        {
            return Properties.TryGetValue((propertyClass, minorId), out Dictionary<string, string>? properties)
                ? properties
                : NoProperties;
        }

        #endregion
    }

    #endregion
}
