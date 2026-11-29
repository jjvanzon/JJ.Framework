#pragma warning disable IDE1006 // Naming
// ReSharper disable CheckNamespace
// ReSharper disable UnusedType.Global
// ReSharper disable IdentifierTypo

namespace JJ.Framework.Compilation.Core.Tests.docs;

// These are structs, so their syntax colorings are unobtrusive.

/// <summary> 
/// Initialized options with dir, file and some logging auto-applied when using this helper.
/// Opt() and GetOpt() are synonyms here.
/// </summary>
public struct _getopt;

/// <summary>
/// ToString() would trigger a nullability compiler error,
/// if Has/FilledIn/IsNully NotNullWhen attribute set wrong.
/// </summary>
public struct _notnullwhentests;
