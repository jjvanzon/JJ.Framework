#pragma warning disable IDE1006 // Naming rule violation
// ReSharper disable UnusedType.Global
// ReSharper disable IdentifierTypo
// ReSharper disable InvalidXmlDocComment
// ReSharper disable CheckNamespace

namespace JJ.Framework.Configuration.Core.Tests.Helpers.docs;

// These are structs, so their syntax colorings are unobtrusive.

/// <summary>
/// Saves and restores the current config files
/// and refreshes the config sections / flushes the config cache afterwards.
/// </summary>
public struct _inisolation;

/// <inheritdoc cref="_inisolation" />
public struct _isolatedwithtempfile;

/// <inheritdoc cref="_inisolation" />
/// <remarks>The loop iterations aren't isolated. The whole loop is.</remarks>
public struct _loopinisolation;