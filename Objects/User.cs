using aUI.Automation.HelperObjects.Models;

namespace repairtrack_2025_automation.Objects
{
    public class User : IUser
    {
        public string Username {  get; set; }
        public string Password {  get; set; }
        public User()
        {
            Username = string.Empty;
            Password = string.Empty;
        }
    }
}
