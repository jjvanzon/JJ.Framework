#pragma warning disable IDE0005 // Redundant using
// ReSharper disable UnusedParameter.Global
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantUsingDirective.Global
// ReSharper disable RedundantUsingDirective.Local
namespace JJ.Framework.PlatformCompatibility.Core;

using docs;
using System;
using System.Diagnostics;
using System.IO;
using static System.Environment;

/// <inheritdoc cref="_kill" />
internal static class ProcessSupport
{
    // ncrunch: no coverage start

    #if !NET5_0_OR_GREATER
    /// <inheritdoc cref="_kill" />
    public static void Kill(this Process process, bool entireProcessTree)
    {
        if (process == null) throw new Exception(nameof(process) + " is null.");

        if (!entireProcessTree)
        {
            process.Kill();
            return;
        }

        using Process taskKillProcess = Process.Start(new ProcessStartInfo
        {
            // /t = Child processes included
            // /f = With force (many processes won't stop otherwise)
            FileName = Path.Combine(SystemDirectory, "taskkill.exe"),
            Arguments = $"/pid {process.Id} /t /f",
            CreateNoWindow = true
        });

        taskKillProcess?.WaitForExit();
    }
    #endif

    // ncrunch: no coverage end
}
