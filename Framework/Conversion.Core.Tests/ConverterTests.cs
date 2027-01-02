// ReSharper disable VariableCanBeNotNullable
// ReSharper disable ConvertToConstant.Local
// ReSharper disable InlineTemporaryVariable
// ReSharper disable UseSymbolAlias
// ReSharper disable NotAccessedField.Local
#pragma warning disable IDE0004 // Redundant cast
#pragma warning disable CA2263 // Prefer generic overload
#pragma warning disable CS0219 // Assigned but not used

namespace JJ.Framework.Conversion.Core.Tests;

[TestClass]
public class ConverterTests
{
    private static readonly CultureInfo _nlNL = GetCultureInfo("nl-NL");
    private static readonly CultureInfo _enUS = GetCultureInfo("en-US");

    private static readonly IFormatProvider _myIFormattable = _nlNL;

    private struct MyStruct
    {
        public int MyInt;
        public string MyText;
    }

    private readonly MyStruct _myStruct = new() { MyInt = 1, MyText = "Hi" };

    // Object/Composite

    [TestMethod]
    public void Test_Conversion_CompositeReferenceTypeToObject()
    {
        object obj = _nlNL.To<object>();
        NotNull(obj);
        AreEqual(_nlNL, obj);
    }

    [TestMethod]
    public void Test_Conversion_CompositeReferenceTypeToObject_NonGeneric()
    {
        object obj = _nlNL.To(typeof(object));
        NotNull(obj);
        AreEqual(_nlNL, obj);
    }

    [TestMethod]
    public void Test_Conversion_CompositeReferenceTypeToObject_NullyFilled()
    {
        CultureInfo? culture = _nlNL;
        object? obj = culture.To<object>();
        NotNull(obj);
        AreEqual(culture, obj);
    }

    [TestMethod]
    public void Test_Conversion_CompositeReferenceTypeToObject_Null()
    {
        CultureInfo? culture = null;
        object? obj = culture.To<object>();
        IsNull(obj);
    }

    [TestMethod]
    public void Test_Conversion_CompositeStructToObject()
    {
        object obj = _myStruct.To<object>();
        AreEqual(_myStruct, obj);
    }

    [TestMethod]
    public void Test_Conversion_CompositeStructToObject_NonGeneric()
    {
        object obj = _myStruct.To(typeof(object));
        AreEqual(_myStruct, obj);
    }

    [TestMethod]
    public void Test_Conversion_CompositeStructToObject_NullyFilled()
    {
        MyStruct? myStruct = _myStruct;
        object? obj = myStruct.To<object>();
        NotNull(obj);
        AreEqual(_myStruct, obj);
    }

    [TestMethod]
    public void Test_Conversion_CompositeStructToObject_Null()
    {
        MyStruct? myStruct = null;
        object? obj = myStruct.To<object>();
        IsNull(obj);
    }

    [TestMethod]
    public void Test_Conversion_InterfaceToObject()
    {
        object obj = _myIFormattable.To<object>();
        AreEqual(_myIFormattable, obj);
    }

    [TestMethod]
    public void Test_Conversion_InterfaceToObject_NonGeneric()
    {
        object obj = _myIFormattable.To(typeof(object));
        AreEqual(_myIFormattable, obj);
    }

    [TestMethod]
    public void Test_Conversion_InterfaceToObject_NullyFilled()
    {
        IFormatProvider? myIFormattable = _myIFormattable;
        object? obj = myIFormattable.To<object>();
        NotNull(obj);
        AreEqual(myIFormattable, obj);
    }

    [TestMethod]
    public void Test_Conversion_InterfaceToObject_Null()
    {
        IFormatProvider? myIFormattable = null;
        object? obj = myIFormattable.To<object>();
        IsNull(obj);
    }

    [TestMethod]
    public void Test_Conversion_TextToObject()
    {
        object obj = "hi".To<object>();
        AreEqual("hi", obj);
    }

    [TestMethod]
    public void Test_Conversion_TextToObject_NullyFilled()
    {
        string? text = "hi";
        object? obj = text.To<object>();
        AreEqual("hi", obj);
    }

    [TestMethod]
    public void Test_Conversion_TextToObject_Null()
    {
        string? text = null;
        object? obj = text.To<object>();
        IsNull(obj);
    }

    [TestMethod]
    public void Test_Conversion_ToBaseClass()
    {
    }

    [TestMethod]
    public void Test_Conversion_ToBaseClass_NullyFilled()
    {
    }

    [TestMethod]
    public void Test_Conversion_ToBaseClass_Null()
    {
    }

    [TestMethod]
    public void Test_Conversion_ToDerivedClass()
    {
    }

    [TestMethod]
    public void Test_Conversion_ToDerivedClass_NullyFilled()
    {
    }

    [TestMethod]
    public void Test_Conversion_ToDerivedClass_Null()
    {
    }

    [TestMethod]
    public void Test_Conversion_ToDerivedClass__WrongType_Exception()
    {
    }

