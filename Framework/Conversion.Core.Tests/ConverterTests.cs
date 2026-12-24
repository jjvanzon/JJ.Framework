// ReSharper disable VariableCanBeNotNullable
// ReSharper disable ConvertToConstant.Local

namespace JJ.Framework.Conversion.Core.Tests;

[TestClass]
public class ConverterTests
{
    private const double DELTA = 0.0000001;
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

    // Text to Byte

    [TestMethod]
    public void Test_Converter_TextToByte()
    {
        string text = "1";
        byte num = text.To<byte>();
        AreEqual(1, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToByte()
    {
        object textObj = "2";
        byte num = textObj.To<byte>();
        AreEqual(2, num);
    }

    [TestMethod]
    public void Test_Converter_TextToByte_Nullable()
    {
        string? text = "3";
        byte? num = text.To<byte>();
        AreEqual<byte?>(3, num);
    }

    // Text to SByte

    [TestMethod]
    public void Test_Converter_TextToSByte()
    {
        string text = "4";
        sbyte num = text.To<sbyte>();
        AreEqual(4, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToSByte()
    {
        object textObj = "-5";
        sbyte num = textObj.To<sbyte>();
        AreEqual(-5, num);
    }

    [TestMethod]
    public void Test_Converter_TextToSByte_Nullable()
    {
        string? text = "6";
        sbyte? num = text.To<sbyte>();
        AreEqual<sbyte?>(6, num);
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

    // Text to Int128

    #if NET7_0_OR_GREATER

    [TestMethod]
    public void Test_Converter_TextToInt128()
    {
        string text = "70";
        Int128 num = text.To<Int128>();
        AreEqual(70, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToInt128()
    {
        object textObj = "-71";
        Int128 num = textObj.To<Int128>();
        AreEqual(-71, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToInt128_Nullable()
    {
        string? text = "72";
        Int128? num = text.To<Int128>();
        AreEqual(72, num);
    }

    // Test to UInt128

    [TestMethod]
    public void Test_Converter_TextToUInt128()
    {
        string text = "80";
        UInt128 num = text.To<UInt128>();
        AreEqual<UInt128>(80, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToUInt128()
    {
        object textObj = "81";
        UInt128 num = textObj.To<UInt128>();
        AreEqual<UInt128>(81, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToUInt128_Nullable()
    {
        string? text = "82";
        UInt128? num = text.To<UInt128>();
        AreEqual<UInt128?>(82, num);
    }

    #endif

    // Text to IntPtr

    [TestMethod]
    public void Test_Converter_TextToIntPtr()
    {
        string text = "90";
        IntPtr num = text.To<IntPtr>();
        AreEqual((IntPtr)90, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToIntPtr()
    {
        object textObj = "-91";
        IntPtr num = textObj.To<IntPtr>();
        AreEqual((IntPtr)(-91), num);
    }

    [TestMethod]
    public void Test_Converter_TextToIntPtr_Nullable()
    {
        string? text = "92";
        IntPtr? num = text.To<IntPtr>();
        AreEqual((IntPtr)92, num);
    }

    // Text to UIntPtr

    [TestMethod]
    public void Test_Converter_TextToUIntPtr()
    {
        string text = "100";
        UIntPtr num = text.To<UIntPtr>();
        AreEqual((UIntPtr)100, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToUIntPtr()
    {
        object textObj = "101";
        UIntPtr num = textObj.To<UIntPtr>();
        AreEqual((UIntPtr)101, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUIntPtr_Nullable()
    {
        string? text = "102";
        UIntPtr? num = text.To<UIntPtr>();
        AreEqual((UIntPtr)102, num);
    }

    // Text to Half

    #if NET5_0_OR_GREATER

    //[TestMethod]
    //public void Test_Converter_TextToHalf()
    //{
    //    string text = "110";
    //    Half num = text.To<Half>();
    //    AreEqual(110, num);
    //}
    //
    //[TestMethod]
    //public void Test_Converter_TextAsObjectToHalf()
    //{
    //    object textObj = "-111.23";
    //    Half num = textObj.To<Half>();
    //    AreEqual(-111.23m, num);
    //}
    //
    //[TestMethod]
    //public void Test_Converter_TextToHalf_Nullable()
    //{
    //    string? text = "112.34";
    //    Half? num = text.To<Half>();
    //    AreEqual(112.34, num);
    //}

    #endif

    // Text to Float

    [TestMethod]
    public void Test_Converter_TextToFloat()
    {
        string text = "120";
        float num = text.To<float>();
        AreEqual(120, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToFloat()
    {
        object textObj = "-123.45e-1";
        float num = textObj.To<float>();
        AreEqual(-12.345f, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToFloat_Nullable()
    {
        string? text = "135.79";
        float? num = text.To<float>();
        AreEqual(135.79f, num);
    }

    // Text to Double

    [TestMethod]
    public void Test_Converter_TextToDouble()
    {
        string text = "130";
        double num = text.To<double>();
        AreEqual(130, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToDouble()
    {
        object textObj = "-131.23e-1";
        double num = textObj.To<double>();
        AreEqual(-13.123, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToDouble_Nullable()
    {
        string? text = "132.98";
        double? num = text.To<double>();
        AreEqual(132.98, num);
    }

    // Text to Decimal

    [TestMethod]
    public void Test_Converter_TextToDecimal()
    {
        string text = "140";
        decimal num = text.To<decimal>();
        AreEqual(140, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToDecimal()
    {
        object textObj = "-141.23";
        decimal num = textObj.To<decimal>();
        AreEqual(-141.23m, num);
    }

    [TestMethod]
    public void Test_Converter_TextToDecimal_Nullable()
    {
        string? text = "142.241";
        decimal? num = text.To<decimal>();
        AreEqual(142.241m, num);
    }

    // TODO: Boolean, Char, Guid, DateTime, TimeSpan
    // TODO: Enums
    // TODO: Additional texty types
    // TODO: Additional timey types
    // TODO: More nullables and nulls
    // TODO: Empty string and white space input to null or non-null (exception).
    // TODO: Narrowing and widening conversions
    // TODO: To Text.
    // TODO: Between incompatible types.
    // TODO: Using FormatProvider parameter
}
