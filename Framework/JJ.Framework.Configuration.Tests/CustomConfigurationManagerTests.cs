// ReSharper disable ConvertToConstant.Local
// ReSharper disable UnusedVariable

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Reflection;

namespace JJ.Framework.Configuration.Legacy.Tests
{
    [TestClass]
    public class CustomConfigurationManagerTests
    {
        #if NET461 && !NCRUNCH

        //public CustomConfigurationManagerTests()
        //{
        //    CurrentDirectory = GetDirectoryName(GetExecutingAssembly().Location)!;
        //}

        //[TestMethod]
        //public void CustomConfigurationManagerTests_Net461_Excluded_FromVSTest()
        //{
        //    Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster. (Will only read settings from testhost in program files.)");
        //}

        #endif

        [TestMethod]
        public void Test_Configuration_Example()
        {
            MySettings mySettings = CustomConfigurationManager.GetSection<MySettings>("my.assembly.name");
            int mySetting = mySettings.MySetting;
        }

        [TestMethod]
        public void Test_Configuration_IntAttribute()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            int intAttribute_Value = configuration.IntAttribute;
            Assert.AreEqual(100, intAttribute_Value);
        }

        [TestMethod]
        public void Test_Configuration_StringAttribute()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            string stringAttribute_Value = configuration.StringAttribute;
            Assert.AreEqual("stringAttribute_Value", stringAttribute_Value);
        }

        [TestMethod]
        public void Test_Configuration_Attribute_WithAlternativeName()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            string stringAttribute2_Value = configuration.StringAttribute2;
            Assert.AreEqual("stringAttribute2_Value", stringAttribute2_Value);
        }

        [TestMethod]
        public void Test_Configuration_Element()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            string element_Value = configuration.Element;
            Assert.AreEqual("element_Value", element_Value);
        }

        [TestMethod]
        public void Test_Configuration_Element_WithAlternativeName()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            string element2_Value = configuration.Element2;
            Assert.AreEqual("element2_Value", element2_Value);
        }

        [TestMethod]
        public void Test_Configuration_ChildElement()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            string childElement_Value = configuration.SubConfiguration.ChildElement;
            Assert.AreEqual("childElement_Value", childElement_Value);
        }

        [TestMethod]
        public void Test_Configuration_Array()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            string arrayItem_0_Value = configuration.Array[0];
            Assert.AreEqual("arrayItem_0_Value", arrayItem_0_Value);

            string arrayItem_1_Value = configuration.Array[1];
            Assert.AreEqual("arrayItem_1_Value", arrayItem_1_Value);
        }

        [TestMethod]
        public void Test_Configuration_ArrayLength()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            int arrayLength = configuration.Array.Length;
            Assert.AreEqual(2, arrayLength);
        }

        [TestMethod]
        public void Test_Configuration_ArrayIndex_WithVariable()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();

            int i = 0;
            string arrayItem_0_Value = configuration.Array[i];
            Assert.AreEqual("arrayItem_0_Value", arrayItem_0_Value);
        }

        [TestMethod]
        public void Test_Configuration_TrySomething_WithConcreteTypes()
        {
            TestConfiguration configuration = CustomConfigurationManager.GetSection<TestConfiguration>();
            int intAttribute_Value = configuration.IntAttribute;
            Assert.AreEqual(100, intAttribute_Value);
        }

        [TestMethod]
        public void Test_ConfigurationSection_Constructors()
        {
            TestConfiguration configuration;

            //#if NET5_0_OR_GREATER

            // Method 1: section name based on configuration interface's assembly.
            configuration = CustomConfigurationManager.GetSection<TestConfiguration>();
            Assert.IsNotNull(configuration);

            // Method 2: section name based on assembly.
            configuration = CustomConfigurationManager.GetSection<TestConfiguration>(typeof(TestConfiguration).Assembly);
            Assert.IsNotNull(configuration);

            //#endif

            // Method 3: custom section name.
            configuration = CustomConfigurationManager.TryGetSection<TestConfiguration>("jj.framework.configuration.legacy.tests") ??
                            CustomConfigurationManager.TryGetSection<TestConfiguration>("jj.framework.configuration.legacy.package.tests") ??
                            CustomConfigurationManager.TryGetSection<TestConfiguration>("jj.framework.configuration.nonsdk.tests");
            Assert.IsNotNull(configuration);
            
            int intAttribute_Value = configuration.IntAttribute;
        }

        //#endif
    }
}
