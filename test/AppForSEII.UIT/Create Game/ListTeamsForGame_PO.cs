using Microsoft.VisualStudio.TestPlatform.Utilities;

namespace AppForSEII.UIT.Shared 
{
    public class ListTeamsForGame_PO:PageObject
    {
        private By inputSport = By.Id("sport");
        private By inputCaptainName = By.Id("captainName");
        private By inputSearchTeams = By.Id("SearchTeams");
        
        public ListTeamsForGame_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
            
        }

        public void SearchTeams(string sport, string captain)
        {
            WaitForBeingVisible(inputSport);
            if (sport == "") sport="Soccer";
            // Add click in the button search
            _driver.FindElement(inputSport).SendKeys(sport);
            _driver.FindElement(inputCaptainName).SendKeys(captain);
            _driver.FindElement(inputSearchTeams).Click();
        }

        // Clicking in the button confirm to go to the create game page
        public void navigateToCreate()
        {
            
        }

        public void selectingTeamsButton()
        {
            // Add foreach every movie
        }

        // Check the results 
        public bool CheckResultTable()
        {
            // Use CheckBodyTable
            return true;
        }

    }
}