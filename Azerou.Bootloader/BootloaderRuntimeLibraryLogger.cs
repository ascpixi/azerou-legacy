using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Azerou.Bootloader
{
    internal class BootloaderRuntimeLibraryLogger : RuntimeLibraryLogger
    {
        public override void LogDebug(string message) => Debug.Log("%s %s", "(clr:dbg) ", message);
        public override void LogInfo(string message) => Debug.Log("%s %s", "(clr) ", message);
        public override void LogError(string message) => Debug.LogError("%s %s", "(clr) ", message);
        public override void LogWarning(string message) => Debug.LogWarning("%s %s", "(clr) ", message);
    }
}
