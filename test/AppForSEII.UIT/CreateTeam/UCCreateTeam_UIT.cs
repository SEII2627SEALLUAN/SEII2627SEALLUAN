using System;
using System.Collections.Generic;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateTeam
{
    public class UCCreateTeam_UIT : UC_UIT
    {
        // Seeded user 1 (Elena)
        private const string userName1 = "Elena";
        private const string userSurname1 = "Navarro Martínez";
        private const string userAge1 = "41";
        private const string userSkill1 = "-";
        private const string userEmail1 = "elena@uclm.es";

        // Seeded user 2 (Peter)
        private const string userName2 = "Peter";
        private const string userSurname2 = "Jackson";
        private const string userAge2 = "28";
        private const string userSkill2 = "-";
        private const string userEmail2 = "peter@uclm.es";

        // Valid & invalid team creation data
        private const string validTeamName = "EaglesFC";
        private const string validSport = "Soccer";
        private const string validMaxMembers = "10";
        private const string validMinAge = "18";
        private const string validMaxAge = "45";
        private const string validDescription = "Competitive team";
        private const string validInvitationMessage = "Join our team!";
        private const string existingTeamName = "Soccer Stars";

        private readonly ListUsersForTeam_PO _listUsersForTeam_PO;
        private readonly CreateTeam_PO _createTeam_PO;
        private readonly DetailTeam_PO _detailTeam_PO;

        public UCCreateTeam_UIT(ITestOutputHelper output) : base(output)
        {
            _listUsersForTeam_PO = new ListUsersForTeam_PO(_driver, _output);
            _createTeam_PO = new CreateTeam_PO(_driver, _output);
            _detailTeam_PO = new DetailTeam_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        private void InitialStepsForCreateTeam()
        {
            Precondition_perform_login();
            var creatingTeamBy = By.Id("CreatingTeam");
            _listUsersForTeam_PO.WaitForBeingVisible(creatingTeamBy);
            System.Threading.Thread.Sleep(500);
            _driver.FindElement(creatingTeamBy).Click();
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF1_NoUsersAvailable()
        {
            // Arrange
            InitialStepsForCreateTeam();

            // Act
            _listUsersForTeam_PO.SearchUsers("Soccer", "99");
            _listUsersForTeam_PO.WaitForBeingVisible(By.Id("NoUsersFound"));
            var noUsersText = _driver.FindElement(By.Id("NoUsersFound")).Text;

            // Assert
            Assert.Contains("There are no players available for the selected filters", noUsersText);
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF2_filtering()
        {
            // Arrange
            InitialStepsForCreateTeam();
            var expectedUsers = new List<string[]>
            {
                new string[] { userName1, userSurname1, userAge1, userSkill1 },
                new string[] { userName2, userSurname2, userAge2, userSkill2 },
            };

            // Act
            _listUsersForTeam_PO.SearchUsers("Soccer", "");

            // Assert
            Assert.True(_listUsersForTeam_PO.CheckListOfUsers(expectedUsers));
        }

        [Theory]
        [InlineData("", userAge2, userName2, userSurname2, userAge2, userSkill2)]
        [InlineData("Soccer", userAge1, userName1, userSurname1, userAge1, userSkill1)]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF2_filteringByAgeAndSport(
            string sportFilter, string ageFilter,
            string expectedName, string expectedSurname, string expectedAge, string expectedSkill)
        {
            // Arrange
            InitialStepsForCreateTeam();
            var expectedUsers = new List<string[]>
            {
                new string[] { expectedName, expectedSurname, expectedAge, expectedSkill },
            };

            // Act
            _listUsersForTeam_PO.SearchUsers(sportFilter, ageFilter);

            // Assert
            Assert.True(_listUsersForTeam_PO.CheckListOfUsers(expectedUsers));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_ModifySelectedUsers()
        {
            // Arrange
            InitialStepsForCreateTeam();
            _listUsersForTeam_PO.SearchUsers("Soccer", "");
            var expectedRemaining = new List<string[]>
            {
                new string[] { userEmail2, userSurname2, userAge2, "" },
            };

            // Act
            _listUsersForTeam_PO.SelectUsers(new List<string> { userEmail1, userEmail2 });
            _listUsersForTeam_PO.RemoveUsers(new List<string> { userEmail1 });

            // Assert
            _listUsersForTeam_PO.WaitForBeingVisible(By.Id("TableOfSelectedUsers"));
            Assert.True(_listUsersForTeam_PO.CheckBodyTable(expectedRemaining, By.Id("TableOfSelectedUsers")));
        }

        [Theory]
        [InlineData("FC", validSport, validMaxMembers, validMinAge, validMaxAge, validInvitationMessage, "Team name must have more than 3 and less than 10 characters.")]
        [InlineData("TeamNameTooLong", validSport, validMaxMembers, validMinAge, validMaxAge, validInvitationMessage, "Team name must have more than 3 and less than 10 characters.")]
        [InlineData(validTeamName, "", validMaxMembers, validMinAge, validMaxAge, validInvitationMessage, "Please select a sport for the team.")]
        [InlineData(validTeamName, validSport, validMaxMembers, "2", validMaxAge, validInvitationMessage, "Age range must start at minimum age 3")]
        [InlineData(validTeamName, validSport, validMaxMembers, validMinAge, validMaxAge, "Hi", "at least 3 characters")]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF3_ValidationErrors(
            string teamName, string sport, string maxMembers, string minAge, string maxAge,
            string invitationMessage, string expectedError)
        {
            // Arrange
            InitialStepsForCreateTeam();
            _listUsersForTeam_PO.SearchUsers("Soccer", "");
            _listUsersForTeam_PO.SelectUsers(new List<string> { userEmail2 });
            _listUsersForTeam_PO.ConfirmSelection();

            // Act
            _createTeam_PO.FillTeamInfo(teamName, sport, maxMembers, minAge, maxAge);
            _createTeam_PO.SetInvitationMessage(userEmail2, invitationMessage);
            _createTeam_PO.WaitForBeingClickable(By.Id("Submit"));
            _driver.FindElement(By.Id("Submit")).Click();

            // Assert
            Assert.True(_createTeam_PO.CheckErrorMessage(expectedError));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF4_TooFewPlayersForSport()
        {
            // Arrange
            InitialStepsForCreateTeam();
            _listUsersForTeam_PO.SearchUsers("Soccer", "");
            _listUsersForTeam_PO.SelectUsers(new List<string> { userEmail2 });
            _listUsersForTeam_PO.ConfirmSelection();

            // Act
            _createTeam_PO.FillTeamInfo(validTeamName, validSport, validMaxMembers, validMinAge, validMaxAge, validDescription);
            _createTeam_PO.SetInvitationMessage(userEmail2, validInvitationMessage);
            _createTeam_PO.SubmitAndConfirmDialog(confirm: true);

            // Assert
            Assert.True(_createTeam_PO.CheckErrorMessage("return to Step 2"));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_AF5_DuplicateTeamName()
        {
            // Arrange
            InitialStepsForCreateTeam();
            _listUsersForTeam_PO.SearchUsers("Soccer", "");
            _listUsersForTeam_PO.SelectUsers(new List<string> { userEmail1, userEmail2 });
            _listUsersForTeam_PO.ConfirmSelection();

            // Act
            _createTeam_PO.FillTeamInfo(existingTeamName, validSport, validMaxMembers, validMinAge, validMaxAge, validDescription);
            _createTeam_PO.SetInvitationMessage(userEmail1, validInvitationMessage);
            _createTeam_PO.SetInvitationMessage(userEmail2, validInvitationMessage);
            _createTeam_PO.SubmitAndConfirmDialog(confirm: true);

            // Assert
            Assert.True(_createTeam_PO.CheckErrorMessage(existingTeamName));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_BF_CreateTeamSuccess()
        {
            // Arrange
            InitialStepsForCreateTeam();
            _listUsersForTeam_PO.SearchUsers("Soccer", "");
            var expectedInvitedPlayers = new List<string[]>
            {
                new string[] { userEmail1, userSurname1, userAge1, validInvitationMessage },
                new string[] { userEmail2, userSurname2, userAge2, validInvitationMessage },
            };

            // Act
            _listUsersForTeam_PO.SelectUsers(new List<string> { userEmail1, userEmail2 });
            _listUsersForTeam_PO.ConfirmSelection();

            _createTeam_PO.FillTeamInfo(validTeamName, validSport, validMaxMembers, validMinAge, validMaxAge, validDescription);
            _createTeam_PO.SetInvitationMessage(userEmail1, validInvitationMessage);
            _createTeam_PO.SetInvitationMessage(userEmail2, validInvitationMessage);
            _createTeam_PO.SubmitAndConfirmDialog(confirm: true);

            // Assert
            Assert.True(_detailTeam_PO.CheckTeamDetails(
                validTeamName,
                validSport,
                $"{validMinAge} - {validMaxAge}",
                $"{userName1} {userSurname1}"));
            Assert.True(_detailTeam_PO.CheckInvitedPlayers(expectedInvitedPlayers));
        }
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_DetailTeam_ValidTeam()
        {
            // Arrange
            int teamId = 1; // "Soccer Stars" from SeedData
            var expectedInvitedPlayers = new List<string[]>
            {
                new string[] { "Peter", "Jackson", "28", "Join Soccer Stars team!" }
            };

            // Act
            _driver.Navigate().GoToUrl(_URI + $"teams/detailteam?TeamID={teamId}");

            // Assert
            Assert.True(_detailTeam_PO.CheckTeamDetails(
                "Soccer Stars",
                "Soccer",
                "18 - 40",
                "Elena Navarro Martínez"));
            Assert.True(_detailTeam_PO.CheckInvitedPlayers(expectedInvitedPlayers));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC_DetailTeam_InvalidId()
        {
            // Arrange
            int invalidId = 99999;

            // Act
            _driver.Navigate().GoToUrl(_URI + $"teams/detailteam?TeamID={invalidId}");

            // Assert
            Assert.True(_detailTeam_PO.CheckError($"Error! There is no team with id={invalidId}."));
        }
    }
}