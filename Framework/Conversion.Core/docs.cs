#pragma warning disable IDE1006 // Naming rule violation
// ReSharper disable InconsistentNaming
// ReSharper disable UnusedType.Global
// ReSharper disable CheckNamespace

namespace JJ.Framework.Conversion.Core.docs;

/// <summary>
/// Converts between types using the conversion method 
/// most proper for those types.
/// Throws a meaningful error message if it fails.
/// Using a more specific conversion than this 
/// may perform (a little) better.
/// But to keep most of our sanity in tact,
/// we sometimes just want to convert from this to that
/// and not worry about it anymore.
/// </summary>
public struct _convert;

/// <inheritdoc cref="_convert" />
public struct _converter;

/// <inheritdoc cref="_convert" />
public struct _converterextensions;
