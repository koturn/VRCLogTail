namespace VRCLogTail.Internals
{
    /// <summary>
    /// Possible values for the first argument of <see cref="ConsoleHelper.SafeNativeMethods.GetStdHandle(StdHandle)"/>
    /// </summary>
    /// <remarks>
    /// The values for these constants are unsigned numbers, but are defined in the header files as a cast from a signed number
    /// and take advantage of the C compiler rolling them over to just under the maximum 32-bit value.
    /// When interfacing with these handles in a language that does not parse the headers and is re-defining the constants, please be aware of this constraint.
    /// As an example, <c>((DWORD)-10)</c> is actually the unsigned number <c>4294967286</c>.
    /// </remarks>
    internal enum StdHandle : int
    {
        /// <summary>
        /// The standard input device. Initially, this is the console input buffer, <c>CONIN$</c>.
        /// </summary>
        Input = -10,
        /// <summary>
        /// The standard output device. Initially, this is the active console screen buffer, <c>CONOUT$</c>.
        /// </summary>
        Output = -11,
        /// <summary>
        /// The standard error device. Initially, this is the active console screen buffer, <c>CONOUT$</c>.
        /// </summary>
        Error = -12
    }
}
