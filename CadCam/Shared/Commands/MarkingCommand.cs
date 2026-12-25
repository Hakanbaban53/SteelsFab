using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAD.Commands;
namespace SteelsFab.CadCam.Shared.Commands
{
    internal abstract class MarkingCommand(MarkingCommandArgs markingCommandArgs0) : BaseCommand
    {
        protected MarkingCommandArgs MarkingCommandArgs { get; set; } = markingCommandArgs0;

        public static MarkingCommand? CreateInstance(MarkingOptions markingOptions0, MarkingCommandArgs markingCommandArgs0)
        {
            MarkingCommand? result = null;
            System.ArgumentNullException.ThrowIfNull(markingCommandArgs0);
            if (markingCommandArgs0.IsCAD)
            {
                switch (markingOptions0)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        result = new CadDrillingCommand(markingCommandArgs0, CommonEnums.EOperationMode.Marking);
                        break;
                    case MarkingOptions.PierceDrillingPoint:
                        result = new CadDrillingCommand(markingCommandArgs0, CommonEnums.EOperationMode.OpenShape);
                        break;
                    case MarkingOptions.MarkCirclePoint:
                        result = new CadMarkCirclePointCommand(markingCommandArgs0);
                        break;
                    case MarkingOptions.MarkCenterCross:
                        result = new CadMarkCenterCrossPointCommand(markingCommandArgs0);
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (markingOptions0)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        result = new MarkDrillingCommand(markingCommandArgs0);
                        break;
                    case MarkingOptions.PierceDrillingPoint:
                        result = new PierceDrillingCommand(markingCommandArgs0);
                        break;
                    case MarkingOptions.MarkCirclePoint:
                        result = new MarkCirclePointCommand(markingCommandArgs0);
                        break;
                    case MarkingOptions.MarkCenterCross:
                        result = new MarkCenterCrossPointCommand(markingCommandArgs0);
                        break;
                    default:
                        break;
                }
            }
            return result;
        }
    }
}
