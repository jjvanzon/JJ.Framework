
```cs
    // These 2 overloads allow short and int comparison to work, which otherwise go to the object variant.
    // TODO: Apply pattern to other places, but first figure out why it works and does not without.
    
    //public static void AreEqual<T>(T? expected, T? actual, [ArgExpress(nameof(actual))] string expression = "") where T : struct
    //    => Check(expected, actual, expression, () => Equals(expected, actual));
    //
    //[Prio(1)]
    //public static void AreEqual<T>(T? expected, T? actual, string message, [ArgExpress(nameof(actual))] string expression = "") where T : struct
    //    => Check(expected, actual, expression + " " + message, () => Equals(expected, actual));

    ///// <inheritdoc cref="_to" />
    //[return: NotNullIfNotNull(nameof(source))]
    //public static TDest? To<TDest>(this string? source)
    //    where TDest : notnull
    //    => Converter.To<TDest>(source);

    ///// <inheritdoc cref="_to" />
    //[return: NotNullIfNotNull(nameof(source))]
    //public static TDest? To<TDest>(string? source)
    //    where TDest : notnull
    //{
    //    if (source == null) 
    //    {
    //        #pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
    //        return (TDest?)(object?)source;
    //        #pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
    //    }
    //
    //    Type destType = typeof(TDest);
    //
    //    // Enums
    //    if (destType.IsSubclassOf(typeof(Enum))) // TODO: Isn't there an IsEnum property we can use?
    //    {
    //        return (TDest)Enum.Parse(destType, source);
    //    }
    //
    //    // TODO: Nullable types, other specifics.
    //
    //    return (TDest)Convert.ChangeType(source, destType);
    //}

        // TODO: Ignoring all punctuation is a bit excessive. * should probably be rejected. { - , etc. (Guid-native characters) can be ignored.


        // TODO: Do not accept wrong integer values.
        //AreEqual((TestEnum)3, "3".To<TestEnum>());

    
    [TestMethod]
    public void Test_Conversion_TextToEnum_NumberFormat_Lenience()
    {
        // TODO: Accept number formats
        //AreEqual(Enum2, "2.0".To<TestEnum>());
    }


    //private static readonly IFormatProvider _defaultFormatProvider = GetCultureInfo("en-US");

```