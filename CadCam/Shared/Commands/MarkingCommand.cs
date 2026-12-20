namespace SteelsCAM.CadCam.Command
{
    public abstract class MarkingCommand : BaseCommand
    {
        protected MarkingCommandArgs MarkingCommandArgs;

        public MarkingCommand(MarkingCommandArgs markingCommandArgs_0)
        {
            MarkingCommandArgs = markingCommandArgs_0;
        }

        public static MarkingCommand CreateInstance(MarkingOptions markingOptions_0, MarkingCommandArgs markingCommandArgs_0)
        {
            MarkingCommand result = null;
            if (markingCommandArgs_0.IsCAD)
            {
                switch (markingOptions_0)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        result = new CadMarkDrillingCommand(markingCommandArgs_0);
                        break;
                    case MarkingOptions.PierceDrillingPoint:
                        result = new CadPierceDrillingCommand(markingCommandArgs_0);
                        break;
                    case MarkingOptions.MarkCirclePoint:
                        result = new CadMarkCirclePointCommand(markingCommandArgs_0);
                        break;
                    case MarkingOptions.MarkCenterCross:
                        result = new CadMarkCenterCrossPointCommand(markingCommandArgs_0);
                        break;
                }
            }
            else
            {
                switch (markingOptions_0)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        result = new MarkDrillingCommand(markingCommandArgs_0);
                        break;
                    case MarkingOptions.PierceDrillingPoint:
                        result = new PierceDrillingCommand(markingCommandArgs_0);
                        break;
                    case MarkingOptions.MarkCirclePoint:
                        result = new MarkCirclePointCommand(markingCommandArgs_0);
                        break;
                    case MarkingOptions.MarkCenterCross:
                        result = new MarkCenterCrossPointCommand(markingCommandArgs_0);
                        break;
                }
            }
            return result;
        }
    }
}
