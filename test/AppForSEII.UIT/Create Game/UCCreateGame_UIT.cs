using Microsoft.VisualStudio.TestPlatform.Utilities;

namespace AppForSEII.UIT.Shared
{

    public class UCCreateGame_UIT:UC_UIT
    {
        private ListTeamsForGame_PO selectTeamsForGame_PO;
        public UCCreateGame_UIT(ITestOutputHelper output) : base(output)
        {
            selectTeamsForGame_PO = new ListTeamsForGame_PO(_driver, output);
        }

        private void PreconditionPerformLogin()
        {
            Perform_login("elena@uclm.es", "Password1234%");
        }
    }
}