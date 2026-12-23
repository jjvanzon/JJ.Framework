// ReSharper disable VariableCanBeNotNullable
// ReSharper disable ConvertToConstant.Local

namespace JJ.Framework.Conversion.Core.Tests;

[TestClass]
public class ConverterTests
{
    private static readonly CultureInfo _cultureInfo = CultureInfo.GetCultureInfo("nl-NL");

    // Object

    [TestMethod]
    public void Test_Converter_ReferenceTypeToObject()
    {
        CultureInfo cultureInfo = _cultureInfo;
        object obj = cultureInfo.Convert<object>();
        IsNotNull(obj);
        AreEqual(cultureInfo, obj);
    }

    [TestMethod]
    public void Test_Converter_ReferenceTypeToObject_Nullable()
    {
        CultureInfo? cultureInfo = _cultureInfo;
        object? obj = cultureInfo.Convert<object>();
        IsNotNull(obj);
        AreEqual(cultureInfo, obj);
    }

    [TestMethod]
    public void Test_Converter_ReferenceTypeToObject_Null()
    {
        CultureInfo? cultureInfo = null;
        object? obj = Convert<object>(cultureInfo);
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
        object obj = "hi".Convert<object>();
        AreEqual("hi", obj);
    }

    [TestMethod]
    public void Test_Converter_TextToObject_Nullable()
    {
        string? text = "hi";
        object? obj = text.Convert<object>();
        AreEqual("hi", obj);
    }

    [TestMethod]
    public void Test_Converter_TextToObject_Null()
    {
        string? text = null;
        object? obj = text.Convert<object>();
        IsNull(obj);
    }

    [TestMethod]
    public void Test_Converter_ToBaseClass()
    {
    }

    [TestMethod]
    public void Test_Converter_ToInterface()
    {
    }

    // Null
    
    [TestMethod]
    public void Test_Converter_FromNullToNull()
    {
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
    public void Test_Converter_TextToInt16()
    {
    }

    [TestMethod]
    public void Test_Converter_TextToInt32()
    {
    }


    // TODO: All simple types
    // TODO: Enums

    // TODO: Narrowing and widening conversions
}
