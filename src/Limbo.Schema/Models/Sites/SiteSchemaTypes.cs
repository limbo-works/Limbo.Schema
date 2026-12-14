using Limbo.Schema.Models.Articles;

namespace Limbo.Schema.Models.Sites;

public sealed class SiteCollectionPage() : SitePage("CollectionPage") { }

public sealed class SiteSearchResultsPage() : SitePage("SearchResultsPage") { }

public sealed class SiteResearchOrganization() : SiteOrganization("ResearchOrganization") { }

public sealed class SchemaSiteNavigationElement() : SchemaCreativeWork("SiteNavigationElement") { }

public sealed class SchemaScholarlyArticle() : SchemaArticle("ScholarlyArticle") { }
