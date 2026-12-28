using System;
using System.Runtime.InteropServices;

namespace Meadow.Core;

internal static partial class Interop
{
    public static partial class Nuttx
    {
        /// <summary>
        /// Flags for the open method, these must match the O_* values in nuttx/include/fcntl.h.
        /// </summary>
        /// <remarks>
        /// These are the values used by NuttX 13.1 and later (Meadow.OS 3.0).  The access mode
        /// (ReadOnly, WriteOnly, ReadWrite) is a number in the lowest two bits, not a set of
        /// flags: ReadOnly is 0 and ReadOnly | WriteOnly is not ReadWrite.
        /// </remarks>
        [Flags]
        public enum DriverFlags
        {
            DontCare = 0,                               // Same as ReadOnly
            ReadOnly = 0,                               // O_RDONLY
            WriteOnly = 1,                              // O_WRONLY
            ReadWrite = 2,                              // O_RDWR
            Create = 1 << 6,                            // O_CREAT
            Exclusive = 1 << 7,                         // O_EXCL
            Truncate = 1 << 9,                          // O_TRUNC
            Append = 1 << 10,                           // O_APPEND
            NonBlocking = 1 << 11,                      // O_NONBLOCK
            SynchronizeOutput = (1 << 20) | (1 << 12),  // O_SYNC (__O_SYNC | O_DSYNC)
            Binary = 0,                                 // O_BINARY
            Direct = 1 << 14                            // O_DIRECT
        }

        [LibraryImport(LIBRARY_NAME, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
        public static partial IntPtr open(string pathname, DriverFlags flags);
    }
}
