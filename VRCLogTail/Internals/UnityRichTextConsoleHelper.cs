#if NETCOREAPP2_1_OR_GREATER
using System;
#endif  // NETCOREAPP2_1_OR_GREATER
using System.Globalization;


namespace VRCLogTail.Internals
{
    /// <summary>
    /// Provides a method to convert Unity rich text tags to ANSI escape sequences.
    /// </summary>
    internal static class UnityRichTextConsoleHelper
    {
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “aqua” (#00ffffff).
        /// </summary>
        public const string StartForegroundColorAqua = "\x1b[38;2;0;255;255m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “black” (#000000ff).
        /// </summary>
        public const string StartForegroundColorBlack = "\x1b[38;2;0;0;0m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “blue” (#0000ffff).
        /// </summary>
        public const string StartForegroundColorBlue = "\x1b[38;2;0;0;255m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “brown” (#a52a2aff).
        /// </summary>
        public const string StartForegroundColorBrown = "\x1b[38;2;165;42;42m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “cyan” (#00ffffff).
        /// </summary>
        public const string StartForegroundColorCyan = "\x1b[38;2;0;255;255m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “darkblue” (#0000a0ff).
        /// </summary>
        public const string StartForegroundColorDarkBlue = "\x1b[38;2;0;0;160m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “fuchsia” (#ff00ffff).
        /// </summary>
        public const string StartForegroundColorFuchsia = "\x1b[38;2;255;0;255m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “green” (#008000ff).
        /// </summary>
        public const string StartForegroundColorGreen = "\x1b[38;2;0;128;0m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “grey” (#808080ff).
        /// </summary>
        public const string StartForegroundColorGrey = "\x1b[38;2;128;128;128m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “lightblue” (#add8e6ff).
        /// </summary>
        public const string StartForegroundColorLightBlue = "\x1b[38;2;173;216;230m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “lime” (#00ff00ff).
        /// </summary>
        public const string StartForegroundColorLime = "\x1b[38;2;0;255;0m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “magenta” (#ff00ffff).
        /// </summary>
        public const string StartForegroundColorMagenta = "\x1b[38;2;255;0;255m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “maroon” (#800000ff).
        /// </summary>
        public const string StartForegroundColorMaroon = "\x1b[38;2;128;0;0m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “navy” (#000080ff).
        /// </summary>
        public const string StartForegroundColorNavy = "\x1b[38;2;0;0;128m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “olive” (#808000ff).
        /// </summary>
        public const string StartForegroundColorOlive = "\x1b[38;2;128;128;0m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “orange” (#ffa500ff).
        /// </summary>
        public const string StartForegroundColorOrange = "\x1b[38;2;255;165;0m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “purple” (#800080ff).
        /// </summary>
        public const string StartForegroundColorPurple = "\x1b[38;2;128;0;128m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “red” (#ff0000ff).
        /// </summary>
        public const string StartForegroundColorRed = "\x1b[38;2;255;0;0m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “silver” (#c0c0c0ff).
        /// </summary>
        public const string StartForegroundColorSilver = "\x1b[38;2;192;192;192m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “teal” (#008080ff).
        /// </summary>
        public const string StartForegroundColorTeal = "\x1b[38;2;0;128;128m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “white” (#ffffffff).
        /// </summary>
        public const string StartForegroundColorWhite = "\x1b[38;2;255;255;255m";
        /// <summary>
        /// ANSI escape sequence for the RGB foreground color corresponding to “yellow” (#ffff00ff).
        /// </summary>
        public const string StartForegroundColorYellow = "\x1b[38;2;255;255;0m";

        /// <summary>
        /// Replace rich text tags.
        /// </summary>
        /// <param name="richText">Rich text.</param>
        /// <returns>Replaced text.</returns>
        public static string ReplaceTags(string richText)
        {
            richText = RegexProvider.SupportedTagRegex.Replace(richText, match =>
            {
                if (match.Value[1] == '/')
                {
                    return match.Groups[1].Value.ToLowerInvariant() switch
                    {
                        // "b" => AnsiEscape.ResetBoldOrDim,
                        "b" => AnsiEscape.ResetReverse,
                        // "i" => AnsiEscape.ResetItalic,
                        "i" => AnsiEscape.ResetUnderline,
                        "size" => string.Empty,
                        "color" => AnsiEscape.ResetForegroundColor,
                        _ => match.Value,
                    };
                }

                switch (match.Groups[1].Value.ToLowerInvariant())
                {
                    case "b":
                        // return AnsiEscape.StartBold;
                        return AnsiEscape.StartReverse;
                    case "i":
                        // return AnsiEscape.StartItalic;
                        return AnsiEscape.StartUnderline;
                    case "size":
                        return string.Empty;
                    case "color":
                        var groups = match.Groups;
                        if (groups.Count < 2)
                        {
                            return match.Value;
                        }
                        var ansiColorString = GetAnsiColorString(groups[2].Value);
                        if (ansiColorString == null)
                        {
                            return match.Value;
                        }
                        return ansiColorString;
                    default:
                        return match.Value;
                }
            });

            return richText;
        }

        /// <summary>
        /// Converts color codes such as <c>red</c>, <c>#fff</c>, and <c>#ffffff</c> into ANSI escape sequences.
        /// </summary>
        /// <param name="colorValue">Color value string.</param>
        /// <returns>ANSI escape string.</returns>
        /// <remarks>
        /// <seealso href="https://docs.unity3d.com/2022.3/Documentation/Manual/StyledText.html"/>
        /// </remarks>
        private static string? GetAnsiColorString(string colorValue)
        {
            if (colorValue[0] == '#')
            {
#if NETCOREAPP2_1_OR_GREATER
                if (!int.TryParse(colorValue.AsSpan(1), NumberStyles.HexNumber, null, out var color))
#else
                if (!int.TryParse(colorValue, NumberStyles.HexNumber, null, out var color))
#endif  // NETCOREAPP2_1_OR_GREATER
                {
                    return null;
                }

                return colorValue.Length switch
                {
                    4 => AnsiEscape.CreateStartRgbForegroundColor3(color),
                    7 => AnsiEscape.CreateStartRgbForegroundColor6(color),
                    9 => AnsiEscape.CreateStartRgbForegroundColor8(color),
                    _ => null,
                };
            }
            else
            {
                return colorValue.ToLowerInvariant() switch
                {
                    "aqua" => StartForegroundColorAqua,
                    "black" => StartForegroundColorBlack,
                    "blue" => StartForegroundColorBlue,
                    "brown" => StartForegroundColorBrown,
                    "cyan" => StartForegroundColorCyan,
                    "darkblue" => StartForegroundColorDarkBlue,
                    "fuchsia" => StartForegroundColorFuchsia,
                    "green" => StartForegroundColorGreen,
                    "grey" => StartForegroundColorGrey,
                    "lightblue" => StartForegroundColorLightBlue,
                    "lime" => StartForegroundColorLime,
                    "magenta" => StartForegroundColorMagenta,
                    "maroon" => StartForegroundColorMaroon,
                    "navy" => StartForegroundColorNavy,
                    "olive" => StartForegroundColorOlive,
                    "orange" => StartForegroundColorOrange,
                    "purple" => StartForegroundColorPurple,
                    "red" => StartForegroundColorRed,
                    "silver" => StartForegroundColorSilver,
                    "teal" => StartForegroundColorTeal,
                    "white" => StartForegroundColorWhite,
                    "yellow" => StartForegroundColorYellow,
                    _ => null,
                };
            }
        }
    }
}
