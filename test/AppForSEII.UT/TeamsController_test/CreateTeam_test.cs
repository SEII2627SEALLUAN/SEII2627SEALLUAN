using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.TeamDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII.UT.TeamsController_test
{
    public class CreateTeam_test : AppForSEII4SqliteUT
    {
        private const string _userEmail = "elena@uclm.es";
        private const string _userName = "Elena";
        private const string _userSurname = "Navarro Martínez";
        private const string _sportName = "Soccer";
        private const string _playerEmail = "player@uclm.es";
        private const string _playerUserName = "Player";

        private readonly Sport _sport;
        private readonly ApplicationUser _captain;
        private readonly ApplicationUser _invitedPlayer;

        public CreateTeam_test()
        {
            _sport = new Sport(
                name: _sportName,
                minimumNumberOfPlayers: 2,
                numberofRefeeres: 1,
                description: "Description of Soccer",
                basicRules: "Rules of Soccer"
            );

            _captain = new ApplicationUser(
                "1",
                _userName,
                _userSurname,
                new DateOnly(1985, 5, 20),
                41,
                Gender.Female,
                _userEmail
            );

            _invitedPlayer = new ApplicationUser(
                "2",
                _playerUserName,
                "Player Surname",
                new DateOnly(1995, 1, 1),
                30,
                Gender.Male,
                _playerEmail
            );

            _context.Sports.Add(_sport);
            _context.ApplicationUsers.Add(_captain);
            _context.ApplicationUsers.Add(_invitedPlayer);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> TestCasesFor_CreateTeam_Error()
        {
            var emptyInvitations = new List<TeamInvitationDTO>();

            var validInvitations = new List<TeamInvitationDTO>
            {
                new TeamInvitationDTO(_playerEmail, "Join our team!")
            };

            var duplicateInvitations = new List<TeamInvitationDTO>
            {
                new TeamInvitationDTO(_playerEmail, "First invite"),
                new TeamInvitationDTO(_playerEmail, "Second invite")
            };

            var captainInvited = new List<TeamInvitationDTO>
            {
                new TeamInvitationDTO(_userEmail, "Captain invite")
            };

            var teamSportNotExist = new TeamForCreateDTO("SocStars", "A team created", 12, 18, 40, "NonExistentSport", _userEmail, emptyInvitations);
            var teamUserNotExist = new TeamForCreateDTO("SocStars", "A team created", 12, 18, 40, _sportName, "unknown@uclm.es", emptyInvitations);
            var teamInvalidAgeRange = new TeamForCreateDTO("SocStars", "A team created", 12, 45, 30, _sportName, _userEmail, validInvitations);
            var teamDuplicateInvitation = new TeamForCreateDTO("SocStars", "A team created", 12, 18, 40, _sportName, _userEmail, duplicateInvitations);
            var teamCaptainInvited = new TeamForCreateDTO("SocStars", "A team created", 12, 18, 40, _sportName, _userEmail, captainInvited);

            var allTests = new List<object[]>
            {
                new object[] { teamSportNotExist, "Error! Selected sport does not exist." },
                new object[] { teamUserNotExist, "Error! Captain user is not registered" },
                new object[] { teamInvalidAgeRange, "Error! Minimum age cannot be greater than maximum age." },
                new object[] { teamDuplicateInvitation, "Error! A player cannot be invited twice." },
                new object[] { teamCaptainInvited, "Error! The captain cannot be invited to his own team." },
            };

            return allTests;
        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateTeam_Error))]
        public async Task CreateTeam_Error_test(TeamForCreateDTO teamDTO, string errorExpected)
        {
            var mock = new Mock<ILogger<TeamsController>>();
            ILogger<TeamsController> logger = mock.Object;

            var controller = new TeamsController(logger, _context);

            var result = await controller.CreateTeam(teamDTO);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            var errorActual = problemDetails.Errors.First().Value[0];

            Assert.StartsWith(errorExpected, errorActual);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateTeam_DuplicateTeamName_Error_test()
        {
            var existingTeam = new Team(
                id: 0,
                name: "ExistingTeam",
                description: "Already in DB",
                maxMembers: 12,
                minAge: 18,
                maxAge: 40,
                sport: _sport,
                applicationUser: _captain,
                gameInvitations: null
            );
            _context.Teams.Add(existingTeam);
            await _context.SaveChangesAsync();

            var mock = new Mock<ILogger<TeamsController>>();
            var controller = new TeamsController(mock.Object, _context);

            var teamDTO = new TeamForCreateDTO(
                "ExistingTeam",
                "Duplicate team",
                12,
                18,
                40,
                _sportName,
                _userEmail,
                new List<TeamInvitationDTO> { new TeamInvitationDTO(_playerEmail, "Join!") }
            );

            var result = await controller.CreateTeam(teamDTO);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            var errorActual = problemDetails.Errors["Name"][0];

            Assert.Equal("Error! Team's name must be unique.", errorActual);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateTeam_Success_test()
        {
            var mock = new Mock<ILogger<TeamsController>>();
            ILogger<TeamsController> logger = mock.Object;

            var controller = new TeamsController(logger, _context);

            var teamInvitations = new List<TeamInvitationDTO>
            {
                new TeamInvitationDTO(_playerEmail, "Join our team!")
            };

            var teamDTO = new TeamForCreateDTO(
                "SocStars",
                null,
                12,
                18,
                40,
                _sportName,
                _userEmail,
                teamInvitations
            );

            var expectedInvitations = new List<TeamInvitationDTO>
            {
                new TeamInvitationDTO(_playerEmail, "Player Surname", 30, "Join our team!")
            };

            var expectedTeamDetail = new TeamDTO(
                1,
                "SocStars",
                18,
                40,
                12,
                _userName,
                _userSurname,
                _sportName,
                expectedInvitations
            );

            var result = await controller.CreateTeam(teamDTO);

            var okresult = Assert.IsType<CreatedAtActionResult>(result);
            var actualresult = Assert.IsType<TeamDTO>(okresult.Value);
            Assert.Equal(expectedTeamDetail, actualresult);
        }
    }
}