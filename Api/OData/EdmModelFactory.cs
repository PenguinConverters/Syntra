using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Csdl;
using Microsoft.OData.Edm.Vocabularies;
using Microsoft.OData.Edm.Vocabularies.V1;
using PenguinConverters.Syntra.Api.Catalog;

namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// Builds entity data models from database objects.
/// </summary>
public static class EdmModelFactory
{
    #region Constants

    /// <summary>
    /// Namespace of every type, function and action of the service.
    /// </summary>
    public const string Namespace = "Syntra";

    /// <summary>
    /// Name of the entity container of the service.
    /// </summary>
    public const string ContainerName = "Container";

    /// <summary>
    /// Name of the annotation term that states the HTTP method an action answers to.
    /// </summary>
    public const string HttpMethodTermName = "HttpMethod";

    #endregion

    #region Methods

    /// <summary>
    /// Builds the model the query options of a request for one object are parsed against.
    /// </summary>
    /// <param name="catalogObject">The object.</param>
    /// <returns>The model and the type of a row of the object in it.</returns>
    public static (IEdmModel Model, IEdmStructuredType Type) CreateQueryModel(CatalogObject catalogObject)
    {
        EdmModel model = new EdmModel();
        EdmComplexType type = new EdmComplexType(Namespace, catalogObject.TypeName);
        AddProperties(type, catalogObject);
        model.AddElement(type);

        return (model, type);
    }

    /// <summary>
    /// Builds the model that describes the whole service to a caller.
    /// </summary>
    /// <param name="objects">The objects the caller can see.</param>
    /// <param name="allowMultiStatementFunctions">
    /// Whether multi-statement table-valued functions are part of the service.
    /// </param>
    /// <returns>
    /// A model in which a table or a view with a key is an entity set, a table or a view without
    /// one and every table-valued function is a function returning a collection, and every
    /// stored procedure is an action.
    /// </returns>
    public static IEdmModel CreateServiceModel(IEnumerable<CatalogObject> objects, bool allowMultiStatementFunctions)
    {
        EdmModel model = new EdmModel();
        EdmEntityContainer container = new EdmEntityContainer(Namespace, ContainerName);
        model.AddElement(container);

        EdmTerm httpMethodTerm = new EdmTerm(
            Namespace, HttpMethodTermName, EdmCoreModel.Instance.GetString(false));
        model.AddElement(httpMethodTerm);

        HashSet<string> taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ContainerName,
            HttpMethodTermName
        };

        foreach (CatalogObject catalogObject in objects)
        {
            if (catalogObject.Kind == CatalogObjectKind.MultiStatementFunction && !allowMultiStatementFunctions)
                continue;

            if (!taken.Add(catalogObject.TypeName))
                continue;

            switch (catalogObject.Kind)
            {
                case CatalogObjectKind.Procedure:
                    AddAction(model, container, httpMethodTerm, catalogObject);
                    break;

                case CatalogObjectKind.Table or CatalogObjectKind.View when catalogObject.Key.Count > 0:
                    AddEntitySet(model, container, catalogObject);
                    break;

                default:
                    AddFunction(model, container, catalogObject);
                    break;
            }
        }

