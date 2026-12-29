namespace davIT.Models
{
    /// <summary>
    /// Defines a contract for resolving page titles and brand metadata displayed across MVC website views.
    /// </summary>
    public interface ICompanyPageMetadataProvider
    {
        /// <summary>
        /// Gets the canonical brand name shown in page headers and footers.
        /// </summary>
        string BrandName { get; }

        /// <summary>
        /// Gets the formatted footer copyright label.
        /// </summary>
        string FooterText { get; }

        /// <summary>
        /// Resolves the page title for the specified controller action name.
        /// </summary>
        /// <param name="actionName">MVC action name (for example, <c>Index</c>, <c>About</c>, or <c>Contact</c>).</param>
        /// <returns>The formatted page title for the requested view.</returns>
        string GetPageTitle(string actionName);
    }
}
