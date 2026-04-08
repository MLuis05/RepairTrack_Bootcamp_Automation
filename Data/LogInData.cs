using NUnit.Framework;
using repairtrack_2025_automation.Instances;

namespace repairtrack_2025_automation.Data
{
    public class LogInData
    {
        public static IEnumerable<TestCaseData> LogIn()
        {
            yield return new TestCaseData(UserInstances.AdminUser)
                    .SetName("Succesful__Log_In")
                    .SetDescription("This test case covers the correct functionality of Log In.")
                    .SetProperty("TestCaseId", "C34241819");
        }
    }
}
