using System;
        using System.ComponentModel;
using System.Runtime.InteropServices;

namespace FileTransferApp
{
    internal sealed class NetworkConnection : IDisposable
    {
        private readonly string _networkName;
        private bool _disposed;

        public NetworkConnection(string networkName, string username, string password, bool persist = false)
        {
            if (string.IsNullOrWhiteSpace(networkName))
                throw new ArgumentNullException(nameof(networkName));

            _networkName = networkName;

            var nr = new NETRESOURCE
            {
                dwScope = 0,
                dwType = RESOURCETYPE_DISK,
                dwDisplayType = 0,
                dwUsage = 0,
                lpRemoteName = networkName,
                lpLocalName = null,
                lpProvider = null,
                lpComment = null
            };

            int flags = persist ? CONNECT_UPDATE_PROFILE : 0;

            // Use the ref signature, Unicode, set last error so we can use Marshal.GetLastWin32Error()
            int result = WNetAddConnection2(ref nr, password, username, flags);

            if (result != 0)
            {
                // Provide a clearer exception with both code and message
                throw new Win32Exception(result, $"WNetAddConnection2 failed for '{networkName}' (code {result}).");
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // Try to cancel connection - best effort
            try
            {
                int res = WNetCancelConnection2(_networkName, 0, true);
                if (res != 0)
                {
                    // log or ignore; do not throw from Dispose
                    System.Diagnostics.Debug.WriteLine($"WNetCancelConnection2({_networkName}) returned {res}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"WNetCancelConnection2 exception: {ex}");
            }
        }

        #region P/Invoke and structs

        private const int RESOURCETYPE_DISK = 1;
        private const int RESOURCETYPE_PRINT = 2;
        private const int CONNECT_UPDATE_PROFILE = 0x00000001;

        [DllImport("mpr.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int WNetAddConnection2(ref NETRESOURCE netResource, string lpPassword, string lpUsername, int dwFlags);

        [DllImport("mpr.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int WNetCancelConnection2(string lpName, int dwFlags, bool fForce);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct NETRESOURCE
        {
            public int dwScope;
            public int dwType;
            public int dwDisplayType;
            public int dwUsage;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string lpLocalName;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string lpRemoteName;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string lpComment;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string lpProvider;
        }

        #endregion
    }
}
