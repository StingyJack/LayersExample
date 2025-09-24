namespace LayersExample.Common
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Provides extension methods for common types.
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// Returns null if the string is null, empty, or consists only of white-space characters; otherwise, returns the original string.
        /// </summary>
        /// <param name="s">The string to check.</param>
        /// <returns>
        /// Null if <paramref name="s"/> is null, empty, or whitespace; otherwise, the original string.
        /// </returns>
        public static string NullIfWhitespace(this string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return null;
            }
            return s;
        }
    }
}