    [TestMethod]
    public void Test_Conversion_ToInterface()
    {
        CultureInfo culture = _nlNL;
        IFormatProvider intf = culture.To<IFormatProvider>();
        NotNull(intf);
        AreEqual(culture, intf);
    }

    [TestMethod]
    public void Test_Conversion_ToInterface_NullyFilled()
    {
        CultureInfo? culture = _nlNL;
        IFormatProvider intf = culture.To<IFormatProvider>();
        NotNull(intf);
        AreEqual(culture, intf);
    }

    [TestMethod]
    public void Test_Conversion_ToInterface_Null()
    {
        CultureInfo? culture = null;
        IFormatProvider? intf = culture.To<IFormatProvider>();
        IsNull(intf);
    }

    // Nullable

    [TestMethod]
    public void Test_Conversion_NullableReferenceTypeToNonNullable()
    {
    }

    [TestMethod]
    public void Test_Conversion_NonNullableReferenceTypeToNullable()
    {
    }

    [TestMethod]
    public void Test_Conversion_NullableStructToNonNullable()
    {
    }

    [TestMethod]
    public void Test_Conversion_NonNullableStructToNullable()
    {
    }

    [TestMethod]
    public void Test_Conversion_NullableInterfaceToNonNullable()
    {
    }

    [TestMethod]
    public void Test_Conversion_NonNullableInterfaceToNullable()
    {
    }
    
    // From Text

    // Text to Byte

    [TestMethod]
    public void Test_Conversion_TextToByte()
    {
        AreEqual(1, "1".To<byte>());
    }