        return model;
    }

    /// <summary>
    /// Gets the reference to the primitive type a database type is described as.
    /// </summary>
    /// <param name="type">The database type.</param>
    /// <param name="isNullable">Whether the value may be absent.</param>
    /// <returns>The type reference, with length, precision and scale where the type has them.</returns>
    public static IEdmTypeReference GetTypeReference(CatalogType type, bool isNullable)
    {
        return type.EdmKind switch
        {
            EdmPrimitiveTypeKind.String => EdmCoreModel.Instance.GetString(
                type.MaxLength < 0, type.MaxLength < 0 ? null : type.MaxLength, type.IsUnicode, isNullable),
            EdmPrimitiveTypeKind.Decimal => EdmCoreModel.Instance.GetDecimal(type.Precision, type.Scale, isNullable),
            EdmPrimitiveTypeKind.Binary => EdmCoreModel.Instance.GetBinary(
                type.MaxLength < 0, type.MaxLength < 0 ? null : type.MaxLength, isNullable),
            _ => EdmCoreModel.Instance.GetPrimitive(type.EdmKind, isNullable)
        };
    }

    /// <summary>
    /// Adds the queryable columns of an object to a type as properties.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="catalogObject">The object.</param>
    /// <returns>The properties added, by the database name of their column.</returns>
    private static Dictionary<string, IEdmStructuralProperty> AddProperties(
        EdmStructuredType type,
        CatalogObject catalogObject)
    {
        Dictionary<string, IEdmStructuralProperty> properties =
            new Dictionary<string, IEdmStructuralProperty>(StringComparer.OrdinalIgnoreCase);

        foreach (CatalogColumn column in catalogObject.Columns)
        {
            if (!column.IsQueryable)
                continue;

            bool isKey = catalogObject.Key.Contains(column);
            properties[column.Name] = type.AddStructuralProperty(
                column.EdmName, GetTypeReference(column.Type, column.IsNullable && !isKey));
        }

        return properties;
    }

    /// <summary>
    /// Adds a table or a view with a key as an entity type and an entity set.
    /// </summary>
    /// <param name="model">The model.</param>
    /// <param name="container">The entity container.</param>
    /// <param name="catalogObject">The object.</param>
    private static void AddEntitySet(EdmModel model, EdmEntityContainer container, CatalogObject catalogObject)
    {
        EdmEntityType type = new EdmEntityType(Namespace, catalogObject.TypeName);
        Dictionary<string, IEdmStructuralProperty> properties = AddProperties(type, catalogObject);
        type.AddKeys(catalogObject.Key.Select(column => properties[column.Name]));
        model.AddElement(type);
        Describe(model, type, catalogObject.Description);

        container.AddEntitySet(catalogObject.TypeName, type);
    }

    /// <summary>
    /// Adds a table-valued function, or a table or view without a key, as a function returning a
    /// collection.
    /// </summary>
    /// <param name="model">The model.</param>
    /// <param name="container">The entity container.</param>
    /// <param name="catalogObject">The object.</param>
    private static void AddFunction(EdmModel model, EdmEntityContainer container, CatalogObject catalogObject)
    {
        EdmComplexType rowType = new EdmComplexType(Namespace, catalogObject.TypeName + "Row");
        AddProperties(rowType, catalogObject);
        model.AddElement(rowType);

        EdmCollectionTypeReference returnType = new EdmCollectionTypeReference(
            new EdmCollectionType(new EdmComplexTypeReference(rowType, false)));
        EdmFunction function = new EdmFunction(Namespace, catalogObject.TypeName, returnType, false, null, true);

        foreach (CatalogParameter parameter in catalogObject.Parameters)
        {
            if (!parameter.IsSupported)
                continue;

            if (parameter.IsRequired)
                function.AddParameter(parameter.EdmName, GetTypeReference(parameter.Type, true));
            else
                function.AddOptionalParameter(parameter.EdmName, GetTypeReference(parameter.Type, true));
        }

        model.AddElement(function);
        Describe(model, function, catalogObject.Description);
        container.AddFunctionImport(catalogObject.TypeName, function);
    }

    /// <summary>
    /// Adds a stored procedure as an action annotated with the HTTP method it answers to.
    /// </summary>
    /// <param name="model">The model.</param>
    /// <param name="container">The entity container.</param>
    /// <param name="httpMethodTerm">The term that states the HTTP method.</param>
    /// <param name="catalogObject">The object.</param>
    private static void AddAction(
        EdmModel model,
        EdmEntityContainer container,
        EdmTerm httpMethodTerm,
        CatalogObject catalogObject)
    {
        EdmAction action = new EdmAction(Namespace, catalogObject.TypeName, null);

        foreach (CatalogParameter parameter in catalogObject.Parameters)
        {
            if (parameter.IsSupported)
                action.AddParameter(parameter.EdmName, GetTypeReference(parameter.Type, true));
        }

        model.AddElement(action);
        Describe(model, action, catalogObject.Description);
        Annotate(model, action, httpMethodTerm, catalogObject.HttpMethod);
        container.AddActionImport(catalogObject.TypeName, action);
    }

    /// <summary>
    /// Annotates an element with its description.
    /// </summary>
    /// <param name="model">The model.</param>
    /// <param name="target">The element.</param>
    /// <param name="description">The description, or <c>null</c> to add none.</param>
    private static void Describe(EdmModel model, IEdmVocabularyAnnotatable target, string? description)
    {
        if (!string.IsNullOrWhiteSpace(description))
            Annotate(model, target, CoreVocabularyModel.DescriptionTerm, description);
    }

    /// <summary>
    /// Annotates an element with a text value, written with the element itself.
    /// </summary>
    /// <param name="model">The model.</param>
    /// <param name="target">The element.</param>
    /// <param name="term">The term of the annotation.</param>
    /// <param name="value">The value.</param>
    private static void Annotate(EdmModel model, IEdmVocabularyAnnotatable target, IEdmTerm term, string value)
    {
        EdmVocabularyAnnotation annotation = new EdmVocabularyAnnotation(target, term, new EdmStringConstant(value));
        annotation.SetSerializationLocation(model, EdmVocabularyAnnotationSerializationLocation.Inline);
        model.SetVocabularyAnnotation(annotation);
    }

    #endregion
}
