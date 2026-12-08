using Microsoft.VisualStudio.TestPlatform.Utilities;
using OpenQA.Selenium;

namespace AppForSEII.UIT.Shared
{
    public class DetailGame_PO : PageObject
    {
        private By gameTable = By.Id("gameTable");
        private By teamTable = By.Id("teamTable");

        public DetailGame_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output)
        {
            
        }

        public bool CheckGame(List<string[]> expectedGame)
        {
            return CheckBodyTable(expectedGame, gameTable);
            
        }

        public bool CheckInvitedTeams(List<string[]> expectedTeams)
        {
            return CheckBodyTable(expectedTeams, teamTable);
        }

    }
}