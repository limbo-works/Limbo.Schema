namespace Limbo.Schema.Models;

public class SchemaWebPage : SchemaCreativeWork {

    public new const string Type = "WebPage";

    #region Constructors

    public SchemaWebPage() : base(Type) { }

    protected SchemaWebPage(string type) : base(type) { }

    #endregion

    #region Static methods

    public static new SchemaWebPage Create() {
        return new SchemaWebPage();
    }

    #endregion

}

public class SchemaCollectionPage : SchemaWebPage {

    public new const string Type = "CollectionPage";

    public SchemaCollectionPage() : base(Type) { }

    public static new SchemaCollectionPage Create() => new();

}

public class SchemaSearchResultsPage : SchemaWebPage {

    public new const string Type = "SearchResultsPage";

    public SchemaSearchResultsPage() : base(Type) { }

    public static new SchemaSearchResultsPage Create() => new();

}

public class SchemaProfilePage : SchemaWebPage {

    public new const string Type = "ProfilePage";

    public SchemaProfilePage() : base(Type) { }

    public static new SchemaProfilePage Create() => new();

}