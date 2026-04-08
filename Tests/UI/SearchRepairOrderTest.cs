using Google.Protobuf.WellKnownTypes;
using NUnit.Framework;
using repairtrack_2025_automation.Data;
using repairtrack_2025_automation.Data.Constants;
using repairtrack_2025_automation.Elements;
using repairtrack_2025_automation.Objects;
using repairtrack_2025_automation.Setup;

namespace repairtrack_2025_automation.Tests.UI
{
    [TestFixture]
    class SearchRepairOrderTests : TestBaseUI
    {
        [Test, Author("Luis Enrique Mendez Gonzalez")]
        [TestCaseSource(typeof(SearchRepairOrderData), nameof(SearchRepairOrderData.SearchRepairOrder))]
        [Category("Smoke")]
        [Property("TestCaseId", "C34241821")]
        public void Succesful__Search_Repair_Order(User user)
        {
            App.SearchOrderPage.ClickLogInButton();
            App.LoginPage.Login(user);
            App.RepairTrackHomePage.RepairTrackHomePageIsDisplayed();
            App.RepairTrackHomePage.ClickOnButton(RepairTrackHomeConstants.CreateOrderButton);
        }
    }
}
