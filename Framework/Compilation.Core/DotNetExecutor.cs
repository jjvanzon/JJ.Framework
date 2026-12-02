namespace JJ.Framework.Compilation.Core;

/// <inheritdoc cref="_exe" />
internal static class DotNetExecutor
{
    /// <inheritdoc cref="_exe" />
    internal static DotNetResult Exe(DotNetArgs args, DotNetOptions opt = default)
    {
        if (opt == default) 
        {
            opt = DefaultOptions;
        }

        Enrich(args);
        args.FullArgs = FormatArgs(args, opt);
        LogAction(args, opt);

        const string fileName = "dotnet";

        using var process = Process.Start(new ProcessStartInfo
        {
            FileName               = fileName,
            Arguments              = args.FullArgs,
            WorkingDirectory       = opt.Dir,
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true
        })!;

        var outputSB = new StringBuilder();
        var errorSB = new StringBuilder();
        process.OutputDataReceived += (_, e) => outputSB.AppendLine(e.Data ?? "");
        process.ErrorDataReceived += (_, e) => errorSB.AppendLine(e.Data ?? "");
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
       
        bool hasTimeOut = false;
        if (!process.WaitForExit(opt.TimeOutSec * 1000))
        {
            process.Kill(entireProcessTree: true);
            hasTimeOut = true;
        }
        // .NET may flush async after WaitForExit(int); call the parameterless overload.
        process.WaitForExit();

        // TODO: Replacing TrimEnd with Trrim helps NCrunch .NET 4.8 run. Don't know why yet.
        //var output = outputSB.ToString().TrimEnd();
        var output = outputSB.ToString().Trim();
        var error  = errorSB .ToString().Trim();       
        var result = new DotNetResult(opt, args, process.ExitCode, error, output, hasTimeOut);

        result.Assert();

        LogOutputWithActionIfNeeded(result);
        WriteLogFileIfNeeded(result);

        return result;
    }
}