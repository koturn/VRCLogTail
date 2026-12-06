using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
#if NET5_0_OR_GREATER
using System.Runtime.InteropServices;
#endif  // NET5_0_OR_GREATER
#if NET9_0_OR_GREATER
using System.Threading;
#endif  // NET9_0_OR_GREATER
using Koturn.VRChat.Log;
using Koturn.VRChat.Log.Enums;
using VRCLogTail.Extensions;
using VRCLogTail.Internals;

#if !NET9_0_OR_GREATER
using Lock = object;
#endif  // !NET9_0_OR_GREATER


namespace VRCLogTail
{
    /// <summary>
    /// Output all logs to stdout.
    /// </summary>
    /// <remarks>
    /// Initialize with specified <see cref="TextWriter"/>.
    /// </remarks>
    /// <param name="writer">The <see cref="TextWriter"/> for output.</param>
    public sealed class TailLogWatcher(TextWriter writer) : VRCBaseLogWatcher
    {
        /// <summary>
        /// Default log filter bits.
        /// </summary>
        public const int DefaultFilterBits = (1 << (int)VRCLogLevel.Debug)
            | (1 << (int)VRCLogLevel.Warning)
            | (1 << (int)VRCLogLevel.Error)
            | (1 << (int)VRCLogLevel.Exception);

        /// <summary>
        /// Log filter bits.
        /// </summary>
        public int FilterBits { get; set; } = DefaultFilterBits;
        /// <summary>
        /// True to support rich text output. (e.g. <c>[&lt;color=red&gt;ERROR&lt;/color&gt;]</c>)
        /// </summary>
        public bool IsRichTextSupported { get; set; } = false;
        /// <summary>
        /// True to show file name
        /// </summary>
        public bool ShowFileName { get; set; } = false;
        /// <summary>
        /// Filter regex.
        /// </summary>
        public Regex? FilterRegex { get; set; } = null;

        /// <summary>
        /// The <see cref="TextWriter"/> for output.
        /// </summary>
        private readonly TextWriter _writer = writer;


        /// <summary>
        /// Set <see cref="Console.Out"/> as output <see cref="TextWriter"/>.
        /// </summary>
        public TailLogWatcher()
            : this(Console.Out)
        {
        }


        /// <summary>
        /// Create an instance of <see cref="VRCBaseLogParser"/>.
        /// </summary>
        /// <param name="filePath">File path to log file.</param>
        /// <returns>An instance of <see cref="VRCBaseLogParser"/>.</returns>
        protected override VRCBaseLogParser CreateLogParser(string filePath)
        {
            return new TailLogParser(this, filePath);
        }

        /// <summary>
        /// <see cref="VRCBaseLogParser"/> for <see cref="TailLogWatcher"/>.
        /// </summary>
        /// <remarks>
        /// Primary ctor: Open specified file.
        /// </remarks>
        /// <param name="watcher"><see cref="TailLogWatcher"/> instance.</param>
        /// <param name="filePath">Log file path to open.</param>
        private sealed class TailLogParser(TailLogWatcher watcher, string filePath) : VRCBaseLogParser(filePath)
        {
            /// <summary>
            /// Lock object for <see cref="Console.Out"/>.
            /// </summary>
            private static readonly Lock _lock = new();
            /// <summary>
            /// Console colors.
            /// </summary>
            private static readonly ConsoleColor[] _consoleColor = [
                ConsoleColor.Gray,
                ConsoleColor.Yellow,
                ConsoleColor.Magenta,
                ConsoleColor.Red,
                ConsoleColor.Gray
            ];
            /// <summary>
            /// ANSI escape sequence for console colors.
            /// </summary>
            private static readonly string[] _ansiColorStrings = [
                AnsiEscape.StartForegroundWhite,
                AnsiEscape.StartForegroundBrightYellow,
                AnsiEscape.StartForegroundBrightMagenta,
                AnsiEscape.StartForegroundBrightRed,
                AnsiEscape.StartForegroundWhite
            ];

            /// <summary>
            /// <see cref="TailLogWatcher"/> instance.
            /// </summary>
            private readonly TailLogWatcher _watcher = watcher;

