using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.CreateTeam
{
    public class UCCreateTeam_UIT : UC_UIT
    {
        private ListUsersForTeam_PO _listUsersForTeam_PO;

        private const string userName1 = "Peter";
        private const string userSurname1 = "Garcia";
        private const string userAge1 = "22";
        private const string userSports1 = "Soccer (Intermediate)";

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
            _listUsersForTeam_PO.WaitForBeingVisible(By.Id("CreateTeam"));
            _driver.FindElement(By.Id("CreateTeam")).Click();
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_AF2_filtering()
        {
            // Arrange
            InitialStepsForCreateTeam();
            var expectedUsers = new List<string[]>
            {
                new string[] { userName1, userSurname1, userAge1, userSports1 },
            };

            // Act
            _listUsersForTeam_PO.SearchUsers("Soccer", "");

            // Assert
            Assert.True(_listUsersForTeam_PO.CheckListOfUsers(expectedUsers));
        }
    }
}