#if NET9_0_OR_GREATER
#    define SUPPORT_GENERATED_REGEX_PROPERTY
#endif  // NET9_0_OR_GREATER
#if NET7_0_OR_GREATER
#    define SUPPORT_GENERATED_REGEX
#endif  // NET7_0_OR_GREATER

using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;


namespace VRCLogTail.Internals
{
    /// <summary>
    /// Provides some <see cref="Regex"/> instances.
    /// </summary>
#if SUPPORT_GENERATED_REGEX
    internal static partial class RegexProvider
#else
    internal static class RegexProvider
#endif  // SUPPORT_GENERATED_REGEX
    {
        /// <summary>
        /// Options for <see cref="Regex"/> instances.
        /// </summary>
        private const RegexOptions Options = RegexOptions.Compiled | RegexOptions.CultureInvariant;

        /// <summary>
        /// <see cref="Regex"/> pattern <see cref="string"/> to detect supported tag in rich text log.
        /// </summary>
        [StringSyntax(StringSyntaxAttribute.Regex)]
        private const string SupportedTagPattern = @"</?(b|i|size|color)(?:=([^>]+))?>";

        /// <summary>
        /// <see cref="Regex"/> instance to detect supported open tag in rich text log.
        /// </summary>
#if SUPPORT_GENERATED_REGEX_PROPERTY
        [GeneratedRegex(SupportedTagPattern, Options | RegexOptions.IgnoreCase)]
        public static partial Regex SupportedTagRegex { get; }
#elif SUPPORT_GENERATED_REGEX
        public static Regex SupportedTagRegex => GetSupportedTagRegex();
        /// <summary>
        /// Get <see cref="Regex"/> instance to detect supported open tag in rich text log.
        /// </summary>
        /// <returns><see cref="Regex"/> instance to detect supported open tag in rich text log.
        [GeneratedRegex(SupportedTagPattern, Options | RegexOptions.IgnoreCase)]
        private static partial Regex GetSupportedTagRegex();
#else
        public static Regex SupportedTagRegex => field ??= new Regex(SupportedTagPattern, Options | RegexOptions.IgnoreCase);
#endif  // SUPPORT_GENERATED_REGEX_PROPERTY
    }
}
