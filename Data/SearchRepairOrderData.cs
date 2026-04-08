using NUnit.Framework;
using repairtrack_2025_automation.Instances;

namespace repairtrack_2025_automation.Data
{
    public class SearchRepairOrderData
    {
        public static IEnumerable<TestCaseData> SearchRepairOrder()
        {
            yield return new TestCaseData(UserInstances.LuisMendez)
                    .SetName("Succesful__Search_Repair_Order")
                    .SetDescription("This test case covers the correct functionality of create and search as customer a repair order.")
                    .SetProperty("TestCaseId", "C34241821");
        }
    }
}