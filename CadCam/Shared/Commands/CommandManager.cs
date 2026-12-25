using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class CommandManager
    {
        [field: CompilerGenerated]
        public ICommand CurrentCommand
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public void Execute()
        {
            CurrentCommand?.Execute();
        }

        public CommandManager()
        {
            CurrentCommand = new SelectCommand();
        }
    }
}
