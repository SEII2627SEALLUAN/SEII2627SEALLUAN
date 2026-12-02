using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class TeamStateContainer
    {
        public TeamForCreateDTO Team { get; private set; } = new TeamForCreateDTO()
        {
            TeamInvitations = new List<TeamInvitationDTO>()
        };

        // Stores formatted "Sport (Skill/5)" per UserName for Step 4 display without altering TeamInvitationDTO
        public Dictionary<string, string> SelectedUserSkills { get; } = new();

        public event Action? OnChange;

        public void NotifyStateChanged() => OnChange?.Invoke();

        public string GetUserSkill(string userName)
        {
            return SelectedUserSkills.TryGetValue(userName, out var skill) && !string.IsNullOrWhiteSpace(skill)
                ? skill
                : "-";
        }

        public void AddUserToTeam(ApplicationUserDTO user)
        {
            if (!Team.TeamInvitations.Any(ti => ti.UserName == user.UserName))
            {
                Team.TeamInvitations.Add(new TeamInvitationDTO()
                {
                    UserName = user.UserName,
                    UserSurname = user.Surname,
                    UserAge = user.Age,
                    InvitationMessage = "Dear Player, join my team!"
                });

                if (!string.IsNullOrWhiteSpace(user.UserName))
                {
                    SelectedUserSkills[user.UserName] = user.Skill ?? string.Empty;
                }

                NotifyStateChanged();
            }
        }

        public void RemoveUserFromTeam(TeamInvitationDTO item)
        {
            Team.TeamInvitations.Remove(item);
            if (!string.IsNullOrWhiteSpace(item.UserName))
            {
                SelectedUserSkills.Remove(item.UserName);
            }
            NotifyStateChanged();
        }

        public void ClearTeamCart()
        {
            Team.TeamInvitations.Clear();
            SelectedUserSkills.Clear();
            NotifyStateChanged();
        }

        public void TeamProcessed()
        {
            Team = new TeamForCreateDTO()
            {
                TeamInvitations = new List<TeamInvitationDTO>()
            };
            SelectedUserSkills.Clear();
            NotifyStateChanged();
        }
    }
}