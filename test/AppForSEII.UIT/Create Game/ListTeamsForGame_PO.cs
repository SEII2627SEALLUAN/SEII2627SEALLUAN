using Microsoft.VisualStudio.TestPlatform.Utilities;

namespace AppForSEII.UIT.Shared 
{
    public class ListTeamsForGame_PO:PageObject
    {
        private By inputSport = By.Id("sport");
        private By inputCaptainName = By.Id("captainName");
        private By inputSearchTeams = By.Id("SearchTeams");
        private By confirmTeams = By.Id("confirmTeams");
        private By selectTable = By.Id("selectTable");
        private By availableTable = By.Id("availableTable");
        private By menuCreateGame = By.Id("CreateGame");
        private By noTeamsAlert = By.Id("noTeamsAlert");
        private By alertSelectionError = By.Id("alertSelectionError");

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
        public ListTeamsForGame_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
            
        }

        public void SearchTeams(string sport, string captain)
        {
            WaitForBeingVisible(inputSport);
            // if (sport == "") sport="Soccer";
            // Add click in the button search
            _driver.FindElement(inputSport).SendKeys(sport);
            _driver.FindElement(inputCaptainName).SendKeys(captain);
            WaitForBeingClickable(inputSearchTeams);
            _driver.FindElement(inputSearchTeams).Click();
            System.Threading.Thread.Sleep(2000);

        }

        // Clicking in the button confirm to go to the create game page
        public void navigateToCreate()
        {
            WaitForBeingClickable(confirmTeams);
            var confirm = _driver.FindElement(confirmTeams);

            
            ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", confirm);
            System.Threading.Thread.Sleep(500);

            _driver.FindElement(confirmTeams).Click();
        }

        public void selectingTeamsButton(List<String> teamsNames)
        {
            // Add foreach every movie
            foreach(string team in teamsNames)
            {
                var teamButton = By.Id("SelectTeam_" + team.Replace(" ", ""));
                WaitForBeingClickable(teamButton);
                _driver.FindElement(teamButton).Click();
                WaitForBeingVisible(By.Id("confirmTeams"));
            }
        }

        public void removeTeam(string team)
        {
            var removeButton = By.Id("RemoveTeam_" + team.Replace(" ", ""));
            WaitForBeingClickable(removeButton);
            _driver.FindElement(removeButton).Click();
            System.Threading.Thread.Sleep(500);
        }
        

        // Check the results 
        public bool CheckResultTable(List<string[]> expectedTeams)
        {
            // Use CheckBodyTable
            // var tableTitle = By.Id("Table_" + teamName.Replace(" ", ""));
            // OpenTeam(teamName);
            return CheckBodyTable(expectedTeams, availableTable);
        }

        public bool CheckResultTableSelected(List<string[]> expectedTeams)
        {
            return CheckBodyTable(expectedTeams, selectTable);
        }

        public bool IsAlertNoTeamsShown()
        {
            return _driver.FindElements(noTeamsAlert).Count > 0;
        }

        public void clearSportInput()
        {
            _driver.FindElement(inputSport).Clear();
        }

        public bool IsAlertDifferentSportShown()
        {
            return _driver.FindElements(alertSelectionError).Count > 0 && _driver.FindElement(alertSelectionError).Text == "All invited teams must play the same sport.";
        }

        public bool IsConfirmButtonVisible()
        {
            return _driver.FindElements(confirmTeams).Count > 0;
        }

        /*
        // Used for a previous version with accordion...
        public void OpenTeam(string teamName)
        {
            var accordionTitle = By.Id("Team_" + teamName.Replace(" ", ""));
            var tableTitle = By.Id("Table_" + teamName.Replace(" ", ""));
            WaitForBeingClickable(accordionTitle);
            _driver.FindElement(accordionTitle).Click();
            WaitForBeingVisible(tableTitle);
        }
        */

    }
}