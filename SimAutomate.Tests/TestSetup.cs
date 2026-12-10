using Microsoft.VisualStudio.TestTools.UnitTesting;
using SimAutomate.Localization;

namespace SimAutomate.Tests
{
    /// <summary>
    /// Runs once before all tests: fixes the language so messages do not depend on the machine.
    /// <para>全テストの前に一度だけ実行する。メッセージが PC の設定に左右されないよう言語を固定する。</para>
    /// </summary>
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
