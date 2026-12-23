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

    // From Text

    [TestMethod]
    public void Test_Converter_FromText()
    {
    }

    [TestMethod]
    public void Test_Converter_FromTextToNullable()
    {
    }

    [TestMethod]
    public void Test_Converter_TextToShort()
    {
        string text = "10";
        short num = text.To<short>();
        AreEqual(10, num);
    }

    [TestMethod]
    public void Test_Converter_TextToShort_Nullable()
    {
        string? text = "10";
        short? num = text.To<short>();
        short? expected = 10;
        AreEqual(expected, num);
    }

    [TestMethod]
    public void Test_Converter_TextToShort_Null()
    {
        string? nullText = null;
        // TODO: Cast from null reference type to null struct not working.
        //short? num = nullText.To<short>();
        //IsNull(num);
    }

    [TestMethod]
    public void Test_Converter_TextAsObjectToShort()
    {
        object textObject = "10";
        short num = textObject.To<short>();
        AreEqual(10, num);
    }

    [TestMethod]
    public void Test_Converter_TextToInt()
    {
    }


    // TODO: All simple types
    // TODO: Enums
    // TODO: Narrowing and widening conversions
    // TODO: FormatProvider
}
