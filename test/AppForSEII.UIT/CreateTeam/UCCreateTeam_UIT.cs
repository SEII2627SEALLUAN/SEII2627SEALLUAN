using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateTeam
{
    public class UCCreateTeam_UIT : UC_UIT
    {
        private ListUsersForTeam_PO _listUsersForTeam_PO;

        private const string userName1 = "Elena";
        private const string userSurname1 = "Navarro Martínez";
        private const string userAge1 = "41";
        private const string userSkill1 = "-";

        private const string userName2 = "Peter";
        private const string userSurname2 = "Jackson";
        private const string userAge2 = "28";
        private const string userSkill2 = "-";

        public UCCreateTeam_UIT(ITestOutputHelper output) : base(output)
        {
            _listUsersForTeam_PO = new ListUsersForTeam_PO(_driver, _output);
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
        [Trait("LevelTesting", "Funcional Testing")]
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
    }
}