            /// <summary>
            /// Load one log item and output to stdout.
            /// </summary>
            /// <param name="level">Log level.</param>
            /// <param name="logLines">Log lines.</param>
            /// <returns>True if any of the log parsing defined in this class succeeds, otherwise false.</returns>
            protected override bool OnLogDetected(VRCLogLevel level, List<string> logLines)
            {
                if ((_watcher.FilterBits & (1 << (int)level)) == 0)
                {
                    return true;
                }

                var writer = _watcher._writer;
#if NETCOREAPP2_1_OR_GREATER
#if NET5_0_OR_GREATER
                var logLineSpan = CollectionsMarshal.AsSpan(logLines);
#else
                var logLineSpan = ListHelper.AsSpan(logLines);
#endif  // NET5_0_OR_GREATER
                var regex = _watcher.FilterRegex;
                if (regex != null)
                {
                    var isMatch = false;
                    foreach (var line in logLineSpan)
                    {
                        if (regex.IsMatch(line))
                        {
                            isMatch = true;
                            break;
                        }
                    }
                    if (!isMatch)
                    {
                        return true;
                    }
                }

                if (_watcher.IsRichTextSupported && !Console.IsOutputRedirected)
                {
                    ReplaceRichTextTags(logLineSpan);
                    OutputLogWithRichText(writer, level, logLineSpan);
                }
                else
                {
                    OutputLog(writer, level, logLineSpan);
                }
#else
                var logLineArray = ListHelper.GetArray(logLines);
                var count = logLines.Count;

                var regex = _watcher.FilterRegex;
                if (regex != null)
                {
                    var isMatch = false;
                    for (int i = 0; i < count; i++)
                    {
                        if (regex.IsMatch(logLineArray[i]))
                        {
                            isMatch = true;
                            break;
                        }
                    }
                    if (!isMatch)
                    {
                        return true;
                    }
                }

                if (_watcher.IsRichTextSupported && !Console.IsOutputRedirected)
                {
                    ReplaceRichTextTags(logLineArray, count);
                    OutputLogWithRichText(writer, level, logLineArray, count);
                }
                else
                {
                    OutputLog(writer, level, logLineArray, count);
                }
#endif  // NETCOREAPP2_1_OR_GREATER

                return true;
            }

#if NETCOREAPP2_1_OR_GREATER
            /// <summary>
            /// Output log lines.
            /// </summary>
            /// <param name="writer">Output writer.</param>
            /// <param name="level">Log level.</param>
            /// <param name="logLineSpan">Log line span.</param>
            private void OutputLog(TextWriter writer, VRCLogLevel level, ReadOnlySpan<string> logLineSpan)
            {
                var fileNamePrefix = _watcher.ShowFileName ? $"[{FileName}]" : string.Empty;
                lock (_lock)
                {
                    Console.ForegroundColor = _consoleColor[(int)level];
                    writer.WriteLine($"{fileNamePrefix}[{DateTimeUtil.FormatDateTime(LogAt)}][{level.GetName()}] {logLineSpan[0]}");
                    foreach (var line in logLineSpan.Slice(1))
                    {
                        writer.WriteLine(line);
                    }
                    writer.Flush();
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
            }

            /// <summary>
            /// Replace rich text tags with ANSI escape sequences before outputting.
            /// </summary>
            /// <param name="writer">Output writer.</param>
            /// <param name="level">Log level.</param>
            /// <param name="logLineSpan">Log line span.</param>
            private void OutputLogWithRichText(TextWriter writer, VRCLogLevel level, ReadOnlySpan<string> logLineSpan)
            {
                var fileNamePrefix = _watcher.ShowFileName ? $"[{FileName}]" : string.Empty;
                lock (_lock)
                {
                    writer.WriteLine($"{_ansiColorStrings[(int)level]}{fileNamePrefix}[{DateTimeUtil.FormatDateTime(LogAt)}][{level.GetName()}] {logLineSpan[0]}");
                    foreach (var line in logLineSpan.Slice(1))
                    {
                        writer.WriteLine(line);
                    }
                    writer.Write(AnsiEscape.ResetStylesAndColors);
                    writer.Flush();
                }
            }
#else
            /// <summary>
            /// Output log lines.
            /// </summary>
            /// <param name="writer">Output writer.</param>
            /// <param name="level">Log level.</param>
            /// <param name="logLineArray">Log line array.</param>
            /// <param name="count">The number of valid elements in the <paramref name="logLineArray"/>.</param>
            private void OutputLog(TextWriter writer, VRCLogLevel level, string[] logLineArray, int count)
            {
                var fileNamePrefix = _watcher.ShowFileName ? $"[{FileName}]" : string.Empty;
                lock (_lock)
                {
                    Console.ForegroundColor = _consoleColor[(int)level];
                    writer.WriteLine($"{fileNamePrefix}[{DateTimeUtil.FormatDateTime(LogAt)}][{level.GetName()}] {logLineArray[0]}");
                    for (int i = 1; i < count; i++)
                    {
                        writer.WriteLine(logLineArray[i]);
                    }
                    writer.Flush();
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
            }

            /// <summary>
            /// Output log lines.
            /// </summary>
            /// <param name="writer">Output writer.</param>
            /// <param name="level">Log level.</param>
            /// <param name="logLineArray">Log line array.</param>
            /// <param name="count">The number of valid elements in the <paramref name="logLineArray"/>.</param>
            private void OutputLogWithRichText(TextWriter writer, VRCLogLevel level, string[] logLineArray, int count)
            {
                var fileNamePrefix = _watcher.ShowFileName ? $"[{FileName}]" : string.Empty;
                lock (_lock)
                {
                    writer.WriteLine($"{_ansiColorStrings[(int)level]}{fileNamePrefix}[{DateTimeUtil.FormatDateTime(LogAt)}][{level.GetName()}] {logLineArray[0]}");
                    for (int i = 1; i < count; i++)
                    {
                        writer.WriteLine(logLineArray[i]);
                    }
                    writer.Write(AnsiEscape.ResetStylesAndColors);
                    writer.Flush();
                }
            }
#endif


#if NETCOREAPP2_1_OR_GREATER
            /// <summary>
            /// Replace rich text tags.
            /// </summary>
            /// <param name="logLineSpan">Log line span.</param>
            private static void ReplaceRichTextTags(Span<string> logLineSpan)
            {
                for (int i = 0; i < logLineSpan.Length; i++)
                {
                    logLineSpan[i] = UnityRichTextConsoleHelper.ReplaceTags(logLineSpan[i]);
                }
            }
#else
            /// <summary>
            /// Replace rich text tags.
            /// </summary>
            /// <param name="logLineArray">Log line array.</param>
            /// <param name="count">The number of valid elements in the array.</param>
            private static void ReplaceRichTextTags(string[] logLineArray, int count)
            {
                for (int i = 0; i < count; i++)
                {
                    logLineArray[i] = UnityRichTextConsoleHelper.ReplaceTags(logLineArray[i]);
                }
            }
#endif
        }
    }
}
