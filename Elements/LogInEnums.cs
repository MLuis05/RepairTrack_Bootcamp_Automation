using aUI.Automation.Enums;

namespace repairtrack_2025_automation.Elements
{
    public class LogInEnums
    {
        public enum LogInElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//div[@class = 'login-page']//input[@id = '?']")] LogInInputDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//form[@class = 'login-form']//button[@class = 'login-btn ']")] LogInButton,
        }
    }
}
