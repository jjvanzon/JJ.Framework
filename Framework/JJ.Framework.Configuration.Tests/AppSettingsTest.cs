using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace JJ.Framework.Configuration.Legacy.Tests
{
    [TestClass]
    public class AppSettingsTest
    {
        #if NET461 && !NCRUNCH

        [TestMethod]
        public void HACK_AppSettingsTest_Net461_Excluded_FromVSTest()
        {
            Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster. (Will only read settings from testhost in program files.)");
        }

        #else

        [TestMethod]
        public void Test_AppSettings()
        {
            int value = AppSettings<IMySettings>.Get(x => x.MySetting);
        }

        #endif
    }
}
