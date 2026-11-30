using System;

namespace IversTales.Core
{
    /// <summary>Reads flags from the query string of the page that hosts the WebGL build.</summary>
    public static class UrlQuery
    {
        /// <summary>Query flag that turns on the low graphics mode, e.g. <c>index.html?graphics=low</c>.</summary>
        public const string LowGraphicsFlag = "graphics=low";

        /// <summary>True when <paramref name="url"/> has <paramref name="flag"/> (e.g. "graphics=low") in its query string.</summary>
        public static bool HasFlag(string url, string flag)
        {
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(flag)) return false;
            int query = url.IndexOf('?');
            if (query < 0) return false;
            int hash = url.IndexOf('#', query);
            string q = hash < 0 ? url.Substring(query + 1) : url.Substring(query + 1, hash - query - 1);
            foreach (string part in q.Split('&'))
                if (string.Equals(part, flag, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public static bool RequestsLowGraphics(string url) => HasFlag(url, LowGraphicsFlag);
    }
}
