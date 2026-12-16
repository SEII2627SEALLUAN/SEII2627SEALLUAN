using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Microsoft.VisualStudio.TestPlatform.Utilities;

namespace AppForSEII.UIT.Shared
{

    public class UCCreateGame_UIT:UC_UIT
    {
        // First team data
        private const string teamName = "Soccer Stars";
        private const string captainName = "Elena";
        private const string captainSurname = "Navarro Martínez";
        private const string numberOfMembers = "12";
        private const string minimumAge = "18";
        private const string maxAge = "40";
        private const string sportName = "Soccer";
        // Second team data
        private const string teamName2 = "Soccer Legends";
        private const string captainName2 = "Elena";
        private const string captainSurname2 = "Navarro Martínez";
        private const string numberOfMembers2 = "12";
        private const string minimumAge2 = "18";
        private const string maxAge2 = "40";
        private const string sportName2 = "Soccer";
        // Third team data
        private const string teamName3 = "Basketball Legends";
        private const string captainName3 = "Elena";
        private const string captainSurname3 = "Navarro Martínez";
        private const string numberOfMembers3 = "12";
        private const string minimumAge3 = "18";
        private const string maxAge3 = "40";
        private const string sportName3 = "Basketball";
        // Mandatory data
        private const string validPlace =  "Bernabeu";
        private const string validGameName = "Friendly match 2";
        private const string validGameName2 = "Friendly match 3";
        private const string validMessage = "Dear Team, the game is starting!";
        // Game name that already exists
        private const string seedGameName = "Basketball night";

        private ListTeamsForGame_PO selectTeamsForGame_PO;
        private CreateGame_PO createGame_PO;
        private DetailGame_PO detailGame_PO;
        public UCCreateGame_UIT(ITestOutputHelper output) : base(output)
        {
            selectTeamsForGame_PO = new ListTeamsForGame_PO(_driver, output);
            createGame_PO = new CreateGame_PO(_driver, output);
            detailGame_PO = new DetailGame_PO(_driver, output);
        }

        private void PreconditionPerformLogin()
        {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        [Theory]
        [InlineData(teamName, captainName, captainSurname, numberOfMembers, minimumAge, maxAge, sportName, teamName2, captainName2, captainSurname2, numberOfMembers2, minimumAge2, maxAge2, sportName2, sportName, captainName)]
        [InlineData(teamName, captainName, captainSurname, numberOfMembers, minimumAge, maxAge, sportName, teamName2, captainName2, captainSurname2, numberOfMembers2, minimumAge2, maxAge2, sportName2, "", captainName)]
        [InlineData(teamName, captainName, captainSurname, numberOfMembers, minimumAge, maxAge, sportName, teamName2, captainName2, captainSurname2, numberOfMembers2, minimumAge2, maxAge2, sportName2, sportName, "")]

        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_4_5_6_AF2_UC_filtering(
            string teamName, string captainName, string captainSurname, string numberOfMembers,
            string minimumAge, string maxAge, string sportName,
            string teamName2, string captainName2, string captainSurname2, string numberOfMembers2,
            string minimumAge2, string maxAge2, string sportName2,
            string filterSport, string filterCaptain)
        {
            // Arrange
            var expectedTeams = new List<string[]> { 
                new string[] {teamName, captainName, captainSurname, numberOfMembers, minimumAge, maxAge, sportName}, 
                new string[] {teamName2, captainName2, captainSurname2, numberOfMembers2, minimumAge2, maxAge2, sportName2}
                };
            
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(filterSport, filterCaptain);
            // Assert
            Assert.True(selectTeamsForGame_PO.CheckResultTable(expectedTeams));
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_3_AF1_NoTeamsAvailable()
        {
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "No such captain");

            Assert.True(selectTeamsForGame_PO.IsAlertNoTeamsShown());

        }
        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void BF_AF2_AF5()
        {
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            // Filter by sport
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            // Selecting teams from the list
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName, teamName2});
            selectTeamsForGame_PO.navigateToCreate();
            // Fill in information except for game's name
            createGame_PO.fillInGameInfo("", validPlace, DateTime.Today.AddDays(3), "18:00");
            createGame_PO.fillInMessage(teamName, validMessage);
            createGame_PO.fillInMessage(teamName2, validMessage);
            createGame_PO.submitGame();

            Assert.Equal("The game name is required", createGame_PO.GetValidationErrors().Trim(), ignoreCase: true, ignoreLineEndingDifferences:true);
            Assert.False(createGame_PO.IsDialogShown(), "The dialog must not open with invalid data");
        }

