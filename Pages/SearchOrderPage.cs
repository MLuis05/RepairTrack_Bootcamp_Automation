using aUI.Automation.BaseClasses;
using repairtrack_2025_automation.Setup;
using repairtrack_2025_automation.Objects;
using repairtrack_2025_automation.Data.Constants;
using static repairtrack_2025_automation.Elements.SearchOrderEnums;
using aUI.Automation.HelperObjects;
using aUI.Automation.Enums;
using QA_Bootcamp_2025.Data.Constants;

namespace repairtrack_2025_automation.Pages
{
    public class SearchOrderPage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition LogInButton;
        public SearchOrderPage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;

            LogInButton = new ElementDefinition(SearchOrderElements.LogInButton)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
        }

        public void ClickLogInButton()
        {
            App.AssertElementIsDisplayed(LogInButton, "Log In button is displayed.");
            ActionResult logInButtonResult = App.Executioner.Click(LogInButton);
            SolAssert.True(logInButtonResult.Success, "Log In button was clicked successfully.");
        }
        

    }
}
