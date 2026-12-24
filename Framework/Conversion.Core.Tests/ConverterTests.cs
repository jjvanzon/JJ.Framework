// ReSharper disable VariableCanBeNotNullable
// ReSharper disable ConvertToConstant.Local

namespace JJ.Framework.Conversion.Core.Tests;

[TestClass]
public class ConverterTests
{
    private static readonly CultureInfo _nlNL = CultureInfo.GetCultureInfo("nl-NL");

    // Object

    [TestMethod]
    public void Test_Converter_ReferenceTypeToObject()
    {
        CultureInfo culture = _nlNL;
        object obj = culture.To<object>();
        NotNull(obj);
        AreEqual(culture, obj);
    }

    [TestMethod]
    public void Test_Converter_ReferenceTypeToObject_Nullable()
    {
        CultureInfo? culture = _nlNL;
        object? obj = culture.To<object>();
        NotNull(obj);
        AreEqual(culture, obj);
    }

    [TestMethod]
    public void Test_Converter_ReferenceTypeToObject_Null()
    {
        CultureInfo? culture = null;
        object? obj = culture.To<object>();
        IsNull(obj);
    }

    [TestMethod]
    public void Test_Converter_StructToObject()
    {
    }

    [TestMethod]
    public void Test_Converter_InterfaceToObject()
    {
    }

    [TestMethod]
    public void Test_Converter_TextToObject()
    {
        object obj = "hi".To<object>();
        AreEqual("hi", obj);
    }

    [TestMethod]
    public void Test_Converter_TextToObject_Nullable()
    {
        string? text = "hi";
        object? obj = text.To<object>();
        AreEqual("hi", obj);
    }

    [TestMethod]
    public void Test_Converter_TextToObject_Null()
    {
        string? text = null;
        object? obj = text.To<object>();
        IsNull(obj);
    }

    [TestMethod]
    public void Test_Converter_ToBaseClass()
    {
    }

    [TestMethod]
    public void Test_Converter_ToInterface()
    {
        CultureInfo culture = _nlNL;
        IFormatProvider intf = culture.To<IFormatProvider>();
        NotNull(intf);
        AreEqual(culture, intf);
    }

    [TestMethod]
    public void Test_Converter_ToInterface_Nullable()
    {
        CultureInfo? culture = _nlNL;
        IFormatProvider? intf = culture.To<IFormatProvider>();
        NotNull(intf);
        AreEqual(culture, intf);
    }

    [TestMethod]
    public void Test_Converter_ToInterface_Null()
    {
        CultureInfo? culture = null;
        IFormatProvider? intf = culture.To<IFormatProvider>();
        IsNull(intf);
    }

    // Nullable

    [TestMethod]
    public void Test_Converter_NullableReferenceTypeToNonNullable()
    {
    }

    [TestMethod]
    public void Test_Converter_NonNullableReferenceTypeToNullable()
    {
    }

    [TestMethod]
    public void Test_Converter_NullableStructToNonNullable()
    {
    }

    [TestMethod]
    public void Test_Converter_NonNullableStructToNullable()
    {
    }

    [TestMethod]
    public void Test_Converter_NullableInterfaceToNonNullable()
    {
    }

    [TestMethod]
    public void Test_Converter_NonNullableInterfaceToNullable()
    {
    }

    // Text to Short

