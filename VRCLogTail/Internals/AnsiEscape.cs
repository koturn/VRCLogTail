#if NET6_0_OR_GREATER
using System;
#endif  // NET6_0_OR_GREATER


namespace VRCLogTail.Internals
{
    /// <summary>
    /// Provides ANSI escape strings and related methods.
    /// </summary>
    internal static class AnsiEscape
    {
        /// <summary>
        /// ANSI escape sequence that resets all styles and colors.
        /// </summary>
        public const string ResetStylesAndColors = "\x1b[0m";
        /// <summary>
        /// The ANSI escape sequence that starts bold text.
        /// </summary>
        public const string StartBold = "\x1b[1m";
        /// <summary>
        /// The ANSI escape sequence that starts dim text.
        /// </summary>
        public const string StartDim = "\x1b[2m";
        /// <summary>
        /// The ANSI escape sequence that starts italic text.
        /// </summary>
        public const string StartItalic = "\x1b[3m";
        /// <summary>
        /// The ANSI escape sequence that starts underline.
        /// </summary>
        public const string StartUnderline = "\x1b[4m";
        /// <summary>
        /// The ANSI escape sequence that starts blink.
        /// </summary>
        public const string StartBlink = "\x1b[5m";
        /// <summary>
        /// The ANSI escape sequence that starts fast blink.
        /// </summary>
        public const string StartFastBlink = "\x1b[6m";
        /// <summary>
        /// The ANSI escape sequence that starts reverse.
        /// </summary>
        public const string StartReverse = "\x1b[7m";
        /// <summary>
        /// The ANSI escape sequence that starts conceal.
        /// </summary>
        public const string StartConceal = "\x1b[8m";
        /// <summary>
        /// The ANSI escape sequence that starts strikethrough.
        /// </summary>
        public const string StartStrikethrough = "\x1b[9m";
        /// <summary>
        /// The ANSI escape sequence that resets bold or dim.
        /// </summary>
        public const string ResetBoldOrDim = "\x1b[22m";
        /// <summary>
        /// The ANSI escape sequence that resets italic.
        /// </summary>
        public const string ResetItalic = "\x1b[23m";
        /// <summary>
        /// The ANSI escape sequence that resets underline.
        /// </summary>
        public const string ResetUnderline = "\x1b[24m";
        /// <summary>
        /// The ANSI escape sequence that resets blink.
        /// </summary>
        public const string ResetBlink = "\x1b[25m";
        /// <summary>
        /// The ANSI escape sequence that resets fast blink.
        /// </summary>
        public const string ResetFastBlink = "\x1b[26m";
        /// <summary>
        /// The ANSI escape sequence that resets reverse.
        /// </summary>
        public const string ResetReverse = "\x1b[27m";
        /// <summary>
        /// The ANSI escape sequence that resets conceal.
        /// </summary>
        public const string ResetConceal = "\x1b[28m";
        /// <summary>
        /// The ANSI escape sequence that resets strikethrough.
        /// </summary>
        public const string ResetStrikethrough = "\x1b[29m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to black in the 8-color palette.
        /// </summary>
        public const string StartForegroundBlack = "\x1b[30m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to red in the 8-color palette.
        /// </summary>
        public const string StartForegroundRed = "\x1b[31m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to green in the 8-color palette.
        /// </summary>
        public const string StartForegroundGreen = "\x1b[32m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to yellow in the 8-color palette.
        /// </summary>
        public const string StartForegroundYellow = "\x1b[33m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to blue in the 8-color palette.
        /// </summary>
        public const string StartForegroundBlue = "\x1b[34m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to megenta in the 8-color palette.
        /// </summary>
        public const string StartForegroundMagenta = "\x1b[35m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to cyan in the 8-color palette.
        /// </summary>
        public const string StartForegroundCyan = "\x1b[36m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to white in the 8-color palette.
        /// </summary>
        public const string StartForegroundWhite = "\x1b[37m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to bold/bright black in the 8-color palette.
        /// </summary>
        public const string StartForegroundBrightBlack = "\x1b[90m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to bold/bright red in the 8-color palette.
        /// </summary>
        public const string StartForegroundBrightRed = "\x1b[91m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to bold/bright green in the 8-color palette.
        /// </summary>
        public const string StartForegroundBrightGreen = "\x1b[92m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to bold/bright yellow in the 8-color palette.
        /// </summary>
        public const string StartForegroundBrightYellow = "\x1b[93m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to bold/bright blue in the 8-color palette.
        /// </summary>
        public const string StartForegroundBrightBlue = "\x1b[94m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to bold/bright magenta in the 8-color palette.
        /// </summary>
        public const string StartForegroundBrightMagenta = "\x1b[95m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to bold/bright cyan in the 8-color palette.
        /// </summary>
        public const string StartForegroundBrightCyan = "\x1b[96m";
        /// <summary>
        /// The ANSI escape sequence that sets the foreground color to bold/bright white in the 8-color palette.
        /// </summary>
        public const string StartForegroundBrightWhite = "\x1b[97m";
        /// <summary>
        /// The ANSI escape sequence that resets foreground color.
        /// </summary>
        public const string ResetForegroundColor = "\x1b[39m";

