using aUI.Automation.BaseClasses;
using aUI.Automation.Executioners;
using aUI.Automation.HelperObjects;
using aUI.Automation.Model;
using NUnit.Framework;

namespace repairtrack_2025_automation.Setup
{
    [SetUpFixture]
    public class TestBaseUI : TestBase<WebExecutioner>
    {
        [ThreadStatic]
        protected static WebApp App;
        public override WebAppBase AppInstance() => new WebApp(Executioner);

        public override void Setup()
        {
            TestCaseHeaderData.RunName = $"[{TestContextUtils.Environment}] {TestContextUtils.TestRunName}";
            App = AppImplementation as WebApp;
            App.GoToHome();
        }

        public override void Cleanup() { }

        public override void AllFinished() { }
    }
}
