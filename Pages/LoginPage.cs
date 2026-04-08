using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.Executioners;
using aUI.Automation.HelperObjects;
using aUI.Automation.HelperObjects.Models;
using QA_Bootcamp_2025.Data.Constants;
using repairtrack_2025_automation.Data.Constants;
using repairtrack_2025_automation.Elements;
using repairtrack_2025_automation.Objects;
using repairtrack_2025_automation.Setup;
using static repairtrack_2025_automation.Elements.LogInEnums;

namespace repairtrack_2025_automation.Pages
{
    public class LoginPage : AuthenticableComponent<WebExecutioner>

    {
        private WebApp App { get; }
        private ElementDefinition LogInButton;

        public LoginPage(WebApp appBase) : base(appBase)
        {
            App = appBase as WebApp;
            LogInButton = new ElementDefinition(LogInElements.LogInButton)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
        }

        public override void Authenticate(IUser user)
        {
            Login(user as User);
        }
        public void Login(User user)
        {
            var usernameField =
                    EnumUtils.DynamicToElementDefinition(LogInElements.LogInInputDynamic, LogInPageConstants.TextFieldUsername);
            usernameField.Wait = WaitType.CLICKABLE;
            usernameField.MaxWaitSeconds = Const.MediumTime;
            App.FillField(usernameField, user.Username);
            var passwordField =
                    EnumUtils.DynamicToElementDefinition(LogInElements.LogInInputDynamic, LogInPageConstants.TextFieldPassword);
            passwordField.Wait = WaitType.CLICKABLE;
            passwordField.MaxWaitSeconds = Const.MediumTime;
            App.FillField(passwordField, user.Password);
            ActionResult logInButtonResult = App.Executioner.Click(LogInButton);
            SolAssert.True(logInButtonResult.Success, "Log In button was clicked successfully.");
        }
    }
}
