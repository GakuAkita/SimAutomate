using Microsoft.VisualStudio.TestTools.UnitTesting;
using SimAutomate.Localization;

namespace SimAutomate.Tests
{
    /// <summary>Runs once before all tests: fixes the language so messages do not depend on the machine.</summary>
    [TestClass]
    public class TestSetup
    {
        [AssemblyInitialize]
        public static void Init(TestContext context)
        {
            L.SetLanguage("en");
        }
    }
}
