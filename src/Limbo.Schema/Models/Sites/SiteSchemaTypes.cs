using Limbo.Schema.Models.Articles;

namespace Limbo.Schema.Models.Sites;

/// <summary>
/// A <see cref="SitePage"/> of type <c>CollectionPage</c>.
/// </summary>
/// <seealso cref="SchemaCollectionPage"/>
/// <see href="https://schema.org/CollectionPage"/>
public sealed class SiteCollectionPage() : SitePage("CollectionPage") { }

/// <summary>
/// A <see cref="SitePage"/> of type <c>SearchResultsPage</c>.
/// </summary>
/// <seealso cref="SchemaSearchResultsPage"/>
/// <see href="https://schema.org/SearchResultsPage"/>
public sealed class SiteSearchResultsPage() : SitePage("SearchResultsPage") { }

/// <summary>
/// A <see cref="SiteOrganization"/> of type <c>ResearchOrganization</c>.
/// </summary>
/// <seealso cref="Organizations.SchemaResearchOrganization"/>
/// <see href="https://schema.org/ResearchOrganization"/>
public sealed class SiteResearchOrganization() : SiteOrganization("ResearchOrganization") { }

/// <summary>
/// A navigation element of the site, such as the main menu.
/// </summary>
/// <see href="https://schema.org/SiteNavigationElement"/>
public sealed class SchemaSiteNavigationElement() : SchemaCreativeWork("SiteNavigationElement") { }

/// <summary>
/// A scholarly article built on <see cref="SchemaArticle"/>. Named <c>Site*</c> so it does not clash with
/// <see cref="Articles.SchemaScholarlyArticle"/>.
/// </summary>
/// <see href="https://schema.org/ScholarlyArticle"/>
public sealed class SiteScholarlyArticle() : SchemaArticle("ScholarlyArticle") { }
