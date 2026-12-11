using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateTeam
{
    public class ListUsersForTeam_PO : PageObject
    {
        private By _sportBy = By.Id("sport");
        private By _ageBy = By.Id("age");
        private By _searchUsersBy = By.Id("SearchUsers");
        private By _confirmSelectionBy = By.Id("ConfirmSelection");
        private By _tableOfUsersBy = By.Id("TableOfUsers");
        private By _errorMessageBy = By.Id("ErrorMessage");

        private IWebElement _sport() => _driver.FindElement(_sportBy);
        private IWebElement _age() => _driver.FindElement(_ageBy);
        private IWebElement _searchUsersButton() => _driver.FindElement(_searchUsersBy);
        private IWebElement _confirmSelectionButton() => _driver.FindElement(_confirmSelectionBy);

        public ListUsersForTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void SearchUsers(string sportFilter, string ageFilter)
        {
            WaitForBeingVisible(_sportBy);
            _sport().Clear();
            if (!string.IsNullOrEmpty(sportFilter))
            {
                _sport().SendKeys(sportFilter);
            }

            WaitForBeingVisible(_ageBy);
            _age().Clear();
            if (!string.IsNullOrEmpty(ageFilter))
            {
                _age().SendKeys(ageFilter);
            }

            WaitForBeingClickable(_searchUsersBy);
            _searchUsersButton().Click();
            System.Threading.Thread.Sleep(2000);
        }

        public void SelectUsers(List<string> userNames)
        {
            foreach (var userName in userNames)
            {
                By selectBy = By.Id($"SelectUser_{userName}");
                WaitForBeingClickable(selectBy);
                _driver.FindElement(selectBy).Click();
            }
        }

        public void RemoveUsers(List<string> userNames)
        {
            foreach (var userName in userNames)
            {
                By removeBy = By.Id($"RemoveUser_{userName}");
                WaitForBeingClickable(removeBy);
                _driver.FindElement(removeBy).Click();
            }
        }

        public void ConfirmSelection()
        {
            WaitForBeingClickable(_confirmSelectionBy);
            _confirmSelectionButton().Click();
        }

        public bool CheckListOfUsers(List<string[]> expectedUsers)
        {
            return CheckBodyTable(expectedUsers, _tableOfUsersBy);
        }

        public bool CheckMessageError(string expectedError)
        {
            WaitForBeingVisible(_errorMessageBy);
            return _driver.FindElement(_errorMessageBy).Text.Contains(expectedError);
        }
    }
}