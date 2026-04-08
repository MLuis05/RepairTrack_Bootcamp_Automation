using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.Executioners;
using aUI.Automation.HelperObjects;
using aUI.Automation.HelperObjects.Models;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Objects;
using repairtrack_2025_automation.Data.Constants;
using repairtrack_2025_automation.Elements;
using repairtrack_2025_automation.Objects;
using repairtrack_2025_automation.Setup;
using static repairtrack_2025_automation.Elements.RepairTrackHomeEnums;

namespace repairtrack_2025_automation.Pages
{
    public class RepairTrackHomePage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition SectionHeader { get; }
        private ElementDefinition GridContainer { get; }
        private ElementDefinition ContentModal { get; }

        public RepairTrackHomePage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            SectionHeader = new ElementDefinition(RepairTrackHomeElements.SectionHeader)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
            GridContainer = new ElementDefinition(RepairTrackHomeElements.GridContainer)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
            ContentModal = new ElementDefinition(RepairTrackHomeElements.ContentModal)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
        }

        public void RepairTrackHomePageIsDisplayed()
        {
            App.AssertElementIsDisplayed(GridContainer, "Grid Container is displayed");
            App.AssertElementIsDisplayed(SectionHeader, "Section Header is displayed");
        }

        public void ClickOnButton(string buttonToClick)
        {
            var buttonToClickbEd = EnumUtils.DynamicToElementDefinition(RepairTrackHomeElements.HomePageButtonDynamic, buttonToClick);
            buttonToClickbEd.Wait = WaitType.VISIBILITY;
            buttonToClickbEd.MaxWaitSeconds = Const.NormalTime;
            ActionResult buttonClickedResult = Executioner.Click(buttonToClickbEd);
            SolAssert.True(buttonClickedResult.Success, $"The button {buttonToClick} was clicked succesfully");
        }

        public void CreateNewRepairOrder(Vehicle vehicle)
        {
            App.AssertElementIsDisplayed(ContentModal, "The modal is displayed");
            FillVehicleDropdowns(vehicle);

        }

        public void FillVehicleDropdowns(Vehicle vehicle)
        {
            var dropdownValues = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>(CreateVehicleConstants.Year, vehicle.Year),
                new KeyValuePair<string, string>(CreateVehicleConstants.Brand, vehicle.Brand),
                new KeyValuePair<string, string>(CreateVehicleConstants.Model, vehicle.Model),
            };

            foreach (var dropdownValue in dropdownValues)
            {
                var dropdownEd =
                    EnumUtils.DynamicToElementDefinition(RepairTrackHomeElements.VehicleDropdownDynamic, dropdownValue.Key);
                dropdownEd.Wait = WaitType.CLICKABLE;
                dropdownEd.MaxWaitSeconds = Const.MediumTime;
                App.FillField(dropdownEd, dropdownValue.Value, isDropDown: true);
            }
        }
    }
}
