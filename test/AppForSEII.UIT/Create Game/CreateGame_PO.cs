using Microsoft.VisualStudio.TestPlatform.Utilities;

namespace AppForSEII.UIT.Shared
{
    public class CreateGame_PO : PageObject
    {
        private By menuCreateGame = By.Id("CreateGame");
        private By inputSport = By.Id("sport");
        private By gameName = By.Id("gameName");
        private By gamePlace = By.Id("gamePlace");
        private By startDate = By.Id("startDate");
        private By gameTime = By.Id("gameTime");
        private By gameDescription = By.Id("gameDescription");
        private By submitButton = By.Id("submitButton");
        private By validationErrors = By.Id("ValidationErrors");
        private By okDialog = By.Id("Button_DialogOK");
        private By creatorUserName = By.Id("creatorUserName");


        public CreateGame_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
            
        }

        public void GoToPageFromMenu()
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    WaitForBeingClickable(menuCreateGame);
                    _driver.FindElement(menuCreateGame).Click();
                    break;
                }
                catch (StaleElementReferenceException)
                {
                    System.Threading.Thread.Sleep(500);
                }
            }
            WaitForBeingVisible(inputSport);
            System.Threading.Thread.Sleep(1500);
        }

        public void fillInGameInfo(string name, string place, DateTime? date, string time, string description = "")
        {

            WaitForBeingVisible(gameName);
            System.Threading.Thread.Sleep(500);
            var inputGameNameFound = _driver.FindElement(gameName);
            inputGameNameFound.Clear();
            inputGameNameFound.SendKeys(name);

            WaitForBeingVisible(gamePlace);
            var inputGamePlaceFound = _driver.FindElement(gamePlace);
            inputGamePlaceFound.Clear();
            inputGamePlaceFound.SendKeys(place);

            if (date != null)
            {
                _driver.FindElement(startDate).SendKeys(date.Value.ToString("dd/MM/yyyy"));
            }
            
            if (time != null)
            {
                _driver.FindElement(gameTime).SendKeys(time.Replace(":", ""));   
            }

            if (description != "")
            {
                WaitForBeingVisible(gameDescription);
                var inputGameDescriptionFound = _driver.FindElement(gameDescription);
                inputGameDescriptionFound.Clear();
                inputGameDescriptionFound.SendKeys(description);
            }
        }

        public void fillInMessage(string team, string message)
        {
            var currentMessage = By.Id("Message_" + team.Replace(" ", ""));
            var inputCurrentMessageFound = _driver.FindElement(currentMessage);
            inputCurrentMessageFound.Clear();
            inputCurrentMessageFound.SendKeys(message);
        }

        public void submitGame()
        {
            // move focus out of the date/time inputs without clicking anything
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "if (document.activeElement) document.activeElement.blur();");
            System.Threading.Thread.Sleep(500);   // let validation messages and layout settle

            WaitForBeingClickable(submitButton);
            var button = _driver.FindElement(submitButton);   // find it after the layout settled

            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "arguments[0].scrollIntoView({block: 'center'});", button);
            System.Threading.Thread.Sleep(300);

            try
            {
                button.Click();
            }
            catch (ElementClickInterceptedException)
            {
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", _driver.FindElement(submitButton));
            }
        }

        public string GetValidationErrors()
        {
            WaitForBeingVisible(validationErrors);
            return _driver.FindElement(validationErrors).Text;
        }

        public bool IsDialogShown()
        {
            System.Threading.Thread.Sleep(500);
            return _driver.FindElements(okDialog).Count > 0;
        }

        public void fillInCreator(string userName)
        {
            WaitForBeingVisible(creatorUserName);
            var c = _driver.FindElement(creatorUserName);
            c.Clear();
            c.SendKeys(userName);
        }

        
    }

    
}