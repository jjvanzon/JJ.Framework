namespace JJ.Framework.Testing.Core.Tests;

[TestClass]
public class AssertCore_Truth_Tests
{
    // True

    [TestMethod]
    public void Test_AssertCore_IsTrue()
    {
        IsTrue(true);
        IsTrue(true, "oops");

        Throws(() => IsTrue(false),         "IsTrue failed", "false");
        Throws(() => IsTrue(false, "oops"), "IsTrue failed", "false", "oops");
    }

    // False

    [TestMethod]
    public void Test_AssertCore_IsFalse()
    {
        IsFalse(false);
        IsFalse(false, "oops");

        Throws(() => IsFalse(true),         "IsFalse failed", "true");
        Throws(() => IsFalse(true, "oops"), "IsFalse failed", "true", "oops");
    }

    // Fail

    [TestMethod]
    public void Test_AssertCore_Fail()
    {
        Throws(() => Fail(      ), "failed");
        Throws(() => Fail("oops"), "failed", "oops");
    }

    // These test the smae, but they're already written: shame to throw away.

    [TestMethod]
    public void Test_AssertCore_IsTrue_Value_Succeeds() => IsTrue(true);
    
    [TestMethod]
    public void Test_AssertCore_IsTrue_Literal_Fails() 
        => Throws(() => IsTrue(false), "IsTrue failed.");
    
    [TestMethod]
    public void Test_AssertCore_IsFalse_Value_Succeeds() => IsFalse(false);
    
    [TestMethod]
    public void Test_AssertCore_IsFalse_Literal_Fails()
        => Throws(() => IsFalse(true), "IsFalse failed.");
    
    [TestMethod]
    public void Test_AssertCore_IsTrue_WithMessage_Succeeds() => IsTrue(true, "It went wrong.");
    
    [TestMethod]
    public void Test_AssertCore_IsTrue_WithMessage_Fails() 
        => Throws(() => IsTrue(false, "It went wrong."), "IsTrue failed.", "It went wrong.");
    
    [TestMethod]
    public void Test_AssertCore_IsFalse_WithMessage_Succeeds() => IsFalse(false, "It went wrong.");
    
    [TestMethod]
    public void Test_AssertCore_IsFalse_WithMessage_Fails() 
        => Throws(() => IsFalse(true, "It went wrong."), "IsFalse failed.", "It went wrong.");
}