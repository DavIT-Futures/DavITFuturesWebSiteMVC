using System.Web;

namespace davIT.Models
{
    /// <summary>
    /// Defines a contract for resolving the originating visitor IP address from an HTTP request.
    /// </summary>
    public interface IVisitorIpResolver
    {
        /// <summary>
        /// Extracts the client IP address from forwarded headers or remote connection metadata, returning a safe fallback when unavailable.
        /// </summary>
        /// <param name="request">The incoming HTTP request context.</param>
        /// <returns>The resolved IP address string or a fallback marker if resolution fails.</returns>
        string Resolve(HttpRequestBase request);
    }
}