        [Fact]
        [Trait("Level Testing", "Functional Testing")]
        public void UC3_7_AF2_UC_filteringBySport()
        {
            // Arrange
            var expectedTeam = new List<string[]>
            {
                new string[] {teamName3, captainName3, captainSurname3, numberOfMembers3, minimumAge3, maxAge3, sportName3}
            };

            // Act 
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName3, "");

            // Assert
            Assert.True(selectTeamsForGame_PO.CheckResultTable(expectedTeam));
        }

        [Fact]
        [Trait("Level Testing", "Functional Testing")]
        public void UC3_ConfirmAvailability()
        {
            // Act 
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            // Assert
            Assert.False(selectTeamsForGame_PO.IsConfirmButtonVisible(), "Confirm button must be hidden");

            // Act 2
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> { teamName });
            _output.WriteLine(_driver.FindElement(By.TagName("body")).Text);
            // Assert 2
            Assert.True(selectTeamsForGame_PO.IsConfirmButtonVisible(), "Confirm button must be shown");


        }

        [Fact]
        [Trait("Level Testing", "Functional Testing")]
        public void UC3_ModifySelectedTeams()
        {
            // Arrange
            var expectedTeam = new List<string[]>
            {
                new string[] {teamName, captainName, captainSurname, numberOfMembers, minimumAge, maxAge, sportName}
            };
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName, teamName2});
            selectTeamsForGame_PO.removeTeam(teamName2);

            // Assert
            Assert.True(selectTeamsForGame_PO.CheckResultTableSelected(expectedTeam));
        }

        [Fact]
        [Trait("Level Testing", "Functional Testing")]
        public void UC3_TeamsFromDifferentSports()
        {
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName});
            selectTeamsForGame_PO.clearSportInput();
            selectTeamsForGame_PO.SearchTeams(sportName3, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName3});

            // Assert
            Assert.True(selectTeamsForGame_PO.IsAlertDifferentSportShown());

        }

        [Theory]
        [InlineData("", validPlace, 2, validMessage, "The game name is required")]
        [InlineData(validGameName, "Gym", 2, validMessage, "The place must have between 6 and 50 characters.")]
        [InlineData(validGameName, validPlace, -1, validMessage, "The game must take place in the future.")]
        [InlineData(validGameName, validPlace, 2, "The game is starting!", "The message must start with \"Dear Team,\" and have between 11 and 200 characters.")]
        [Trait("Level Testing", "Functional Testing")]
        public void UC3_10_11_12_13_AF5_MandatoryData(string gameName, string place, int daysFromToday, string message, string expectedError) 
        {
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName});
            selectTeamsForGame_PO.navigateToCreate();

            createGame_PO.fillInGameInfo(gameName, place, DateTime.Today.AddDays(daysFromToday), "18:00");
            createGame_PO.fillInMessage(teamName, message);
            createGame_PO.submitGame();

            // Assert
            Assert.Equal(expectedError, createGame_PO.GetValidationErrors().Trim(), ignoreCase: true, ignoreLineEndingDifferences:true);
            Assert.False(createGame_PO.IsDialogShown(), "The dialog must not open with invalid data");
        }

        [Fact]
        [Trait("Level Testing", "Functional Testing")]
        public void UC3_14_AF5_DuplicatedGameName()
        {
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName});
            selectTeamsForGame_PO.navigateToCreate();

            createGame_PO.fillInGameInfo(seedGameName, validPlace, DateTime.Today.AddDays(1), "18:00");
            createGame_PO.submitGame();
            createGame_PO.PressOkModalDialog();

            // Assert
            Assert.Equal("A game name must be unique", createGame_PO.GetValidationErrors().Trim(), 
                ignoreCase: true, ignoreLineEndingDifferences: true);
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_15_16_17_AF5_DateTimeMandatory(bool isFilledDate, bool isFilledTime)
        {
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName});
            selectTeamsForGame_PO.navigateToCreate();

            createGame_PO.fillInGameInfo(validGameName, validPlace,
            isFilledDate ? DateTime.Today.AddDays(2) : null,
            isFilledTime ? "18:00" : null);
            createGame_PO.submitGame();

            Assert.Equal("The date and the time are required.", createGame_PO.GetValidationErrors().Trim(), ignoreCase: true, ignoreLineEndingDifferences: true);
            Assert.False(createGame_PO.IsDialogShown());

        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_8_AF3_NotEnoughTeams()
        {
            var gameName = "Game" + DateTime.Now.Ticks;
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName});
            selectTeamsForGame_PO.navigateToCreate();
            createGame_PO.fillInGameInfo(gameName, validPlace, DateTime.Today.AddDays(3), "18:00");
            createGame_PO.submitGame();
            createGame_PO.PressOkModalDialog();

            // Assert
            Assert.Equal("There should be at least '2'", createGame_PO.GetValidationErrors().Trim(),
                ignoreCase: true, ignoreLineEndingDifferences: true);
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_9_AF4_InvalidCaptain()
        {
            var gameName = "Game" + DateTime.Now.Ticks;
            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName, teamName2});
            selectTeamsForGame_PO.navigateToCreate();

            createGame_PO.fillInCreator("peter@uclm.es");
            createGame_PO.fillInGameInfo(gameName, validPlace, DateTime.Today.AddDays(4), "22:22");
            createGame_PO.submitGame();
            createGame_PO.PressOkModalDialog();

            // Assert
            Assert.Equal("Error! The user is not the captain of any of the invited teams", createGame_PO.GetValidationErrors().Trim(), ignoreCase: true, ignoreLineEndingDifferences: true);
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_1_BasicFlow()
        {
            // Arrange
            var description = "A friendly match";
            var futureDate = DateTime.Today.AddDays(3);
            var gameName = "Game" + DateTime.Now.Ticks;


            var expectedGame = new List<String[]>
            {
                new string[] {gameName, sportName, futureDate.ToString("dd/MM/yyyy"), "18:00", validPlace, description}
            };

            var expectedTeams = new List<String[]>
            {
                new string[] { teamName, captainName + " " + captainSurname, numberOfMembers, minimumAge, maxAge, sportName, validMessage},
                new string[] { teamName2, captainName2 + " " + captainSurname2, numberOfMembers2, minimumAge2, maxAge2, sportName2, validMessage},
            };

            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName, teamName2});
            selectTeamsForGame_PO.navigateToCreate();

            createGame_PO.fillInGameInfo(gameName, validPlace, futureDate, "18:00", description);
            createGame_PO.fillInMessage(teamName, "Dear Team, the game is starting!");
            createGame_PO.fillInMessage(teamName2, "Dear Team, the game is starting!");
            createGame_PO.submitGame();
            createGame_PO.PressOkModalDialog();

            // Assert
            Assert.True(detailGame_PO.CheckGame(expectedGame), "The game detail is not correct");
            Assert.True(detailGame_PO.CheckInvitedTeams(expectedTeams), "The teams invited are not correct");
        }

        [Fact]
        [Trait("LevelTesting", "Functional Testing")]
        public void UC3_2_BasicFlowNoDescription()
        {
            // Arrange
            var futureDate = DateTime.Today.AddDays(3);
            var gameName = "Game" + DateTime.Now.Ticks;

            var expectedGame = new List<String[]>
            {
                new string[] {gameName, sportName, futureDate.ToString("dd/MM/yyyy"), "18:00", validPlace}
            };

            var expectedTeams = new List<String[]>
            {
                new string[] { teamName, captainName + " " + captainSurname, numberOfMembers, minimumAge, maxAge, sportName, validMessage},
                new string[] { teamName2, captainName2 + " " + captainSurname2, numberOfMembers2, minimumAge2, maxAge2, sportName2, validMessage},
            };

            // Act
            Initial_step_opening_the_web_page();
            selectTeamsForGame_PO.GoToPageFromMenu();
            selectTeamsForGame_PO.SearchTeams(sportName, "");
            selectTeamsForGame_PO.selectingTeamsButton(new List<string> {teamName, teamName2});
            selectTeamsForGame_PO.navigateToCreate();

            createGame_PO.fillInGameInfo(gameName, validPlace, futureDate, "18:00");
            createGame_PO.fillInMessage(teamName, "Dear Team, the game is starting!");
            createGame_PO.fillInMessage(teamName2, "Dear Team, the game is starting!");
            createGame_PO.submitGame();
            createGame_PO.PressOkModalDialog();

            // Assert
            Assert.True(detailGame_PO.CheckGame(expectedGame), "The game detail is not correct");
            Assert.True(detailGame_PO.CheckInvitedTeams(expectedTeams), "The teams invited are not correct");


        }

    }
}