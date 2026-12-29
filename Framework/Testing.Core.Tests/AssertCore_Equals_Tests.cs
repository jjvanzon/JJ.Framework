// ReSharper disable UnusedAutoPropertyAccessor.Local

namespace JJ.Framework.Testing.Core.Tests;

[TestClass]
public class AssertCore_Equals_Tests
{
    private static readonly CultureInfo _expectedCulture = GetCultureInfo("de-DE");
    private static readonly CultureInfo _sameCulture     = _expectedCulture;
    private static readonly CultureInfo _actualCulture   = GetCultureInfo("nl-NL");
    private static readonly object      _expectedObject  = _expectedCulture;
    private static readonly object      _sameObject      = _sameCulture;
    private static readonly object      _actualObject    = _actualCulture;
    private const  string               _expectedText     = "a";
    private const  string               _sameText         = _expectedText;
    private const  string               _actualText       = "b";

    // AreEqual

    [TestMethod]
    public void Test_AssertCore_AreEqual_AsObject()
    {
        AreEqual(_expectedObject, _sameObject);
        AreEqual(_expectedObject, _sameObject, "oops");

        Throws(() => AreEqual(_expectedObject, _actualObject),         "AreEqual failed", "Tested", "ActualObject");
        Throws(() => AreEqual(_expectedObject, _actualObject, "oops"), "AreEqual failed", "Tested", "ActualObject", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_AreEqual_ReferenceType()
    {
        AreEqual(_expectedCulture, _sameCulture);
        AreEqual(_expectedCulture, _sameCulture, "oops");

        Throws(() => AreEqual(_expectedCulture, _actualCulture),         "AreEqual failed", "Tested", "ActualCulture");
        Throws(() => AreEqual(_expectedCulture, _actualCulture, "oops"), "AreEqual failed", "Tested", "ActualCulture", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_AreEqual_ValueType()
    {
        AreEqual(1, 1);
        AreEqual(1, 1, "oops");

        Throws(() => AreEqual(1, 2),         "AreEqual failed", "Tested", "2");
        Throws(() => AreEqual(1, 2, "oops"), "AreEqual failed", "Tested", "2", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_AreEqual_String()
    {
        AreEqual("a", "a");
        AreEqual("a", "a", "oops");

        Throws(() => AreEqual("a", "b"),         "AreEqual failed", "Tested", "b");
        Throws(() => AreEqual("a", "b", "oops"), "AreEqual failed", "Tested", "b", "oops");
    }

    // NotEqual

    [TestMethod]
    public void Test_AssertCore_NotEqual_AsObject()
    {
        NotEqual   (_expectedObject, _actualObject);
        AreNotEqual(_expectedObject, _actualObject);
        NotEqual   (_expectedObject, _actualObject, "oops");
        AreNotEqual(_expectedObject, _actualObject, "oops");

        Throws(() => NotEqual   (_expectedObject, _sameObject),         "NotEqual failed", "SameObject");
        Throws(() => AreNotEqual(_expectedObject, _sameObject),         "NotEqual failed", "SameObject");
        Throws(() => NotEqual   (_expectedObject, _sameObject, "oops"), "NotEqual failed", "SameObject", "oops");
        Throws(() => AreNotEqual(_expectedObject, _sameObject, "oops"), "NotEqual failed", "SameObject", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_NotEqual_ReferenceType()
    {
        NotEqual   (_expectedCulture, _actualCulture);
        AreNotEqual(_expectedCulture, _actualCulture);
        NotEqual   (_expectedCulture, _actualCulture, "oops");
        AreNotEqual(_expectedCulture, _actualCulture, "oops");

        Throws(() => NotEqual   (_expectedCulture, _sameCulture),         "NotEqual failed", "SameCulture");
        Throws(() => AreNotEqual(_expectedCulture, _sameCulture),         "NotEqual failed", "SameCulture");
        Throws(() => NotEqual   (_expectedCulture, _sameCulture, "oops"), "NotEqual failed", "SameCulture", "oops");
        Throws(() => AreNotEqual(_expectedCulture, _sameCulture, "oops"), "NotEqual failed", "SameCulture", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_NotEqual_ValueType()
    {
        const int same = 1;

        NotEqual   (1, 2);
        AreNotEqual(1, 2);
        NotEqual   (1, 2, "oops");
        AreNotEqual(1, 2, "oops");

        Throws(() => NotEqual   (1, same),         "NotEqual failed", "same");
        Throws(() => AreNotEqual(1, same),         "NotEqual failed", "same");
        Throws(() => NotEqual   (1, same, "oops"), "NotEqual failed", "same", "oops");
        Throws(() => AreNotEqual(1, same, "oops"), "NotEqual failed", "same", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_NotEqual_String()
    {
        NotEqual   ("a", "b");
        AreNotEqual("a", "b");
        NotEqual   ("a", "b", "oops");
        AreNotEqual("a", "b", "oops");

        Throws(() => NotEqual   ("a", _sameText),         "NotEqual failed", "SameText");
        Throws(() => AreNotEqual("a", _sameText),         "NotEqual failed", "SameText");
        Throws(() => NotEqual   ("a", _sameText, "oops"), "NotEqual failed", "SameText", "oops");
        Throws(() => AreNotEqual("a", _sameText, "oops"), "NotEqual failed", "SameText", "oops");
    }

    // Same

    [TestMethod]
    public void Test_AssertCore_AreSame_AsObject()
    {
        AreSame(_expectedObject, _sameObject);
        AreSame(_expectedObject, _sameObject, "oops");

        Throws(() => AreSame(_expectedObject, _actualObject),         "AreSame failed", "ActualObject");
        Throws(() => AreSame(_expectedObject, _actualObject, "oops"), "AreSame failed", "ActualObject", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_AreSame_ReferenceType()
    {
        AreSame(_expectedCulture, _sameCulture);
        AreSame(_expectedCulture, _sameCulture, "oops");

        Throws(() => AreSame(_expectedCulture, _actualCulture),         "AreSame failed", "ActualCulture");
        Throws(() => AreSame(_expectedCulture, _actualCulture, "oops"), "AreSame failed", "ActualCulture", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_AreSame_String()
    {
        AreSame(_expectedText, _sameText);
        AreSame(_expectedText, _sameText, "oops");

        Throws(() => AreSame(_expectedText, _actualText),         "AreSame failed", "actualText");
        Throws(() => AreSame(_expectedText, _actualText, "oops"), "AreSame failed", "actualText", "oops");
    }

    // NotSame

    [TestMethod]
    public void Test_AssertCore_NotSame_AsObject()
    {
           NotSame(_expectedObject, _actualObject);
        AreNotSame(_expectedObject, _actualObject);
           NotSame(_expectedObject, _actualObject, "oops");
        AreNotSame(_expectedObject, _actualObject, "oops");

        Throws(() =>    NotSame(_expectedObject, _sameObject),         "NotSame failed", "SameObject");
        Throws(() => AreNotSame(_expectedObject, _sameObject),         "NotSame failed", "SameObject");
        Throws(() =>    NotSame(_expectedObject, _sameObject, "oops"), "NotSame failed", "SameObject", "oops");
        Throws(() => AreNotSame(_expectedObject, _sameObject, "oops"), "NotSame failed", "SameObject", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_NotSame_ReferenceType()
    {
           NotSame(_expectedCulture, _actualCulture);
        AreNotSame(_expectedCulture, _actualCulture);
           NotSame(_expectedCulture, _actualCulture, "oops");
        AreNotSame(_expectedCulture, _actualCulture, "oops");

        Throws(() =>    NotSame(_expectedCulture, _sameCulture),         "NotSame failed", "SameCulture");
        Throws(() => AreNotSame(_expectedCulture, _sameCulture),         "NotSame failed", "SameCulture");
        Throws(() =>    NotSame(_expectedCulture, _sameCulture, "oops"), "NotSame failed", "SameCulture", "oops");
        Throws(() => AreNotSame(_expectedCulture, _sameCulture, "oops"), "NotSame failed", "SameCulture", "oops");
    }

    [TestMethod]
    public void Test_AssertCore_NotSame_String()
    {
           NotSame(_expectedText, _actualText);
        AreNotSame(_expectedText, _actualText);
           NotSame(_expectedText, _actualText, "oops");
        AreNotSame(_expectedText, _actualText, "oops");

        Throws(() =>    NotSame(_expectedText, _sameText),         "NotSame failed", "SameText");
        Throws(() => AreNotSame(_expectedText, _sameText),         "NotSame failed", "SameText");
        Throws(() =>    NotSame(_expectedText, _sameText, "oops"), "NotSame failed", "SameText", "oops");
        Throws(() => AreNotSame(_expectedText, _sameText, "oops"), "NotSame failed", "SameText", "oops");
    }

    // Expected/Actual Messages

    private class WithDefaultToString
    {
        public string MyProp { get; set; } = "";
    }

    private class WithCustomToString
    {
        public override string ToString() => MyProp;
        public string MyProp { get; set; } = "";
    }

    private class WithSameToString
    {
        public override string ToString() => MyProp;
        public string MyProp { get; set; } = "";
    }

    [TestMethod]
    public void Test_AssertCore_ExpectedActualMessages_DiffValSameType_ShowsValsNotTypes()
    {
        const int expected = 10;
        const int actual   = 20;
        
        Exception ex = Throws(() => AreEqual(expected, actual));

        IsTrue(ex.Message.Contains("AreEqual failed"));
        IsTrue(ex.Message.Contains("10"));
        IsTrue(ex.Message.Contains("20"));

        IsFalse(ex.Message.Contains("Int", caseMatters: false));
    }

    [TestMethod]
    public void Test_AssertCore_ExpectedActualMessages_DiffValDiffType_ShowsValsNotTypes()
    {
        const int    expected =  30;
        const string actual   = "40";
        
        Exception ex = Throws(() => AreEqual(expected, actual));

        IsTrue(ex.Message.Contains("AreEqual failed"));
        IsTrue(ex.Message.Contains("30"));
        IsTrue(ex.Message.Contains("40"));

        IsFalse(ex.Message.Contains("Int",    caseMatters: false));
        IsFalse(ex.Message.Contains("String", caseMatters: false));
    }

    [TestMethod]
    public void Test_AssertCore_ExpectedActualMessages_SameValDiffType_ShowsValsAndTypes()
    {
        const int    expected =  50;
        const string actual   = "50";
        
        Throws(() => AreEqual(expected, actual), "AreEqual failed", "50", "Int", "String");
    }

    [TestMethod]
    public void Test_AssertCore_ExpectedActualMessages_DiffToStringSameType_ShowsToStringsOnly()
    {
        var expected = new WithCustomToString { MyProp = "Obj1" };
        var actual   = new WithCustomToString { MyProp = "Obj2" };

        Exception ex = Throws(() => AreEqual(expected, actual));
        
        IsTrue(ex.Message.Contains("AreEqual failed"));
        IsTrue(ex.Message.Contains("Obj1"));
        IsTrue(ex.Message.Contains("Obj2"));

        IsFalse(ex.Message.Contains("WithCustomToString", caseMatters: false));
    }

    [TestMethod]
    public void Test_AssertCore_ExpectedActualMessages_SameToStringDiffType_ShowsStringsAndTypes()
    {
        var expected = new WithCustomToString { MyProp = "Obj3" };
        var actual   = new WithSameToString   { MyProp = "Obj3" };
        
        Throws(() => AreEqual(expected, actual), "AreEqual failed", "Obj3", "WithCustomToString", "WithSameToString");
    }

    [TestMethod]
    public void Test_AssertCore_ExpectedActualMessages_SameToStringSameType_ShowsSameStringAnyway()
    {
        var expected = new WithDefaultToString { MyProp = "Obj1" };
        var actual   = new WithDefaultToString { MyProp = "Obj2" };
        
        Exception ex = Throws(() => AreEqual(expected, actual));

        IsTrue(ex.Message.Contains("AreEqual failed"));
        IsTrue(ex.Message.Contains("WithDefaultToString"));

        IsFalse(ex.Message.Contains("Obj1", caseMatters: false));
        IsFalse(ex.Message.Contains("Obj2", caseMatters: false));
    }
}