    [TestMethod]
    public void Test_Converter_TextToShort()
    {
        string text = "10";
        short num = text.To<short>();
        AreEqual(10, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToShort()
    {
        object textObj = "-11";
        short num = textObj.To<short>();
        AreEqual(-11, num);
    }

    [TestMethod]
    public void Test_Converter_TextToShort_Nullable()
    {
        string? text = "-12";
        short? num = text.To<short>();
        AreEqual<short?>(-12, num);
    }

    [TestMethod]
    public void Test_Converter_TextToShort_Null()
    {
        string? nullText = null;
        // TODO: Cast from null reference type to null struct not working.
        //short? num = nullText.To<short>();
        //IsNull(num);
    }

    // Text to UShort

    [TestMethod]
    public void Test_Converter_TextToUShort()
    {
        string text = "20";
        ushort num = text.To<ushort>();
        AreEqual(20, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToUShort()
    {
        object textObj = "21";
        ushort num = textObj.To<ushort>();
        AreEqual(21, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUShort_Nullable()
    {
        string? text = "22";
        ushort? num = text.To<ushort>();
        AreEqual<ushort?>(22, num);
    }

    // Text to Int

    [TestMethod]
    public void Test_Converter_TextToInt()
    {
        string text = "30";
        int num = text.To<int>();
        AreEqual(30, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToInt()
    {
        object textObj = "-31";
        int num = textObj.To<int>();
        AreEqual(-31, num);
    }

    [TestMethod]
    public void Test_Converter_TextToInt_Nullable()
    {
        string? text = "-32";
        int? num = text.To<int>();
        AreEqual(-32, num);
    }

    // Text to UInt

    [TestMethod]
    public void Test_Converter_TextToUInt()
    {
        string text = "40";
        uint num = text.To<uint>();
        AreEqual<uint>(40, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToUInt()
    {
        object textObj = "41";
        uint num = textObj.To<uint>();
        AreEqual<uint>(41, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUInt_Nullable()
    {
        string? text = "42";
        uint? num = text.To<uint>();
        AreEqual<uint?>(42, num);
    }

    // Text to Long

    [TestMethod]
    public void Test_Converter_TextToLong()
    {
        string text = "50";
        long num = text.To<long>();
        AreEqual(50, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToLong()
    {
        object textObj = "-51";
        long num = textObj.To<long>();
        AreEqual(-51, num);
    }

    [TestMethod]
    public void Test_Converter_TextToLong_Nullable()
    {
        string? text = "52";
        long? num = text.To<long>();
        AreEqual(52, num);
    }

    // Text to ULong

    [TestMethod]
    public void Test_Converter_TextToULong()
    {
        string text = "60";
        ulong num = text.To<ulong>();
        AreEqual<ulong>(60, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToULong()
    {
        object textObj = "61";
        ulong num = textObj.To<ulong>();
        AreEqual<ulong>(61, num);
    }

    [TestMethod]
    public void Test_Converter_TextToULong_Nullable()
    {
        string? text = "62";
        ulong? num = text.To<ulong>();
        AreEqual<ulong?>(62, num);
    }

    // Text to Decimal

    [TestMethod]
    public void Test_Converter_TextToDecimal()
    {
        string text = "70";
        decimal num = text.To<decimal>();
        AreEqual(70, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToDecimal()
    {
        object textObj = "-71.23";
        decimal num = textObj.To<decimal>();
        AreEqual(-71.23m, num);
    }

    [TestMethod]
    public void Test_Converter_TextToDecimal_Nullable()
    {
        string? text = "789.012";
        decimal? num = text.To<decimal>();
        AreEqual(789.012m, num);
    }

    // Text to Int128

    #if NET7_0_OR_GREATER

    [TestMethod]
    public void Test_Converter_TextToInt128()
    {
        string text = "60";
        Int128 num = text.To<Int128>();
        AreEqual(60, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToInt128()
    {
        object textObj = "61";
        Int128 num = textObj.To<Int128>();
        AreEqual(61, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToInt128_Nullable()
    {
        string? text = "62";
        Int128? num = text.To<Int128>();
        AreEqual(62, num);
    }

    #endif

    // TODO: Higher and lower bittage for higher .NET versions.
    // TODO: All simple types
    // TODO: Enums
    // TODO: Chars
    // TODO: All sorts of texty types
    // TODO: More nullables and nulls
    // TODO: Empty string and white space input to non-null (exception) or null.
    // TODO:
    // TODO: Narrowing and widening conversions
    // TODO: Adding FormatProvider
}
