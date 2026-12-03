// ReSharper disable RedundantNullableFlowAttribute
// ReSharper disable UseSymbolAlias

namespace JJ.Framework.Compilation.Core;

internal static class DotNetFilledInUtil
{
    // TODO: Move to Existence.Core and add all the fun with flags.
    public static bool FilledIn(string? whole, string? part)
    {
        if (!whole.FilledIn()) return false;
        if (!part.FilledIn()) return false;
        // TODO: Ourcommented replacement line might help NCrunch .NET 4.8 run.
        return whole.Contains(part.Trim(), OrdinalIgnoreCase);
        //return whole.IndexOf(part.Trim(), OrdinalIgnoreCase) >= 0;
    }

    public static bool LeftIs(string? whole, string? part)
    {
        if (!whole.FilledIn()) return false;
        if (!part.FilledIn()) return false;
        return whole.Trim().StartsWith(part.Trim(), OrdinalIgnoreCase);
    }

    public static bool FilledIn(this DotNetArgs? args, string part)
    {
        if (args == null) return false;

        if (args.FullArgs.Has(part)) return true;
        if (args.Args.Has(part)) return true;

        return false;
    }

    public static bool FilledIn([NotNullWhen(true)] DotNetArgs? args)
    {
        if (args == null) 
            return false;

        if (Has(args.IsRebuild))
            return true;

        if (Has(args.CommandEnum))
            return true;

        if (Has(args.Command))
            return true;

        if (Has(args.ID))
            return true;

        if (Has(args.Ver))
            return true;

        if (Has(args.Args))
            return true;

        if (Has(args.FullArgs))
            return true;

        return false;
    }

    public static bool FilledIn(DotNetOptions? opt)
    {
        if (!opt.HasValue) 
            return false;

        return FilledIn(opt.Value);
    }

    public static bool FilledIn(DotNetOptions opt)
    {
        if (opt == default)
            return false;

        if (opt == DefaultOptions)
            return false;

        if (Has(opt.Dir))
            return true;

        if (Has(opt.File))
            return true;

        if (Has(opt.BuildConf))
            return true;

        if (Has(opt.Args))
            return true;

        if (Has(opt.AutoRestore))
            return true;

        if (Has(opt.ParallelRestore))
            return true;

        if (Has(opt.NodeReuse))
            return true;

        if (Has(opt.LogFile))
            return true;

        if (Has(opt.BinLog))
            return true;

        if (Has(opt.TimeOutSec) && opt.TimeOutSec != DefaultOptions.TimeOutSec)
            return true;

        if (Has(opt.Verbosity) && opt.Verbosity != DefaultOptions.Verbosity)
            return true;

        if (Has(opt.LogAction) && opt.LogAction != DefaultOptions.LogAction)
            return true;

        return false;
    }

    public static bool FilledIn(DotNetResult? result)
    {
        if (result == null)
            return false;

        if (Has(result.HasExitCode) || Has(result.ExitCode))
            return true;

        if (Has(result.HasErrorText) || Has(result.ErrorText))
            return true;

        if (Has(result.HasOutputText) || Has(result.OutputText))
            return true;

        if (Has(result.HasTimeOut))
            return true;

        if (Has(result.Opt))
            return true;

        if (Has(result.Args))
            return true;

        // Outcommented: These mess with things or are irrelevant.

        //if (Has(result.Successful)) 
        //    return true; 
       
        //if (Has(result.Text)) 
        //    return true; 
              
        //if (Has(result.HasErrorInOutput))
        //    return true;

        return false;
    }
}

/// <inheritdoc cref="_dotnetfilledinhelper" />
public static class DotNetFilledInHelper
{
    /// <inheritdoc cref="_filledin" />
    public static bool FilledIn([NotNullWhen(true )]      DotNetArgs?    args  ) =>  DotNetFilledInUtil.FilledIn(args);
    /// <inheritdoc cref="_filledin" />
    public static bool FilledIn([NotNullWhen(true )]      DotNetOptions  opt   ) =>  DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_filledin" />
    public static bool FilledIn([NotNullWhen(true )]      DotNetOptions? opt   ) =>  DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_filledin" />
    public static bool FilledIn([NotNullWhen(true )]      DotNetResult?  result) =>  DotNetFilledInUtil.FilledIn(result);
    /// <inheritdoc cref="_has" />
    public static bool Has     ([NotNullWhen(true )]      DotNetArgs?    args  ) =>  DotNetFilledInUtil.FilledIn(args);
    /// <inheritdoc cref="_has" />
    public static bool Has     ([NotNullWhen(true )]      DotNetOptions  opt   ) =>  DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_has" />
    public static bool Has     ([NotNullWhen(true )]      DotNetOptions? opt   ) =>  DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_has" />
    public static bool Has     ([NotNullWhen(true )]      DotNetResult?  result) =>  DotNetFilledInUtil.FilledIn(result);
    /// <inheritdoc cref="_isnully" />
    public static bool IsNully ([NotNullWhen(false)]      DotNetArgs?    args  ) => !DotNetFilledInUtil.FilledIn(args);
    /// <inheritdoc cref="_isnully" />
    public static bool IsNully ([NotNullWhen(false)]      DotNetOptions  opt   ) => !DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_isnully" />
    public static bool IsNully ([NotNullWhen(false)]      DotNetOptions? opt   ) => !DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_isnully" />
    public static bool IsNully ([NotNullWhen(false)]      DotNetResult?  result) => !DotNetFilledInUtil.FilledIn(result);
}

/// <inheritdoc cref="_dotnetfilledinextensions" />
public static class DotNetFilledInExtensions
{
    /// <inheritdoc cref="_filledin" />
    public static bool FilledIn([NotNullWhen(true )] this DotNetArgs?    args  ) =>  DotNetFilledInUtil.FilledIn(args);
    /// <inheritdoc cref="_filledin" />
    public static bool FilledIn([NotNullWhen(true )] this DotNetOptions  opt   ) =>  DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_filledin" />
    public static bool FilledIn([NotNullWhen(true )] this DotNetOptions? opt   ) =>  DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_filledin" />
    public static bool FilledIn([NotNullWhen(true )] this DotNetResult?  result) =>  DotNetFilledInUtil.FilledIn(result);
    /// <inheritdoc cref="_isnully" />
    public static bool IsNully ([NotNullWhen(false)] this DotNetArgs?    args  ) => !DotNetFilledInUtil.FilledIn(args);
    /// <inheritdoc cref="_isnully" />
    public static bool IsNully ([NotNullWhen(false)] this DotNetOptions  opt   ) => !DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_isnully" />
    public static bool IsNully ([NotNullWhen(false)] this DotNetOptions? opt   ) => !DotNetFilledInUtil.FilledIn(opt);
    /// <inheritdoc cref="_isnully" />
    public static bool IsNully ([NotNullWhen(false)] this DotNetResult?  result) => !DotNetFilledInUtil.FilledIn(result);

    internal static bool Has(this DotNetArgs? args, string part) => DotNetFilledInUtil.FilledIn(args, part);

    // TODO: Move to Existence.Core and add all the fun with flags.
    internal static bool Has(this string whole, string part) => DotNetFilledInUtil.FilledIn(whole, part);

    // TODO: Move to Existence.Core and add all the fun with flags.
    internal static bool LeftIs(this string whole, string part) => DotNetFilledInUtil.LeftIs(whole, part);
}
