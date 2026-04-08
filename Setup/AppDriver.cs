using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.Executioners;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using repairtrack_2025_automation.Pages;
namespace repairtrack_2025_automation.Setup
{
    public class WebApp : WebAppBase
    {
        public readonly LoginPage LoginPage;
        public readonly SearchOrderPage SearchOrderPage;
        public readonly RepairTrackHomePage RepairTrackHomePage;
        public override AuthenticableComponent<WebExecutioner> AuthComponent => LoginPage;

        public WebApp(WebExecutioner executioner) : base(executioner)
        {
            LoginPage = new LoginPage(this);
            SearchOrderPage = new SearchOrderPage(this);
            RepairTrackHomePage = new RepairTrackHomePage(this);
        }
        public void GoToHome()
        {
            Executioner.NavigateTo(AutomationConfiguration.GetConfigSettingString("TestServer"));
        }
        /// <summary>
        /// Global Method for verifying if an element is visible.
        /// </summary>
        /// <param name="elementDefinition">Define the element to assert to be visible</param>
        /// <param name="message">Display the message to be returned when element is visible</param>
        public ActionResult AssertElementIsDisplayed(ElementDefinition elementDefinitionEd, string message, bool scrollToElement = false)
        {
            ActionResult elementDefinitionResult = Executioner.WaitForElement(elementDefinitionEd);
            if (scrollToElement)
            {
                Executioner.ScrollElementIntoViewJS(elementDefinitionResult.JSWebElement);
            }
            SolAssert.True(elementDefinitionResult.Success, message);
            return elementDefinitionResult;
        }
        public void AssertElementDefinitionTextIsDesiredText(string expectedString, ElementDefinition elementToCompare)
        {
            string secondString = Executioner.GetText(elementToCompare).Text;
            SolAssert.AreEqual(expectedString, secondString, $"String {expectedString} is equal to {secondString} ");
        }
        /// <summary>
        /// Global Method i.e. Help to fill all the fields
        /// </summary>
        /// <param name="field">Field that you want to put a value</param>
        /// <param name="desiredValue">Value for the field</param>
        /// <param name="isDropDown">Choose if is a drop down list </param>
        public void FillField(ElementDefinition field, string desiredValue, bool isDropDown = false,
            bool isTextArea = false, bool isPhoneNumber = false)
        {
            AssertElementIsDisplayed(field, $"{field.ElementName} is displayed.");
            var initialVerifyChangeState = field.VerifyChange;
            field.VerifyChange = true;
            field.DesiredValue = desiredValue;
            var fieldFilledResult = isDropDown ? Executioner.SelectDropdown(field) : Executioner.EnterText(field);
            if (!isDropDown)
            {
                var currentText = fieldFilledResult.PlaceAction(ElementAction.GET_TEXT).Text;
                bool textIsEqual = (isPhoneNumber) ? TextContainsPhoneNumber(desiredValue, currentText) :
                    desiredValue.Contains(currentText) || currentText.Contains(desiredValue);
                if (!isTextArea)
                {
                    SolAssert.True(textIsEqual, $"The text {desiredValue} was placed corretly in {field.ElementName}");
                }
            }
            else
            {
                SolAssert.True(fieldFilledResult.Success, $"{desiredValue} placed in {field.ElementName}.");
            }
            field.VerifyChange = initialVerifyChangeState;
        }
        public bool TextContainsPhoneNumber(string expectedPhoneNumber, string currentPhoneNumber)
        {
            return expectedPhoneNumber.Contains(currentPhoneNumber.Replace("(", "").Replace(")", "").Replace(" ", "")
                .Replace("-", "").Replace("_", ""));
        }
        public List<ActionResult> GetListValues(ElementDefinition valueEd)
        {
            var valuesResult = Executioner.MultiActionControl(ElementAction.WAIT_FOR_ELEMENT, valueEd);
            if (valuesResult == null)
            {
                SolAssert.Fail($"Values not found in list '{valueEd}'");
            }
            foreach (var valueResult in valuesResult)
            {
                valueResult.Text = valueResult.PlaceAction(ElementAction.GET_TEXT).Text.Replace("\r\n", "");
            }
            return valuesResult;
        }
        public ActionResult GetRandomItemFromList(ElementDefinition listValueEd)
        {
            var listResult = GetListValues(listValueEd);
            int lengthList = listResult.Count;
            int randomIndex = new Random().Next(0, lengthList);
            var itemSelectedResult = listResult[randomIndex];
            return itemSelectedResult;
        }
        public void WaitForLoadingElement(ElementDefinition loadingEd)
        {
            loadingEd.Wait = WaitType.INVISIBILITY;
            AssertElementIsDisplayed(loadingEd, "The progress spinner disappeared.");
            loadingEd.Wait = WaitType.VISIBILITY;
        }
        public ActionResult ClicOnRandomElementInList(List<ActionResult> elementsList, string assertMessage = "")
        {
            int randomNumber = new Random().Next(0, elementsList.Count);
            var elementToClickResult = elementsList[randomNumber];
            Executioner.ScrollElementIntoViewJS(elementToClickResult.JSWebElement);
            elementToClickResult.JSWebElement.ElementDefinition.MaxWaitSeconds = Const.MediumTime;
            elementToClickResult.JSWebElement.ElementDefinition.Wait = WaitType.CLICKABLE;
            elementToClickResult.PlaceAction(ElementAction.WAIT_FOR_ELEMENT);
            ActionResult elementClickResult = elementToClickResult.PlaceAction(ElementAction.CLICK);
            SolAssert.True(elementClickResult.Success,
                $"Verify {assertMessage} position {randomNumber}: {elementsList[randomNumber].Text} in list was clicked");
            return elementToClickResult;
        }
        public void CloseNewTabsAndSwitchToMainTab()
        {
            var driver = Executioner.BrowserDriver.RawWebDriver;
            var allWindows = driver.WindowHandles;
            if (allWindows.Count > 1)
            {
                for (int i = allWindows.Count - 1; i > 0; i--)
                {
                    driver.SwitchTo().Window(allWindows[i]);
                    driver.Close();
                }
            }
            driver.SwitchTo().Window(allWindows[0]);
        }
        public void ChangeToiFrameWindow(ElementDefinition iFrameWindowEd)
        {
            var enumActionResult = Executioner.ActionControl(ElementAction.WAIT_FOR_ELEMENT, iFrameWindowEd);
            var changeWindow = Executioner.SwitchTo(enumActionResult.JSWebElement);
            SolAssert.True(changeWindow, "The window is now on the iFrame");
        }
    }
}