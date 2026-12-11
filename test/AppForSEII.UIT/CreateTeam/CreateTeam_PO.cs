using System;
using System.Collections.Generic;
using System.Linq;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace AppForSEII.UIT.CreateTeam
{
    public class CreateTeam_PO : PageObject
    {
        private readonly By _teamNameBy = By.Id("team_name");
        private readonly By _sportNameBy = By.Id("sport_name");
        private readonly By _maxMembersBy = By.Id("max_members");
        private readonly By _minAgeBy = By.Id("min_age");
        private readonly By _maxAgeBy = By.Id("max_age");
        private readonly By _descriptionBy = By.Id("description");
        private readonly By _submitBy = By.Id("Submit");
        private readonly By _modifyInvitationsBy = By.Id("modifyTeamInvitations");
        private readonly By _returnToStep2By = By.Id("ReturnToStep2");
        private readonly By _errorsShownBy = By.Id("ErrorsShown");
        private readonly By _tableOfSelectedPlayersBy = By.Id("TableOfSelectedPlayers");

        private IWebElement _teamName() => _driver.FindElement(_teamNameBy);
        private SelectElement _sportNameSelect() => new SelectElement(_driver.FindElement(_sportNameBy));
        private IWebElement _maxMembers() => _driver.FindElement(_maxMembersBy);
        private IWebElement _minAge() => _driver.FindElement(_minAgeBy);
        private IWebElement _maxAge() => _driver.FindElement(_maxAgeBy);
        private IWebElement _description() => _driver.FindElement(_descriptionBy);
        private IWebElement _submitButton() => _driver.FindElement(_submitBy);

        public CreateTeam_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillTeamInfo(
            string name,
            string sport,
            string maxMembers,
            string minAge,
            string maxAge,
            string? description = null)
        {
            WaitForBeingVisible(_teamNameBy);
            _teamName().Clear();
            if (!string.IsNullOrEmpty(name))
            {
                _teamName().SendKeys(name);
            }

            if (!string.IsNullOrEmpty(sport))
            {
                WaitForBeingClickable(_sportNameBy);
                _sportNameSelect().SelectByText(sport);
            }

            if (!string.IsNullOrEmpty(maxMembers))
            {
                _maxMembers().Clear();
                _maxMembers().SendKeys(maxMembers);
            }

            if (!string.IsNullOrEmpty(minAge))
            {
                _minAge().Clear();
                _minAge().SendKeys(minAge);
            }

            if (!string.IsNullOrEmpty(maxAge))
            {
                _maxAge().Clear();
                _maxAge().SendKeys(maxAge);
            }

            if (description != null)
            {
                _description().Clear();
                if (!string.IsNullOrEmpty(description))
                {
                    _description().SendKeys(description);
                }
            }
        }

        public void SetInvitationMessage(string userName, string message)
        {
            By inputBy = By.Id($"invitation_{userName}");
            WaitForBeingClickable(inputBy);
            var el = _driver.FindElement(inputBy);
            el.Clear();
            if (!string.IsNullOrEmpty(message))
            {
                el.SendKeys(message);
            }
        }

        public void SubmitAndConfirmDialog(bool confirm = true)
        {
            WaitForBeingClickable(_submitBy);
            _submitButton().Click();

            By dialogActionBy = confirm
                ? By.XPath("//div[contains(@class,'modal')]//button[normalize-space()='Confirm']")
                : By.XPath("//div[contains(@class,'modal')]//button[normalize-space()='Cancel']");

            WaitForBeingClickable(dialogActionBy);
            _driver.FindElement(dialogActionBy).Click();
        }

        public void ClickReturnToStep2()
        {
            WaitForBeingClickable(_returnToStep2By);
            _driver.FindElement(_returnToStep2By).Click();
        }

        public void ClickModifySelectedPlayers()
        {
            WaitForBeingClickable(_modifyInvitationsBy);
            _driver.FindElement(_modifyInvitationsBy).Click();
        }

        public bool CheckSelectedPlayers(List<string[]> expectedRows)
        {
            return CheckBodyTable(expectedRows, _tableOfSelectedPlayersBy);
        }

        public bool CheckErrorMessage(string expectedText)
        {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text.Contains(expectedText);
        }
    }
}