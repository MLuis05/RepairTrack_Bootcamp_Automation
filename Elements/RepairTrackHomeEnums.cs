using aUI.Automation.Enums;

namespace repairtrack_2025_automation.Elements
{
    public class RepairTrackHomeEnums
    {
        public enum RepairTrackHomeElements {
            [EleType(AttributeType.XPATH)][EleValue("//button[@class = '?']")] HomePageButtonDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//select[@id ='?']")] VehicleDropdownDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class ='section-header']")] SectionHeader,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class ='grid-container']")] GridContainer,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class ='modal-content']")] ContentModal,
        }
    }
}
