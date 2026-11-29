#if NET7_0_OR_GREATER
#    define SUPPORT_LIBRARY_IMPORT
#endif  // NET7_0_OR_GREATER

#if !WINDOWS && NET5_0_OR_GREATER
using System;
#endif  // !WINDOWS && NET5_0_OR_GREATER
using System.Runtime.InteropServices;
using System.Security;


namespace VRCLogTail.Internals
{
    /// <summary>
    /// Provides console related methods.
    /// </summary>
#if SUPPORT_LIBRARY_IMPORT
    internal partial class ConsoleHelper
#else
    internal class ConsoleHelper
#endif  // SUPPORT_LIBRARY_IMPORT
    {
        /// <summary>
        /// Virtual Terminal flag.
        /// </summary>
        public static bool VirtualTerminalEnabled
        {
            get
            {
#if !WINDOWS && !NETFRAMEWORK
#if NET5_0_OR_GREATER
                if (!OperatingSystem.IsWindows())
#else
                if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#endif  // NET5_0_OR_GREATER
                {
                    return false;
                }
#endif  // !WINDOWS && NET5_0_OR_GREATER

                var handle = SafeNativeMethods.GetStdHandle(StdHandle.Output);
                if (!SafeNativeMethods.GetConsoleMode(handle, out var mode))
                {
                    return false;
                }

                return (mode & ConsoleMode.EnableVirtualTerminalProcessing) != 0;
            }
            set
            {
#if !WINDOWS && !NETFRAMEWORK
#if NET5_0_OR_GREATER
                if (!OperatingSystem.IsWindows())
#else
                if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#endif  // NET5_0_OR_GREATER
                {
                    return;
                }
#endif  // !WINDOWS && NET5_0_OR_GREATER

                var handle = SafeNativeMethods.GetStdHandle(StdHandle.Output);
                if (!SafeNativeMethods.GetConsoleMode(handle, out var mode))
                {
                    return;
                }

                if (value)
                {
                    mode |= ConsoleMode.EnableVirtualTerminalProcessing;
                }
                else
                {
                    mode &= ~ConsoleMode.EnableVirtualTerminalProcessing;
                }

                SafeNativeMethods.SetConsoleMode(handle, mode);
            }
        }

        /// <summary>
        /// Provides native methods.
        /// </summary>
        [SuppressUnmanagedCodeSecurity]
#if SUPPORT_LIBRARY_IMPORT
        private static partial class SafeNativeMethods
#else
        private static class SafeNativeMethods
#endif  // SUPPORT_LIBRARY_IMPORT
        {
            /// <summary>
            /// Retrieves a handle to the specified standard device (standard input, standard output, or standard error).
            /// </summary>
            /// <param name="stdHandle">The standard device. This parameter can be one of the following values.</param>
            /// <returns>
            /// <para>If the function succeeds, the return value is a handle to the specified device,
            /// or a redirected handle set by a previous call to <see href="https://learn.microsoft.com/en-us/windows/console/setstdhandle">SetStdHandle</see>.
            /// The handle has <c>GENERIC_READ</c> and <c>GENERIC_WRITE</c> access rights,
            /// unless the application has used SetStdHandle to set a standard handle with lesser access.</para>
            /// <para>If the function fails, the return value is <c>INVALID_HANDLE_VALUE</c>. To get extended error information, call <see cref="Marshal.GetLastWin32Error"/>.</para>
            /// <para>If an application does not have associated standard handles, such as a service running on an interactive desktop,
            /// and has not redirected them, the return value is zero.</para>
            /// </returns>
            /// <remarks>
            /// <para><seealso href="https://learn.microsoft.com/en-us/windows/console/getstdhandle"/></para>
            /// <para>Handles returned by GetStdHandle can be used by applications that need to read from or write to the console.
            /// When a console is created, the standard input handle is a handle to the console's input buffer,
            /// and the standard output and standard error handles are handles of the console's active screen buffer.
            /// These handles can be used by the <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-readfile">ReadFile</see>
            /// and <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-writefile">WriteFile</see> functions,
            /// or by any of the console functions that access the console input buffer or a screen buffer
            /// (for example, the <see href="https://learn.microsoft.com/en-us/windows/console/readconsoleinput">ReadConsoleInput</see>,
            /// <see href="https://learn.microsoft.com/en-us/windows/console/writeconsole">WriteConsole</see>,
            /// or <see href="https://learn.microsoft.com/en-us/windows/console/getconsolescreenbufferinfo">GetConsoleScreenBufferInfo</see> functions).</para>
            /// <para>The standard handles of a process may be redirected by a call to <see href="https://learn.microsoft.com/en-us/windows/console/setstdhandle">SetStdHandle</see>,
            /// in which case <see cref="GetStdHandle(StdHandle)"/> returns the redirected handle.
            /// If the standard handles have been redirected, you can specify the <c>CONIN$</c> value in a call
            /// to the <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilea">CreateFile</see> function to get a handle to a console's input buffer.
            /// Similarly, you can specify the <c>CONOUT$</c> value to get a handle to a console's active screen buffer.</para>
            /// <para>The standard handles of a process on entry of the main method are dictated
            /// by the configuration of the <see href="https://learn.microsoft.com/en-us/cpp/build/reference/subsystem-specify-subsystem">/SUBSYSTEM</see> flag
            /// passed to the linker when the application was built.
            /// Specifying <c>/SUBSYSTEM:CONSOLE</c> requests that the operating system fill the handles with a console session on startup, if the parent didn't already fill the standard handle table by inheritance.
            /// On the contrary, <c>/SUBSYSTEM:WINDOWS</c> implies that the application does not need a console and will likely not be making use of the standard handles.
            /// More information on handle inheritance can be found in the documentation
            /// for <see href="https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/ns-processthreadsapi-startupinfoa">STARTF_USESTDHANDLES</see>.</para>
            /// <para>Some applications operate outside the boundaries of their declared subsystem; for instance,
            /// a <c>/SUBSYSTEM:WINDOWS</c> application might check/use standard handles for logging or debugging purposes but operate normally with a graphical user interface.
            /// These applications will need to carefully probe the state of standard handles on startup
            /// and make use of <see href="https://learn.microsoft.com/en-us/windows/console/attachconsole">AttachConsole</see>,
            /// <see href="https://learn.microsoft.com/en-us/windows/console/allocconsole">AllocConsole</see>,
            /// and <see href="https://learn.microsoft.com/en-us/windows/console/freeconsole">FreeConsole</see> to add/remove a console if desired.</para>
            /// <para>Some applications may also vary their behavior on the type of inherited handle.
            /// Disambiguating the type between console, pipe, file,
            /// and others can be performed with <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-getfiletype">GetFileType</see>.</para>
            /// <para><b>Handle disposal</b></para>
            /// <para>It is not required to <see href="https://learn.microsoft.com/en-us/windows/win32/api/handleapi/nf-handleapi-closehandle">CloseHandle</see>
            /// when done with the handle retrieved from <see cref="GetStdHandle(StdHandle)"/>.
            /// The returned value is simply a copy of the value stored in the process table.
            /// The process itself is generally considered the owner of these handles and their lifetime.
            /// Each handle is placed in the table on creation depending on the inheritance
            /// and launch specifics of the <see href="https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/nf-processthreadsapi-createprocessw">CreateProcess</see> call
            /// and will be freed when the process is destroyed.</para>
            /// <para>Manual manipulation of the lifetime of these handles may be desirable for an application intentionally trying to replace them or block other parts of the process from using them.
            /// As a <c>HANDLE</c> can be cached by running code, that code will not necessarily pick up changes made via <c>SetStdHandle</c>.
            /// Closing the handle explicitly via <c>CloseHandle</c> will close it process-wide and the next usage of any cached reference will encounter an error.</para>
            /// <para>Guidance for replacing a standard handle in the process table would be to get the existing <c>HANDLE</c> from the table with <see cref="GetStdHandle(StdHandle)"/>,
            /// use <c>SetStdHandle</c> to place a new HANDLE in that is opened with <c>CreateFile</c> (or a similar function),
            /// then to close the retrieved handle.</para>
            /// <para>There is no validation of the values stored as handles in the process table by either the <c>GetStdHandle</c> or <c>SetStdHandle</c> functions.
            /// Validation is performed at the time of the actual read/write operation such as <c>ReadFile</c> or <c>WriteFile</c>.</para>
            /// <para><b>Attach/detach behavior</b></para>
            /// <para>When attaching to a new console, standard handles are always replaced with console handles
            /// unless <c>STARTF_USESTDHANDLES</c> was specified during process creation.</para>
            /// <para>If the existing value of the standard handle is zero, or the existing value of the standard handle looks like a console pseudohandle,
            /// the handle is replaced with a console handle.</para>
            /// <para>When a parent uses both <c>CREATE_NEW_CONSOLE</c> and <c>STARTF_USESTDHANDLES</c> to create a console process,
            /// standard handles will not be replaced unless the existing value of the standard handle is NULL or a console pseudohandle.</para>
            /// </remarks>
#if SUPPORT_LIBRARY_IMPORT
            [LibraryImport("kernel32.dll", EntryPoint = nameof(GetStdHandle), SetLastError = true)]
            public static partial nint GetStdHandle(StdHandle stdHandle);
#else
            [DllImport("kernel32.dll", EntryPoint = nameof(SetConsoleMode), ExactSpelling = true, SetLastError = true)]
            public static extern nint GetStdHandle(StdHandle stdHandle);
#endif  // SUPPORT_LIBRARY_IMPORT

            /// <summary>
            /// Retrieves the current input mode of a console's input buffer or the current output mode of a console screen buffer.
            /// </summary>
            /// <param name="hConsoleHandle">A handle to the console input buffer or the console screen buffer.
            /// The handle must have the <c>GENERIC_READ</c> access right.
            /// For more information, see <see href="https://learn.microsoft.com/en-us/windows/console/console-buffer-security-and-access-rights">Console Buffer Security and Access Rights</see>.</param>
            /// <param name="mode">
            /// <para>A reference to a variable that receives the current mode of the specified buffer.</para>
            /// <para>f the <paramref name="hConsoleHandle"/> parameter is an input handle, the mode can be one or more of the following values.
            /// When a console is created, all input modes except <see cref="ConsoleMode.EnableWindowInput"/>
            /// and <see cref="ConsoleMode.EnableVirtualTerminalInput"/> are enabled by default.
            /// <list type="bullet">
            ///   <item><see cref="ConsoleMode.EnableProcessedInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableLineInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableEchoInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableWindowInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableMouseInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableInsertMode"/></item>
            ///   <item><see cref="ConsoleMode.EnableQuickEditMode"/></item>
            ///   <item><see cref="ConsoleMode.EnableVirtualTerminalInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableExtendedFlags"/></item>
            /// </list>
            /// </para>
            /// <para>If the <paramref name="hConsoleHandle"/> parameter is a screen buffer handle, the mode can be one or more of the following values.
            /// When a screen buffer is created, both output modes are enabled by default.
            /// <list type="bullet">
            ///   <item><see cref="ConsoleMode.EnableProcessedOutput"/></item>
            ///   <item><see cref="ConsoleMode.EnableWrapAtEolOutput"/></item>
            ///   <item><see cref="ConsoleMode.EnableVirtualTerminalProcessing"/></item>
            ///   <item><see cref="ConsoleMode.DisableNewlineAutoReturn"/></item>
            ///   <item><see cref="ConsoleMode.EnableLvbGridWorldwide"/></item>
            /// </list>
            /// </para>
            /// </param>
            /// <returns>
            /// <para>If the function succeeds, the return value is true.</para>
            /// <para>If the function fails, the return value is zero.
            /// To get extended error information, call <see cref="Marshal.GetLastWin32Error"/>.</para>
            /// </returns>
            /// <remarks>
            /// <para><see href="https://learn.microsoft.com/en-us/windows/console/getconsolemode"/></para>
            /// <para>A console consists of an input buffer and one or more screen buffers.
            /// The mode of a console buffer determines how the console behaves during input or output (I/O) operations.
            /// One set of flag constants is used with input handles, and another set is used with screen buffer (output) handles.
            /// Setting the output modes of one screen buffer does not affect the output modes of other screen buffers.</para>
            /// <para>The <see cref="ConsoleMode.EnableLineInput"/> and <see cref="ConsoleMode.EnableEchoInput"/> modes only affect processes
            /// that use <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-readfile">ReadFile</see>
            /// or <see href="https://learn.microsoft.com/en-us/windows/console/readconsole">ReadConsole</see> to read from the console's input buffer.
            /// Similarly, the <see cref="ConsoleMode.EnableProcessedInput"/> mode primarily affects <c>ReadFile</c> and <c>ReadConsole</c> users,
            /// except that it also determines whether CTRL+C input is reported in the input buffer
            /// (to be read by the <see href="https://learn.microsoft.com/en-us/windows/console/readconsoleinput">ReadConsoleInput</see> function)
            /// or is passed to a function defined by the application.</para>
            /// <para>The <see cref="ConsoleMode.EnableWindowInput"/> and <see cref="ConsoleMode.EnableMouseInput"/> modes determine
            /// whether user interactions involving window resizing and mouse actions are reported in the input buffer or discarded.
            /// These events can be read by <see href="https://learn.microsoft.com/en-us/windows/console/readconsoleinput">ReadConsoleInput</see>,
            /// but they are always filtered by <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-readfile">ReadFile</see>
            /// and <see href="https://learn.microsoft.com/en-us/windows/console/readconsole">ReadConsole</see>.</para>
            /// <para>The <see cref="ConsoleMode.EnableProcessedOutput"/> and <see cref="ConsoleMode.EnableWrapAtEolOutput"/> modes only affect processes
            /// using <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-readfile">ReadFile</see>
            /// or <see href="https://learn.microsoft.com/en-us/windows/console/readconsole">ReadConsole</see>
            /// and <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-writefile">WriteFile</see>
            /// or <see href="https://learn.microsoft.com/en-us/windows/console/writeconsole">WriteConsole</see>.</para>
            /// <para>To change a console's I/O modes, call <see cref="SetConsoleMode(nint, ConsoleMode)"/> function.</para>
            /// <para>GetConsoleMode should not be used to determine whether a handle refers to a console.
            /// Instead, use <see href="https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/ntifs/nf-ntifs-ntqueryvolumeinformationfile">NtQueryVolumeInformationFile</see>,
            /// which offers much better performance.
            /// See <see href="https://learn.microsoft.com/en-us/windows/console/console-handles">Console Handles</see>.</para>
            /// </remarks>
#if SUPPORT_LIBRARY_IMPORT
            [LibraryImport("kernel32.dll", EntryPoint = nameof(GetConsoleMode), SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool GetConsoleMode(nint hConsoleHandle, out ConsoleMode mode);
#else
            [DllImport("kernel32.dll", EntryPoint = nameof(SetConsoleMode), ExactSpelling = true, SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool GetConsoleMode(nint hConsoleHandle, out ConsoleMode mode);
#endif  // SUPPORT_LIBRARY_IMPORT

            /// <summary>
            /// Sets the input mode of a console's input buffer or the output mode of a console screen buffer.
            /// </summary>
            /// <param name="hConsoleHandle">A handle to the console input buffer or a console screen buffer. The handle must have the <c>GENERIC_READ</c> access right.
            /// For more information, see <see href="https://learn.microsoft.com/en-us/windows/console/console-buffer-security-and-access-rights">Console Buffer Security and Access Rights</see>.
            /// </param>
            /// <param name="mode">
            /// <para>The input or output mode to be set.</para>
            /// <para>If the <paramref name="hConsoleHandle"/> parameter is an input handle, the mode can be one or more of the following values.
            /// When a console is created, all input modes except <see cref="ConsoleMode.EnableWindowInput"/>
            /// and <see cref="ConsoleMode.EnableVirtualTerminalInput"/> are enabled by default.
            /// <list type="bullet">
            ///   <item><see cref="ConsoleMode.EnableProcessedInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableLineInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableEchoInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableWindowInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableMouseInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableInsertMode"/></item>
            ///   <item><see cref="ConsoleMode.EnableQuickEditMode"/></item>
            ///   <item><see cref="ConsoleMode.EnableVirtualTerminalInput"/></item>
            ///   <item><see cref="ConsoleMode.EnableExtendedFlags"/></item>
            /// </list>
            /// </para>
            /// <para>If the <paramref name="hConsoleHandle"/> parameter is a screen buffer handle, the mode can be one or more of the following values.
            /// When a screen buffer is created, both output modes are enabled by default.
            /// <list type="bullet">
            ///   <item><see cref="ConsoleMode.EnableProcessedOutput"/></item>
            ///   <item><see cref="ConsoleMode.EnableWrapAtEolOutput"/></item>
            ///   <item><see cref="ConsoleMode.EnableVirtualTerminalProcessing"/></item>
            ///   <item><see cref="ConsoleMode.DisableNewlineAutoReturn"/></item>
            ///   <item><see cref="ConsoleMode.EnableLvbGridWorldwide"/></item>
            /// </list>
            /// </para>
            /// </param>
            /// <returns>
            /// <para>If the function succeeds, the return value is true.</para>
            /// <para>If the function fails, the return value is false.
            /// To get extended error information, call <see cref="Marshal.GetLastWin32Error"/>.</para>
            /// </returns>
            /// <remarks>
            /// <para><seealso href="https://learn.microsoft.com/en-us/windows/console/setconsolemode"/></para>
            /// <para>A console consists of an input buffer and one or more screen buffers.
            /// The mode of a console buffer determines how the console behaves during input or output (I/O) operations.
            /// One set of flag constants is used with input handles, and another set is used with screen buffer (output) handles.
            /// Setting the output modes of one screen buffer does not affect the output modes of other screen buffers.</para>
            /// <para>The <see cref="ConsoleMode.EnableLineInput"/> and <see cref="ConsoleMode.EnableEchoInput"/> modes only affect processes
            /// that use <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-readfile">ReadFile</see>
            /// or <see href="https://learn.microsoft.com/en-us/windows/console/readconsole">ReadConsole</see> to read from the console's input buffer.
            /// Similarly, the <see cref="ConsoleMode.EnableProcessedInput"/> mode primarily affects <c>ReadFile</c> and <c>ReadConsole</c> users,
            /// except that it also determines whether CTRL+C input is reported in the input buffer
            /// (to be read by the <see href="https://learn.microsoft.com/en-us/windows/console/readconsoleinput">ReadConsoleInput</see> function)
            /// or is passed to a function defined by the application.</para>
            /// <para>The <see cref="ConsoleMode.EnableWindowInput"/> and <see cref="ConsoleMode.EnableMouseInput"/> modes determine
            /// whether user interactions involving window resizing and mouse actions are reported in the input buffer or discarded.
            /// These events can be read by <see href="https://learn.microsoft.com/en-us/windows/console/readconsoleinput">ReadConsoleInput</see>,
            /// but they are always filtered by <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-readfile">ReadFile</see>
            /// and <see href="https://learn.microsoft.com/en-us/windows/console/readconsole">ReadConsole</see>.</para>
            /// <para>The <see cref="ConsoleMode.EnableProcessedOutput"/> and <see cref="ConsoleMode.EnableWrapAtEolOutput"/> modes only affect processes
            /// using <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-readfile">ReadFile</see>
            /// or <see href="https://learn.microsoft.com/en-us/windows/console/readconsole">ReadConsole</see>
            /// and <see href="https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-writefile">WriteFile</see>
            /// or <see href="https://learn.microsoft.com/en-us/windows/console/writeconsole">WriteConsole</see>.</para>
            /// <para>To determine the current mode of a console input buffer or a screen buffer, use the <see cref="GetConsoleMode(nint, out ConsoleMode)"/> function.</para>
            /// </remarks>
#if SUPPORT_LIBRARY_IMPORT
            [LibraryImport("kernel32.dll", EntryPoint = nameof(SetConsoleMode), SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static partial bool SetConsoleMode(nint hConsoleHandle, ConsoleMode mode);
#else
            [DllImport("kernel32.dll", EntryPoint = nameof(SetConsoleMode), ExactSpelling = true, SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool SetConsoleMode(nint hConsoleHandle, ConsoleMode mode);
#endif  // SUPPORT_LIBRARY_IMPORT
        }
    }
}
