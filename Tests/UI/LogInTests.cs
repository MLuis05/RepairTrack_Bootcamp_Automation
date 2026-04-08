using Google.Protobuf.WellKnownTypes;
using NUnit.Framework;
using repairtrack_2025_automation.Data;
using repairtrack_2025_automation.Objects;
using repairtrack_2025_automation.Setup;

namespace repairtrack_2025_automation.Tests.UI
{
    [TestFixture]
    class LogInTests : TestBaseUI
    {
        [Test, Author("Luis Enrique Mendez Gonzalez")]
        [TestCaseSource(typeof(LogInData), nameof(LogInData.LogIn))]
        [Category("Smoke")]
        [Property("TestCaseId", "C16456599")]
        public void Succesful__Log_In(User user)
        {
            App.SearchOrderPage.ClickLogInButton();
            App.LoginPage.Login(user);
        }
    }
}