        /// <summary>
        /// Create ANSI escape sequence for RGB foreground color from 12-bit RGB values.
        /// </summary>
        /// <param name="rgb12">12-bit RGB values</param>
        /// <returns>ANSI escape sequence for RGB foreground color.</returns>
        public static string CreateStartRgbForegroundColor3(int rgb12)
        {
            // R
            var c = rgb12 & 0xf00;
            var rgb24 = (c << 12) | (c << 8);

            // G
            c = rgb12 & 0x0f0;
            rgb24 |= (c << 8) | (c << 4);

            // B
            c = rgb12 & 0x00f;
            rgb24 |= (c << 4) | c;

            return CreateStartRgbForegroundColor6(rgb24);
        }

        /// <summary>
        /// Create ANSI escape sequence for RGB foreground color from 24-bit RGB values.
        /// </summary>
        /// <param name="rgb24">24-bit RGB values</param>
        /// <returns>ANSI escape sequence for RGB foreground color.</returns>
        public static string CreateStartRgbForegroundColor6(int rgb24)
        {
            // return $"\x1b[38;2;{(rgb24 >> 16) & 0xff};{(rgb24 >> 8) & 0xff};{rgb24 & 0xff}m";

            static int GetDigitCount3(int n)
            {
                return n < 10 ? 1 : n < 100 ? 2 : 3;
            }
#if NET6_0_OR_GREATER
            static int WriteDigits(Span<char> span, int value)
            {
                if (value >= 100)
                {
                    span[0] = (char)('0' + value / 100);
                    value %= 100;
                    span[1] = (char)('0' + value / 10);
                    value %= 10;
                    span[2] = (char)('0' + value);
                    return 3;
                }
                else if (value >= 10)
                {
                    span[0] = (char)('0' + value / 10);
                    span[1] = (char)('0' + value % 10);
                    return 2;
                }
                else
                {
                    span[0] = (char)('0' + value);
                    return 1;
                }
            }

            return string.Create(10 + GetDigitCount3(rgb24 & 0xff) + GetDigitCount3((rgb24 >> 8) & 0xff) + GetDigitCount3((rgb24 >> 16) & 0xff), rgb24, static (span, rgb24) =>
            {
                const string prefix = "\x1b[38;2;";
                prefix.AsSpan().CopyTo(span);

                var index = prefix.Length;
                int c;

                // Write R value.
                c = (rgb24 >> 16) & 0xff;
                index += WriteDigits(span.Slice(index), c);

                span[index++] = ';';

                // Write G value.
                c = (rgb24 >> 8) & 0xff;
                index += WriteDigits(span.Slice(index), c);

                span[index++] = ';';

                // Write B value.
                c = rgb24 & 0xff;
                index += WriteDigits(span.Slice(index), c);

                span[index] = 'm';
            });
#else
            static unsafe int WriteDigits(char* p, int value)
            {
                if (value >= 100)
                {
                    *p++ = (char)('0' + value / 100);
                    value %= 100;
                    *p++ = (char)('0' + value / 10);
                    value %= 10;
                    *p = (char)('0' + value);
                    return 3;
                }
                else if (value >= 10)
                {
                    *p++ = (char)('0' + value / 10);
                    *p = (char)('0' + value % 10);
                    return 2;
                }
                else
                {
                    *p = (char)('0' + value);
                    return 1;
                }
            }

            unsafe
            {
                var count = 10 + GetDigitCount3(rgb24 & 0xff) + GetDigitCount3((rgb24 >> 8) & 0xff) + GetDigitCount3((rgb24 >> 16) & 0xff);
                char* pBuf = stackalloc char[count];
                char* p = pBuf;

                *p++ = '\x1b';
                *p++ = '[';
                *p++ = '3';
                *p++ = '8';
                *p++ = ';';
                *p++ = '2';
                *p++ = ';';

                int c;

                // Write R value.
                c = (rgb24 >> 16) & 0xff;
                p += WriteDigits(p, c);

                *p++ = ';';

                // Write G value.
                c = (rgb24 >> 8) & 0xff;
                p += WriteDigits(p, c);

                *p++ = ';';

                // Write B value.
                c = rgb24 & 0xff;
                p += WriteDigits(p, c);

                *p = 'm';

                return new string(pBuf, 0, count);
            }
#endif  // NET6_0_OR_GREATER
        }

        /// <summary>
        /// Create ANSI escape sequence for RGB foreground color from 32-bit RGBA values.
        /// </summary>
        /// <param name="rgba32">32-bit RGB values</param>
        /// <returns>ANSI escape sequence for RGB foreground color.</returns>
        public static string CreateStartRgbForegroundColor8(int rgba32)
        {
            var a = rgba32 & 0xff;
            var b = ((rgba32 >> 8) & 0xff) * a / 255; 
            var g = ((rgba32 >> 16) & 0xff) * a / 255; 
            var r = ((rgba32 >> 24) & 0xff) * a / 255; 
            return CreateStartRgbForegroundColor6((r << 16) | (g << 8) | b);
        }
    }
}
