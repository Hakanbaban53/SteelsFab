using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class CommandManager
    {
        [CompilerGenerated]
        private ICommand icommand_0;

        public ICommand CurrentCommand
        {
            [CompilerGenerated]
            get
            {
                return icommand_0;
            }
            [CompilerGenerated]
            set
            {
                icommand_0 = value;
            }
        }

        public void Execute()
        {
            if (CurrentCommand != null)
            {
                CurrentCommand.Execute();
            }
        }

        public CommandManager()
        {
            CurrentCommand = new SelectCommand();
        }
    }
}
