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
        #if !NET461 || NCRUNCH

        [TestMethod]
        public void Test_AppSettings()
        {
            int value = AppSettings<IMySettings>.Get(x => x.MySetting);
        }

        #else

        [TestMethod]
        public void AppSettingsTest_Excluded()
        {
            Assert.Inconclusive("Excluded. System.Configuration + net461 + VSTest = disaster.");
        }

        #endif
    }
}
