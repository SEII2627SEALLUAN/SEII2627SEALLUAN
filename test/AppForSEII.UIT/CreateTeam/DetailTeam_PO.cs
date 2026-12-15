using System.Collections.Generic;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateTeam
{
    public class DetailTeam_PO : PageObject
    {
        private readonly By _teamNameBy = By.Id("TeamName");
        private readonly By _sportNameBy = By.Id("SportName");
        private readonly By _ageRangeBy = By.Id("AgeRange");
        private readonly By _captainNameSurnameBy = By.Id("CaptainNameSurname");
        private readonly By _invitedPlayersBy = By.Id("InvitedPlayers");
        private readonly By _errorsShownBy = By.Id("ErrorsShown");

        public DetailTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckTeamDetails(
            string expectedName,
            string expectedSport,
            string expectedAgeRange,
            string expectedCaptainFullName)
        {
            WaitForBeingVisible(_teamNameBy);
            return _driver.FindElement(_teamNameBy).Text.Trim() == expectedName
                && _driver.FindElement(_sportNameBy).Text.Trim() == expectedSport
                && _driver.FindElement(_ageRangeBy).Text.Trim() == expectedAgeRange
                && _driver.FindElement(_captainNameSurnameBy).Text.Trim().Contains(expectedCaptainFullName);
        }

        public bool CheckInvitedPlayers(List<string[]> expectedPlayers)
        {
            return CheckBodyTable(expectedPlayers, _invitedPlayersBy);
        }

        public bool CheckError(string expectedError)
        {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text.Contains(expectedError);
        }
    }
}