// ReSharper disable VariableCanBeNotNullable
// ReSharper disable ConvertToConstant.Local

namespace JJ.Framework.Conversion.Core.Tests;

[TestClass]
public class ConverterTests
{
    private const double DELTA = 0.0000001;
    private static readonly CultureInfo _nlNL = CultureInfo.GetCultureInfo("nl-NL");
    private static readonly string? _nullText = null;
    private static readonly string  _empty = "";
    private static readonly string  _space = " ";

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
        object? textObj = "2";
        byte num = textObj.To<byte>();
        AreEqual(2, num);
    }

    [TestMethod]
    public void Test_Converter_TextToByte_Nullable()
    {
        string? text = "3";
        byte? num = text.To<byte?>();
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
        object? textObj = "-5";
        sbyte num = textObj.To<sbyte>();
        AreEqual(-5, num);
    }

    [TestMethod]
    public void Test_Converter_TextToSByte_Nullable()
    {
        string? text = "6";
        sbyte? num = text.To<sbyte?>();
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
        object? textObj = "-11";
        short num = textObj.To<short>();
        AreEqual(-11, num);
    }

    [TestMethod]
    public void Test_Converter_TextToShort_Nullable()
    {
        string? text = "-12";
        short? num = text.To<short?>();
        AreEqual<short?>(-12, num);
    }

    [TestMethod]
    public void Test_Converter_TextToShort_Nully()
    {
        IsNull(_nullText.To<short?>());
        IsNull(_empty   .To<short?>());
        IsNull(_space   .To<short?>());
    }

    [TestMethod]
    public void Test_Converter_TextToShort_NullToNotNull_Exception()
    {
        string? nullText = null;
        // TODO: No clear Exception message.
        //short? num = nullText.To<short>();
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
        object? textObj = "21";
        ushort num = textObj.To<ushort>();
        AreEqual(21, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUShort_Nullable()
    {
        string? text = "22";
        ushort? num = text.To<ushort?>();
        AreEqual<ushort?>(22, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUShort_Nully()
    {
        IsNull(_nullText.To<ushort?>());
        IsNull(_empty   .To<ushort?>());
        IsNull(_space   .To<ushort?>());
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
        object? textObj = "-31";
        int num = textObj.To<int>();
        AreEqual(-31, num);
    }

    [TestMethod]
    public void Test_Converter_TextToInt_Nullable()
    {
        string? text = "-32";
        int? num = text.To<int?>();
        AreEqual(-32, num);
    }

    [TestMethod]
    public void Test_Converter_TextToInt_Nully()
    {
        IsNull(_nullText.To<int?>());
        IsNull(_empty   .To<int?>());
        IsNull(_space   .To<int?>());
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
        object? textObj = "41";
        uint num = textObj.To<uint>();
        AreEqual<uint>(41, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUInt_Nullable()
    {
        string? text = "42";
        uint? num = text.To<uint?>();
        AreEqual<uint?>(42, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUInt_Nully()
    {
        IsNull(_nullText.To<uint?>());
        IsNull(_empty   .To<uint?>());
        IsNull(_space   .To<uint?>());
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
        object? textObj = "-51";
        long num = textObj.To<long>();
        AreEqual(-51, num);
    }

    [TestMethod]
    public void Test_Converter_TextToLong_Nullable()
    {
        string? text = "52";
        long? num = text.To<long?>();
        AreEqual(52, num);
    }

    [TestMethod]
    public void Test_Converter_TextToLong_Nully()
    {
        IsNull(_nullText.To<long?>());
        IsNull(_empty   .To<long?>());
        IsNull(_space   .To<long?>());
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
        object? textObj = "61";
        ulong num = textObj.To<ulong>();
        AreEqual<ulong>(61, num);
    }

    [TestMethod]
    public void Test_Converter_TextToULong_Nullable()
    {
        string? text = "62";
        ulong? num = text.To<ulong?>();
        AreEqual<ulong?>(62, num);
    }

    [TestMethod]
    public void Test_Converter_TextToULong_Nully()
    {
        IsNull(_nullText.To<ulong?>());
        IsNull(_empty   .To<ulong?>());
        IsNull(_space   .To<ulong?>());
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
        object? textObj = "-71";
        Int128 num = textObj.To<Int128>();
        AreEqual(-71, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToInt128_Nullable()
    {
        string? text = "72";
        Int128? num = text.To<Int128?>();
        AreEqual(72, num);
    }

    [TestMethod]
    public void Test_Converter_TextToInt128_Nully()
    {
        IsNull(_nullText.To<Int128?>());
        IsNull(_empty   .To<Int128?>());
        IsNull(_space   .To<Int128?>());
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
        object? textObj = "81";
        UInt128 num = textObj.To<UInt128>();
        AreEqual<UInt128>(81, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToUInt128_Nullable()
    {
        string? text = "82";
        UInt128? num = text.To<UInt128?>();
        AreEqual<UInt128?>(82, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUInt128_Nully()
    {
        IsNull(_nullText.To<UInt128?>());
        IsNull(_empty   .To<UInt128?>());
        IsNull(_space   .To<UInt128?>());
    }

    #endif

    // Text to IntPtr

    [TestMethod]
    public void Test_Converter_TextToIntPtr()
    {
        string text = "90";
        nint num = text.To<nint>();
        AreEqual((nint)90, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToIntPtr()
    {
        object? textObj = "-91";
        nint num = textObj.To<IntPtr>();
        AreEqual((nint)(-91), num);
    }

    [TestMethod]
    public void Test_Converter_TextToIntPtr_Nullable()
    {
        string? text = "92";
        nint? num = text.To<nint?>();
        AreEqual((nint)92, num);
    }

    [TestMethod]
    public void Test_Converter_TextToIntPtr_Nully()
    {
        IsNull(_nullText.To<nint?>());
        IsNull(_empty   .To<nint?>());
        IsNull(_space   .To<nint?>());
    }

    // Text to UIntPtr

    [TestMethod]
    public void Test_Converter_TextToUIntPtr()
    {
        string text = "100";
        nuint num = text.To<nuint>();
        AreEqual((nuint)100, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToUIntPtr()
    {
        object? textObj = "101";
        nuint num = textObj.To<nuint>();
        AreEqual((nuint)101, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUIntPtr_Nullable()
    {
        string? text = "102";
        nuint? num = text.To<nuint?>();
        AreEqual((nuint)102, num);
    }

    [TestMethod]
    public void Test_Converter_TextToUIntPtr_Nully()
    {
        IsNull(_nullText.To<nuint?>());
        IsNull(_empty   .To<nuint?>());
        IsNull(_space   .To<nuint?>());
    }

    // Text to Half

    #if NET5_0_OR_GREATER

    // TODO: Trouble parsing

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
    //    object? textObj = "-111.23";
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

    [TestMethod]
    public void Test_Converter_TextToHalf_Nully()
    {
        IsNull(_nullText.To<Half?>());
        IsNull(_empty   .To<Half?>());
        IsNull(_space   .To<Half?>());
    }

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
        object? textObj = "-123.45e-1";
        float num = textObj.To<float>();
        AreEqual(-12.345f, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToFloat_Nullable()
    {
        string? text = "135.79";
        float? num = text.To<float?>();
        AreEqual(135.79f, num);
    }

    [TestMethod]
    public void Test_Converter_TextToFloat_Nully()
    {
        IsNull(_nullText.To<float?>());
        IsNull(_empty   .To<float?>());
        IsNull(_space   .To<float?>());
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
        object? textObj = "-131.23e-1";
        double num = textObj.To<double>();
        AreEqual(-13.123, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextToDouble_Nullable()
    {
        string? text = "132.98";
        double? num = text.To<double?>();
        AreEqual(132.98, num);
    }

    [TestMethod]
    public void Test_Converter_TextToDouble_Nully()
    {
        IsNull(_nullText.To<double?>());
        IsNull(_empty   .To<double?>());
        IsNull(_space   .To<double?>());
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
        object? textObj = "-141.23";
        decimal num = textObj.To<decimal>();
        AreEqual(-141.23m, num);
    }

    [TestMethod]
    public void Test_Converter_TextToDecimal_Nullable()
    {
        string? text = "142.241";
        decimal? num = text.To<decimal?>();
        AreEqual(142.241m, num);
    }

    [TestMethod]
    public void Test_Converter_TextToDecimal_Nully()
    {
        IsNull(_nullText.To<decimal?>());
        IsNull(_empty   .To<decimal?>());
        IsNull(_space   .To<decimal?>());
    }

    // Text to Bool

    [TestMethod]
    public void Test_Converter_TextToBool()
    {
        string text = "True";
        bool num = text.To<bool>();
        AreEqual(true, num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToBool()
    {
        object? textObj = "false";
        bool num = textObj.To<bool>();
        AreEqual(false, num);
    }

    [TestMethod]
    public void Test_Converter_TextToBool_Nullable()
    {
        string? text = "true";
        bool? num = text.To<bool?>();
        AreEqual(true, num);
    }

    [TestMethod]
    public void Test_Converter_TextToBool_Nully()
    {
        IsNull(_nullText.To<bool?>());
        IsNull(_empty   .To<bool?>());
        IsNull(_space   .To<bool?>());
    }

    // Text to Guid

    [TestMethod]
    public void Test_Converter_TextToGuid()
    {
        string text = "123456890ABCDEF0123456789ABCDEF0";
        Guid num = text.To<Guid>();
        AreEqual(new Guid(text), num);
    }
    
    [TestMethod]
    public void Test_Converter_TextAsObjectToGuid()
    {
        object? textObj = "{ECC55B00-EC78-49C3-B371-493608F97FA6}";
        Guid num = textObj.To<Guid>();
        AreEqual(new Guid($"{textObj}"), num);
    }

    [TestMethod]
    public void Test_Converter_TextToGuid_Nullable()
    {
        string? text = "AAAAAAAA-BBBB-CCCC-DDDD-EEEEEEEEEEEE";
        Guid? num = text.To<Guid?>();
        AreEqual(new Guid(text), num);
    }

    [TestMethod]
    public void Test_Converter_TextToGuid_Nully()
    {
        IsNull(_nullText.To<Guid?>());
        IsNull(_empty   .To<Guid?>());
        IsNull(_space   .To<Guid?>());
    }

    [TestMethod]
    public void Test_Converter_TextToGuid_Zeroes()
    {
        AreEqual(Guid.Empty, "00000000-0000-0000-0000-000000000000".To<Guid>());
        AreEqual(Guid.Empty, "0".To<Guid>());
        AreEqual(Guid.Empty, "000000".To<Guid>());
    }


    [TestMethod]
    public void Test_Converter_TextToGuid_WhiteSpaceAndPunctuation_Tolerated()
    {
        // TODO: Ignoring all punctuation is a bit excessive. * should probably be rejected. { - , etc. (Guid-native characters) can be ignored.
        AreEqual(new Guid("123456890ABCDEF0123456789ABCDEF0"), "\t 12-34-56-  890*AB-C--DEF-012--34-5678--9A-}}BCDEF0}".To<Guid>());
    }

    [TestMethod]
    public void Test_Converter_TextToGuid_NotEnoughDigits_Exception()
    {
        Throws(() => "12345"                                .To<Guid>(), "wrong amount of digits");
        Throws(() => "100000000000000"                      .To<Guid>(), "wrong amount of digits");
        Throws(() => "0000000000003"                        .To<Guid>(), "wrong amount of digits");
        Throws(() => "000000000123"                         .To<Guid>(), "wrong amount of digits");
        Throws(() => "123456890ABCDEF0123456789ABCDEF0 1234".To<Guid>(), "wrong amount of digits");
    }

    // TODO: Always trim white space around values.

    // TODO: Enums
    // TODO: DateTime, TimeSpan
    // TODO: Additional timey types
    // TODO: Char and other texty types
    // TODO: More nullables and nulls
    // TODO: Empty string and white space input to non-null (exception).
    // TODO: Narrowing and widening conversions
    // TODO: To Text.
    // TODO: Between non-null types.
    // TODO: Between incompatible types.
    // TODO: Using FormatProvider parameter
}