    [TestMethod]
    public void Test_Conversion_TextToByte_NonGeneric()
    {
        AreEqual(1, (byte)"1".To(typeof(byte)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToByte_TextAsObj()
    {
        object? textObj = "2";
        byte num = textObj.To<byte>();
        AreEqual(2, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToByte_NullyFilled()
    {
        string? text = "3";
        byte? num = text.To<byte?>();
        AreEqual<byte?>(3, num);
    }

    // Text to SByte

    [TestMethod]
    public void Test_Conversion_TextToSByte()
    {
        AreEqual(5, "5".To<sbyte>());
    }

    [TestMethod]
    public void Test_Conversion_TextToSByte_NonGeneric()
    {
        AreEqual(5, (sbyte)"5".To(typeof(sbyte)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToSByte_TextAsObj()
    {
        object? textObj = "-6";
        sbyte num = textObj.To<sbyte>();
        AreEqual(-6, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToSByte_NullyFilled()
    {
        string? text = "7";
        sbyte? num = text.To<sbyte?>();
        AreEqual<sbyte?>(7, num);
    }

    // Text to Short

    [TestMethod]
    public void Test_Conversion_TextToShort()
    {
        AreEqual(10, "10".To<short>());
    }

    [TestMethod]
    public void Test_Conversion_TextToShort_NonGeneric()
    {
        AreEqual(10, (short)"10".To(typeof(short)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToShort_TextAsObj()
    {
        object? textObj = "-11";
        short num = textObj.To<short>();
        AreEqual(-11, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToShort_NullyFilled()
    {
        string? text = "-12";
        short? num = text.To<short?>();
        AreEqual<short?>(-12, num);
    }

    // Text to UShort

    [TestMethod]
    public void Test_Conversion_TextToUShort()
    {
        AreEqual(20, "20".To<ushort>());
    }

    [TestMethod]
    public void Test_Conversion_TextToUShort_NonGeneric()
    {
        AreEqual(20, (ushort)"20".To(typeof(ushort)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToUShort_TextAsObj()
    {
        object? textObj = "21";
        ushort num = textObj.To<ushort>();
        AreEqual(21, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToUShort_NullyFilled()
    {
        string? text = "22";
        ushort? num = text.To<ushort?>();
        AreEqual<ushort?>(22, num);
    }

    // Text to Int

    [TestMethod]
    public void Test_Conversion_TextToInt()
    {
        AreEqual(30, "30".To<int>());
    }

    [TestMethod]
    public void Test_Conversion_TextToInt_NonGeneric()
    {
        AreEqual(30, (int)"30".To(typeof(int)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToInt_TextAsObj()
    {
        object? textObj = "-31";
        int num = textObj.To<int>();
        AreEqual(-31, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToInt_NullyFilled()
    {
        string? text = "-32";
        int? num = text.To<int?>();
        AreEqual(-32, num);
    }

    // Text to UInt

    [TestMethod]
    public void Test_Conversion_TextToUInt()
    {
        AreEqual<uint>(40, "40".To<uint>());
    }

    [TestMethod]
    public void Test_Conversion_TextToUInt_NonGeneric()
    {
        AreEqual<uint>(40, (uint)"40".To(typeof(uint)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToUInt_TextAsObj()
    {
        object? textObj = "41";
        uint num = textObj.To<uint>();
        AreEqual<uint>(41, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToUInt_NullyFilled()
    {
        string? text = "42";
        uint? num = text.To<uint?>();
        AreEqual<uint?>(42, num);
    }

    // Text to Long

    [TestMethod]
    public void Test_Conversion_TextToLong()
    {
        AreEqual(50, "50".To<long>());
    }

    [TestMethod]
    public void Test_Conversion_TextToLong_NonGeneric()
    {
        AreEqual(50, (long)"50".To(typeof(long)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToLong_TextAsObj()
    {
        object? textObj = "-51";
        long num = textObj.To<long>();
        AreEqual(-51, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToLong_NullyFilled()
    {
        string? text = "52";
        long? num = text.To<long?>();
        AreEqual(52, num);
    }

    // Text to ULong

    [TestMethod]
    public void Test_Conversion_TextToULong()
    {
        AreEqual<ulong>(60, "60".To<ulong>());
    }

    [TestMethod]
    public void Test_Conversion_TextToULong_NonGeneric()
    {
        AreEqual<ulong>(60, (ulong)"60".To(typeof(ulong)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToULong_TextAsObj()
    {
        object? textObj = "61";
        ulong num = textObj.To<ulong>();
        AreEqual<ulong>(61, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToULong_NullyFilled()
    {
        string? text = "62";
        ulong? num = text.To<ulong?>();
        AreEqual<ulong?>(62, num);
    }

    // Text to Int128

    #if NET7_0_OR_GREATER

    [TestMethod]
    public void Test_Conversion_TextToInt128()
    {
        AreEqual(70, "70".To<Int128>());
    }

    [TestMethod]
    public void Test_Conversion_TextToInt128_NonGeneric()
    {
        AreEqual(70, (Int128)"70".To(typeof(Int128)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToInt128_TextAsObj()
    {
        object? textObj = "-71";
        Int128 num = textObj.To<Int128>();
        AreEqual(-71, num);
    }
    
    [TestMethod]
    public void Test_Conversion_TextToInt128_NullyFilled()
    {
        string? text = "72";
        Int128? num = text.To<Int128?>();
        AreEqual(72, num);
    }

    // Test to UInt128

    [TestMethod]
    public void Test_Conversion_TextToUInt128()
    {
        AreEqual<UInt128>(80, "80".To<UInt128>());
    }

    [TestMethod]
    public void Test_Conversion_TextToUInt128_NonGeneric()
    {
        AreEqual<UInt128>(80, (UInt128)"80".To(typeof(UInt128)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToUInt128_TextAsObj()
    {
        object? textObj = "81";
        UInt128 num = textObj.To<UInt128>();
        AreEqual<UInt128>(81, num);
    }
    
    [TestMethod]
    public void Test_Conversion_TextToUInt128_NullyFilled()
    {
        string? text = "82";
        UInt128? num = text.To<UInt128?>();
        AreEqual<UInt128?>(82, num);
    }

    #endif

    // Text to IntPtr

    [TestMethod]
    public void Test_Conversion_TextToIntPtr()
    {
        AreEqual((nint)90, "90".To<nint>());
    }

    [TestMethod]
    public void Test_Conversion_TextToIntPtr_NonGeneric()
    {
        AreEqual((nint)90, (nint)"90".To(typeof(nint)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToIntPtr_TextAsObj()
    {
        object? textObj = "-91";
        nint num = textObj.To<IntPtr>();
        AreEqual((nint)(-91), num);
    }

    [TestMethod]
    public void Test_Conversion_TextToIntPtr_NullyFilled()
    {
        string? text = "92";
        nint? num = text.To<nint?>();
        AreEqual((nint)92, num);
    }

    // Text to UIntPtr

    [TestMethod]
    public void Test_Conversion_TextToUIntPtr()
    {
        AreEqual((nuint)100, "100".To<nuint>());
    }

    [TestMethod]
    public void Test_Conversion_TextToUIntPtr_NonGeneric()
    {
        AreEqual((nuint)100, (nuint)"100".To(typeof(nuint)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToUIntPtr_TextAsObj()
    {
        object? textObj = "101";
        nuint num = textObj.To<nuint>();
        AreEqual((nuint)101, num);
    }

    [TestMethod]
    public void Test_Conversion_TextToUIntPtr_NullyFilled()
    {
        string? text = "102";
        nuint? num = text.To<nuint?>();
        AreEqual((nuint)102, num);
    }

    // Text to Half

    #if NET6_0_OR_GREATER

    [TestMethod]
    public void Test_Conversion_TextToHalf()
    {
        AreEqual((Half)1.1, "1.1".To<Half>());
    }

    [TestMethod]
    public void Test_Conversion_TextToHalf_NonGeneric()
    {
        AreEqual((Half)1.1, (Half)"1.1".To(typeof(Half)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToHalf_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = "-111.2";
        Half num = textObj.To<Half>();
        AreEqual((Half)(-111.2), num);
    });
    
    [TestMethod]
    public void Test_Conversion_TextToHalf_NullyFilled() => WithEnUS(() =>
    {
        string? text = "1.23e1";
        Half? num = text.To<Half>();
        AreEqual((Half)12.3, num);
    });

    #endif

    // Text to Float

    [TestMethod]
    public void Test_Conversion_TextToFloat()
    {
        AreEqual(120, "120".To<float>());
    }

    [TestMethod]
    public void Test_Conversion_TextToFloat_NonGeneric()
    {
        AreEqual(120, (float)"120".To(typeof(float)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToFloat_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = "-121.23e-1";
        float num = textObj.To<float>();
        AreEqual(-12.123f, num);
    });
    
    [TestMethod]
    public void Test_Conversion_TextToFloat_NullyFilled() => WithEnUS(() =>
    {
        string? text = "122.98";
        float? num = text.To<float?>();
        AreEqual(122.98f, num);
    });

    // Text to Double

    [TestMethod]
    public void Test_Conversion_TextToDouble()
    {
        AreEqual(130, "130".To<double>());
    }

    [TestMethod]
    public void Test_Conversion_TextToDouble_NonGeneric()
    {
        AreEqual(130, (double)"130".To(typeof(double)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToDouble_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = "-131.23e-1";
        double num = textObj.To<double>();
        AreEqual(-13.123, num);
    });
    
    [TestMethod]
    public void Test_Conversion_TextToDouble_NullyFilled() => WithEnUS(() =>
    {
        string? text = "132.98";
        double? num = text.To<double?>();
        AreEqual(132.98, num);
    });

    // Text to Decimal

    [TestMethod]
    public void Test_Conversion_TextToDecimal()
    {
        AreEqual(140, "140".To<decimal>());
    }

    [TestMethod]
    public void Test_Conversion_TextToDecimal_NonGeneric()
    {
        AreEqual(140, (decimal)"140".To(typeof(decimal)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToDecimal_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = "-141.23";
        decimal num = textObj.To<decimal>();
        AreEqual(-141.23m, num);
    });

    [TestMethod]
    public void Test_Conversion_TextToDecimal_NullyFilled() => WithEnUS(() =>
    {
        string? text = "142.567e-2";
        decimal? num = text.To<decimal?>();
        AreEqual(1.42567m, num);
    });

    // Text to Bool

    [TestMethod]
    public void Test_Conversion_TextToBool()
    {
        AreEqual(true, "True".To<bool>());
    }

    [TestMethod]
    public void Test_Conversion_TextToBool_NonGeneric()
    {
        AreEqual(true, (bool)"True".To(typeof(bool)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToBool_TextAsObj()
    {
        object? textObj = "false";
        bool val = textObj.To<bool>();
        AreEqual(false, val);
    }

    [TestMethod]
    public void Test_Conversion_TextToBool_NullyFilled()
    {
        string? text = "true";
        bool? val = text.To<bool?>();
        AreEqual(true, val);
    }

    // Text to Guid

    [TestMethod]
    public void Test_Conversion_TextToGuid()
    {
        string text = "123456890ABCDEF0123456789ABCDEF0";
        AreEqual(new Guid(text), text.To<Guid>());
    }

    [TestMethod]
    public void Test_Conversion_TextToGuid_NonGeneric()
    {
        string text = "123456890ABCDEF0123456789ABCDEF0";
        AreEqual(new Guid(text), (Guid)text.To(typeof(Guid)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToGuid_TextAsObj()
    {
        object? textObj = "{ECC55B00-EC78-49C3-B371-493608F97FA6}";
        Guid val = textObj.To<Guid>();
        AreEqual(new Guid($"{textObj}"), val);
    }

    [TestMethod]
    public void Test_Conversion_TextToGuid_NullyFilled()
    {
        string? text = "AAAAAAAA-BBBB-CCCC-DDDD-EEEEEEEEEEEE";
        Guid? val = text.To<Guid?>();
        AreEqual(new Guid(text), val);
    }

    [TestMethod]
    public void Test_Conversion_TextToGuid_Zeroes()
    {
        AreEqual(Guid.Empty, "00000000-0000-0000-0000-000000000000".To<Guid>());
        AreEqual(Guid.Empty, "0".To<Guid>());
        AreEqual(Guid.Empty, "000000".To<Guid>());
    }

    [TestMethod]
    public void Test_Conversion_TextToGuid_WhiteSpace_AndCertainPunctuation_Tolerated()
    {
        AreEqual(new Guid("123456890ABCDEF0123456789ABCDEF0"), "\r 12-34-56-  890AB-C--DEF-012--34-5678--9A-}}BCDEF0}".To<Guid>());
    }

    [TestMethod]
    public void Test_Conversion_TextToGuid_DigitCountWrong_Exception()
    {
        Throws(() => "12345"                                .To<Guid>(), "wrong amount of digits");
        Throws(() => "100000000000000"                      .To<Guid>(), "wrong amount of digits");
        Throws(() => "0000000000003"                        .To<Guid>(), "wrong amount of digits");
        Throws(() => "000000000123"                         .To<Guid>(), "wrong amount of digits");
        Throws(() => "123456890ABCDEF0123456789ABCDEF0 1234".To<Guid>(), "wrong amount of digits");
    }

    // Text to Enum

    [TestMethod]
    public void Test_Conversion_TextToEnum()
    {
        AreEqual(Undefined, "Undefined".To<TestEnum>());
        AreEqual(Undefined, "0"        .To<TestEnum>());
        AreEqual(Enum1,     "Enum1"    .To<TestEnum>());
        AreEqual(Enum1,     "1"        .To<TestEnum>());
        AreEqual(Enum2,     "Enum2"    .To<TestEnum>());
        AreEqual(Enum2,     "2"        .To<TestEnum>());
    }

    [TestMethod]
    public void Test_Conversion_TextToEnum_NonGeneric()
    {
        AreEqual(Undefined, (TestEnum)"Undefined".To(typeof(TestEnum)));
        AreEqual(Undefined, (TestEnum)"0"        .To(typeof(TestEnum)));
        AreEqual(Enum1,     (TestEnum)"Enum1"    .To(typeof(TestEnum)));
        AreEqual(Enum1,     (TestEnum)"1"        .To(typeof(TestEnum)));
        AreEqual(Enum2,     (TestEnum)"Enum2"    .To(typeof(TestEnum)));
        AreEqual(Enum2,     (TestEnum)"2"        .To(typeof(TestEnum)));
    }
    
    [TestMethod]
    public void Test_Conversion_TextToEnum_TextAsObj()
    {
        object? text = "1";
        AreEqual(Enum1, text.To<TestEnum>());
    }

    [TestMethod]
    public void Test_Conversion_TextToEnum_NullyFilled()
    {
        string? text = "Enum2";
        TestEnum? val = text.To<TestEnum?>();
        AreEqual(Enum2, val);
    }

    [TestMethod]
    public void Test_Conversion_TextToEnum_WrongValue_Throws()
    {
        Throws(() => "Wrong".To<TestEnum>());
        Throws(() => "300".To<TestEnum>(), "TestEnum value 300 not valid");
        Throws(() => "-1".To<TestEnum>(), "TestEnum value -1 not valid");
    }

    // Text to DateTime

    private const string DATE_TEST_TEXT = "2026-12-26";
    private const string TIME_TEST_TEXT = "19:16:45.6789012";
    private const string DATE_TIME_TEST_TEXT = $"{DATE_TEST_TEXT} {TIME_TEST_TEXT}";

    [TestMethod]
    public void Test_Conversion_TextToDateTime() => WithEnUS(() =>
    {
        AssertDateTime(DATE_TIME_TEST_TEXT.To<DateTime>());
    });

    [TestMethod]
    public void Test_Conversion_TextToDateTime_NonGeneric() => WithEnUS(() =>
    {
        AssertDateTime((DateTime)DATE_TIME_TEST_TEXT.To(typeof(DateTime)));
    });
    
    [TestMethod]
    public void Test_Conversion_TextToDateTime_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = DATE_TIME_TEST_TEXT;
        DateTime val = textObj.To<DateTime>();
        AssertDateTime(val);
    });

    [TestMethod]
    public void Test_Conversion_TextToDateTime_NullyFilled() => WithEnUS(() =>
    {
        string? text = DATE_TIME_TEST_TEXT;
        DateTime? val = text.To<DateTime?>();
        AssertDateTime(val);
    });

    private void AssertDateTime(DateTime? nullable)
    {
        NotNull(nullable);

        DateTime val = nullable.Value;

        AreEqual(2026, val.Year);
        AreEqual(12,   val.Month);
        AreEqual(26,   val.Day);
        AreEqual(19,   val.Hour);
        AreEqual(16,   val.Minute);
        AreEqual(45,   val.Second);
        AreEqual(678,  val.Millisecond);
        #if NET7_0_OR_GREATER
        AreEqual(901,  val.Microsecond);
        AreEqual(200,  val.Nanosecond);
        #endif
    }

    // Test to DateTimeOffset

    [TestMethod]
    public void Test_Conversion_TextToDateTimeOffset() => WithEnUS(() =>
    {
        AssertDateTimeOffset(DATE_TIME_TEST_TEXT.To<DateTimeOffset>());
    });

    [TestMethod]
    public void Test_Conversion_TextToDateTimeOffset_NonGeneric() => WithEnUS(() =>
    {
        AssertDateTimeOffset((DateTimeOffset)DATE_TIME_TEST_TEXT.To(typeof(DateTimeOffset)));
    });
    
    [TestMethod]
    public void Test_Conversion_TextToDateTimeOffset_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = DATE_TIME_TEST_TEXT;
        DateTimeOffset val = textObj.To<DateTimeOffset>();
        AssertDateTimeOffset(val);
    });

    [TestMethod]
    public void Test_Conversion_TextToDateTimeOffset_NullyFilled() => WithEnUS(() =>
    {
        string? text = DATE_TIME_TEST_TEXT;
        DateTimeOffset? val = text.To<DateTimeOffset?>();
        AssertDateTimeOffset(val);
    });

    private void AssertDateTimeOffset(DateTimeOffset? nullable)
    {
        NotNull(nullable);

        DateTimeOffset val = nullable.Value;

        AreEqual(2026, val.Year);
        AreEqual(12,   val.Month);
        AreEqual(26,   val.Day);
        AreEqual(19,   val.Hour);
        AreEqual(16,   val.Minute);
        AreEqual(45,   val.Second);
        AreEqual(678,  val.Millisecond);
        #if NET7_0_OR_GREATER
        AreEqual(901,  val.Microsecond);
        AreEqual(200,  val.Nanosecond);
        #endif
    }

    // Text to TimeSpan

    [TestMethod]
    public void Test_Conversion_TextToTimeSpan() => WithEnUS(() =>
    {
        AssertTimeSpan(TIME_TEST_TEXT.To<TimeSpan>());
    });

    [TestMethod]
    public void Test_Conversion_TextToTimeSpan_NonGeneric() => WithEnUS(() =>
    {
        AssertTimeSpan((TimeSpan)TIME_TEST_TEXT.To(typeof(TimeSpan)));
    });
    
    [TestMethod]
    public void Test_Conversion_TextToTimeSpan_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = TIME_TEST_TEXT;
        TimeSpan val = textObj.To<TimeSpan>();
        AssertTimeSpan(val);
    });

    [TestMethod]
    public void Test_Conversion_TextToTimeSpan_NullyFilled() => WithEnUS(() =>
    {
        string? text = TIME_TEST_TEXT;
        TimeSpan? val = text.To<TimeSpan?>();
        AssertTimeSpan(val);
    });

    private void AssertTimeSpan(TimeSpan? nullable)
    {
        NotNull(nullable);

        TimeSpan val = nullable.Value;

        AreEqual(19,   val.Hours);
        AreEqual(16,   val.Minutes);
        AreEqual(45,   val.Seconds);
        AreEqual(678,  val.Milliseconds);
        #if NET7_0_OR_GREATER
        AreEqual(901,  val.Microseconds);
        AreEqual(200,  val.Nanoseconds);
        #endif
    }

    #if NET6_0_OR_GREATER
    
    // Text to DateOnly
    
    [TestMethod]
    public void Test_Conversion_TextToDateOnly() => WithEnUS(() =>
    {
        AssertDateOnly(DATE_TEST_TEXT.To<DateOnly>());
    });
    
    [TestMethod]
    public void Test_Conversion_TextToDateOnly_NonGeneric() => WithEnUS(() =>
    {
        AssertDateOnly((DateOnly)DATE_TEST_TEXT.To(typeof(DateOnly)));
    });
    
    [TestMethod]
    public void Test_Conversion_TextToDateOnly_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = DATE_TEST_TEXT;
        DateOnly val = textObj.To<DateOnly>();
        AssertDateOnly(val);
    });

    [TestMethod]
    public void Test_Conversion_TextToDateOnly_NullyFilled() => WithEnUS(() =>
    {
        string? text = DATE_TEST_TEXT;
        DateOnly? val = text.To<DateOnly?>();
        AssertDateOnly(val);
    });

    private void AssertDateOnly(DateOnly? nullable)
    {
        NotNull(nullable);

        DateOnly val = nullable.Value;

        AreEqual(2026, val.Year);
        AreEqual(12,   val.Month);
        AreEqual(26,   val.Day);
    }

    // Text to TimeOnly
    
    [TestMethod]
    public void Test_Conversion_TextToTimeOnly() => WithEnUS(() =>
    {
        AssertTimeOnly(TIME_TEST_TEXT.To<TimeOnly>());
    });
    
    [TestMethod]
    public void Test_Conversion_TextToTimeOnly_NonGeneric() => WithEnUS(() =>
    {
        AssertTimeOnly((TimeOnly)TIME_TEST_TEXT.To(typeof(TimeOnly)));
    });
    
    [TestMethod]
    public void Test_Conversion_TextToTimeOnly_TextAsObj() => WithEnUS(() =>
    {
        object? textObj = TIME_TEST_TEXT;
        TimeOnly val = textObj.To<TimeOnly>();
        AssertTimeOnly(val);
    });

    [TestMethod]
    public void Test_Conversion_TextToTimeOnly_NullyFilled() => WithEnUS(() =>
    {
        string? text = TIME_TEST_TEXT;
        TimeOnly? val = text.To<TimeOnly?>();
        AssertTimeOnly(val);
    });

    private void AssertTimeOnly(TimeOnly? nullable)
    {
        NotNull(nullable);

        TimeOnly val = nullable.Value;

        AreEqual(19,   val.Hour);
        AreEqual(16,   val.Minute);
        AreEqual(45,   val.Second);
        AreEqual(678,  val.Millisecond);
        #if NET7_0_OR_GREATER
        AreEqual(901,  val.Microsecond);
        AreEqual(200,  val.Nanosecond);
        #endif
    }

    #endif

    // Edge Cases

    [TestMethod]
    public void Test_Conversion_TextToSimpleType_Nullies()
    {
        string?[] nullies = [ null, "", " "];

        foreach (string? nully in nullies)
        {
            // Integers
            IsNull(nully.To<byte          ?>());
            IsNull(nully.To<sbyte         ?>());
            IsNull(nully.To<short         ?>());
            IsNull(nully.To<ushort        ?>());
            IsNull(nully.To<int           ?>());
            IsNull(nully.To<uint          ?>());
            IsNull(nully.To<long          ?>());
            IsNull(nully.To<ulong         ?>());
            IsNull(nully.To<nint          ?>());
            IsNull(nully.To<nuint         ?>());
            #if NET7_0_OR_GREATER         
            IsNull(nully.To<Int128        ?>());
            IsNull(nully.To<UInt128       ?>());
            #endif                        

            // Non-Integers
            #if NET6_0_OR_GREATER         
            IsNull(nully.To<Half          ?>());
            #endif
            IsNull(nully.To<float         ?>());
            IsNull(nully.To<double        ?>());
            IsNull(nully.To<decimal       ?>());

            // Date/Time
            IsNull(nully.To<DateTime      ?>());
            IsNull(nully.To<DateTimeOffset?>());
            IsNull(nully.To<TimeSpan      ?>());
            #if NET6_0_OR_GREATER
            IsNull(nully.To<DateOnly      ?>());
            IsNull(nully.To<TimeOnly      ?>());
            #endif

            // Other
            IsNull(nully.To<bool          ?>());
            IsNull(nully.To<Guid          ?>());
            IsNull(nully.To<TestEnum      ?>());
        }
    }

    [TestMethod]
    public void Test_Conversion_TextToSimpleType_Nullies_NonGeneric()
    {
        string?[] nullies = [ null, "", " "];

        foreach (string? nully in nullies)
        {
            // Integers
            IsNull(nully.To(typeof(byte          ?)));
            IsNull(nully.To(typeof(sbyte         ?)));
            IsNull(nully.To(typeof(short         ?)));
            IsNull(nully.To(typeof(ushort        ?)));
            IsNull(nully.To(typeof(int           ?)));
            IsNull(nully.To(typeof(uint          ?)));
            IsNull(nully.To(typeof(long          ?)));
            IsNull(nully.To(typeof(ulong         ?)));
            IsNull(nully.To(typeof(nint          ?)));
            IsNull(nully.To(typeof(nuint         ?)));
            #if NET7_0_OR_GREATER         
            IsNull(nully.To(typeof(Int128        ?)));
            IsNull(nully.To(typeof(UInt128       ?)));
            #endif                        

            // Non-Integers
            #if NET6_0_OR_GREATER         
            IsNull(nully.To(typeof(Half          ?)));
            #endif
            IsNull(nully.To(typeof(float         ?)));
            IsNull(nully.To(typeof(double        ?)));
            IsNull(nully.To(typeof(decimal       ?)));

            // Date/Time
            IsNull(nully.To(typeof(DateTime      ?)));
            IsNull(nully.To(typeof(DateTimeOffset?)));
            IsNull(nully.To(typeof(TimeSpan      ?)));
            #if NET6_0_OR_GREATER
            IsNull(nully.To(typeof(DateOnly      ?)));
            IsNull(nully.To(typeof(TimeOnly      ?)));
            #endif

            // Other
            IsNull(nully.To(typeof(bool          ?)));
            IsNull(nully.To(typeof(Guid          ?)));
            IsNull(nully.To(typeof(TestEnum      ?)));
        }
    }
    
    [TestMethod]
    public void Test_Conversion_TextToShort_NullToNotNull_Exception()
    {
        //string? nullText = null;
        // TODO: No clear Exception message.
        //short? num = nullText.To<short>();
    }

    // ReSharper disable RedundantTypeArgumentsOfMethod

    [TestMethod]
    public void Test_Conversion_TextToIntegerTypes_DecimalZeroesAllowed()
    {
        AreEqual<sbyte   >(-1, "-1.0".To<sbyte  >());
        AreEqual<byte    >( 1,  "1.0".To<byte   >());
        AreEqual<short   >(-1, "-1.0".To<short  >());
        AreEqual<ushort  >( 1,  "1.0".To<ushort >());
        AreEqual<int     >(-1, "-1.0".To<int    >());
        AreEqual<uint    >( 1,  "1.0".To<uint   >());
        AreEqual<long    >(-1, "-1.0".To<long   >());
        AreEqual<ulong   >( 1,  "1.0".To<ulong  >());
        AreEqual<nint    >(-1, "-1.0".To<nint   >());
        AreEqual<nuint   >( 1,  "1.0".To<nuint  >());
        #if NET7_0_OR_GREATER
        AreEqual<Int128  >(-1, "-1.0".To<Int128 >());
        AreEqual<UInt128 >( 1,  "1.0".To<UInt128>());
        #endif
        AreEqual((TestEnum) 1, "1.0".To<TestEnum>());
    }

    // ReSharper restore RedundantTypeArgumentsOfMethod

    [TestMethod]
    public void Test_Conversion_TextToIntegerTypes_FractionsException()
    {
        Throws(() =>  "1.1" .To<sbyte  >());
        Throws(() =>  "2.2" .To<byte   >());
        Throws(() =>  "3.3" .To<short  >());
        Throws(() =>  "4.4" .To<ushort >());
        Throws(() =>  "5.5" .To<int    >());
        Throws(() =>  "6.6" .To<uint   >());
        Throws(() =>  "7.7" .To<long   >());
        Throws(() =>  "8.8" .To<ulong  >());
        Throws(() =>  "9.9" .To<nint   >());
        Throws(() => "10.10".To<nuint  >());
        #if NET7_0_OR_GREATER
        Throws(() => "11.11".To<Int128 >());
        Throws(() => "12.12".To<UInt128>());
        #endif
        Throws(() => "1.1".To<TestEnum>());
    }
            
    // ReSharper disable RedundantTypeArgumentsOfMethod

    [TestMethod]
    public void Test_Conversion_TextToSimpleType_WhiteSpaceTolerated() => WithEnUS(() =>
    {
        // Integer
        AreEqual<byte    >(   4, " 0 4\n"  .To<byte   >());
        AreEqual<byte?   >(   4, "   4\r"  .To<byte?  >());
        AreEqual<sbyte   >(  -8, " - 8\t"  .To<sbyte  >());
        AreEqual<sbyte?  >(  -8, " - 8\n"  .To<sbyte? >());
        AreEqual<short   >( -13, " - 13\r" .To<short  >());
        AreEqual<short?  >( -13, " - 13\t" .To<short? >());
        AreEqual<ushort  >(  23, " 0 23\n" .To<ushort >());
        AreEqual<ushort? >(  23, " 0 23\r" .To<ushort?>());
        AreEqual<int     >( -33, " - 33\t" .To<int    >());
        AreEqual<int?    >( -33, " - 33\n" .To<int?   >());
        AreEqual<uint    >(  43, " 0 43\r" .To<uint   >());
        AreEqual<uint?   >(  43, " 0 43\t" .To<uint?  >());
        AreEqual<long    >( -53, " - 53\n" .To<long   >());
        AreEqual<long?   >( -53, " - 53\r" .To<long?  >());
        AreEqual<ulong   >(  63, " 6 3\t"  .To<ulong  >());
        AreEqual<ulong?  >(  63, " 6 3\n"  .To<ulong? >());
        #if NET7_0_OR_GREATER
        AreEqual<Int128  >( -73, " - 7 3\r".To<Int128  >());
        AreEqual<Int128? >( -73, " - 7 3\t".To<Int128? >());
        AreEqual<UInt128 >(  83, " 8 3\n"  .To<UInt128 >());
        AreEqual<UInt128?>(  83, " 8 3\r"  .To<UInt128?>());
        #endif
        AreEqual<nint    >( -93, " - 9 3\t".To<nint    >());
        AreEqual<nint?   >( -93, " - 9 3\n".To<nint?   >());
        AreEqual<nuint   >( 103, " 1 03\r" .To<nuint   >());
        AreEqual<nuint?  >( 103, " 10 3\t" .To<nuint?  >());

        // Non-Integer
        #if NET6_0_OR_GREATER
        AreEqual((Half   )(-113.45),    " - 11 3 . 45 \n"   .To<Half    >());
        AreEqual((Half?  )(-113.45),    " - 1 13 . 45 \r"   .To<Half?   >());
        #endif
        AreEqual<float   >(-123.45e-3f, " -123 .4 5e -3 \t" .To<float   >());
        AreEqual<float?  >(-123.45e-3f, " - 123.45 e -3 \n" .To<float?  >());
        AreEqual<double  >(-133.45e-4,  " -133 . 45e-4 \r"  .To<double  >());
        AreEqual<double? >(-133.45e-4,  " -133.45 e -4 \t"  .To<double? >());
        AreEqual<decimal >(-143.56e-7m, " -143 . 56 e -7 \n".To<decimal >());
        AreEqual<decimal?>(-143.56e-7m, " - 143.56e-7 \r"   .To<decimal?>());

        // Date/Time
        AssertDateTime      (" 2026-12-26  19:16:45.6789012 \n".To<DateTime      >());
        AssertDateTimeOffset(" 2026-12-26  19:16:45.6789012 \n".To<DateTimeOffset>());
        AssertTimeSpan      (" 19: 16: 45 .678 901 2 \r"       .To<TimeSpan      >());
        #if NET6_0_OR_GREATER
        AssertDateOnly      (" 2026 - 12 - 26   \r"            .To<DateOnly      >());
        AssertTimeOnly      (" 19: 16: 45 .678 901 2 \r"       .To<TimeOnly      >());
        #endif

        // Other Types
        AreEqual(true,  " TRUE \t" .To<bool    >());
        AreEqual(false, " False \n".To<bool?   >());
        AreEqual(true,  "T R U E"  .To<bool    >());
        AreEqual(Enum1, " Enum1 \t".To<TestEnum>());
    });

    // ReSharper restore RedundantTypeArgumentsOfMethod

    // Helpers

    private void WithEnUS(Action action)
    {
        var org = GetCurrentCulture();
        try
        {
            SetCurrentCulture(_enUS);
            action();
        }
        finally
        {
            SetCurrentCulture(org);
        }
    }
}
