using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAD.Commands;
namespace SteelsFab.CadCam.Shared.Commands
{
    internal abstract class MarkingCommand(MarkingCommandArgs markingCommandArgs) : BaseCommand
    {
        protected MarkingCommandArgs MarkingCommandArgs { get; set; } = markingCommandArgs;

        public static MarkingCommand? CreateInstance(MarkingOptions markingOptions, MarkingCommandArgs markingCommandArgs)
        {
            MarkingCommand? result = null;
            System.ArgumentNullException.ThrowIfNull(markingCommandArgs);
            if (markingCommandArgs.IsCAD)
            {
                switch (markingOptions)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        result = new CadDrillingCommand(markingCommandArgs, CommonEnums.EOperationMode.Marking);
                        break;
                    case MarkingOptions.PierceDrillingPoint:
                        result = new CadDrillingCommand(markingCommandArgs, CommonEnums.EOperationMode.OpenShape);
                        break;
                    case MarkingOptions.MarkCirclePoint:
                        result = new CadMarkCirclePointCommand(markingCommandArgs);
                        break;
                    case MarkingOptions.MarkCenterCross:
                        result = new CadMarkCenterCrossPointCommand(markingCommandArgs);
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (markingOptions)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        result = new DrillingCommand(markingCommandArgs, CommonEnums.EOperationMode.Marking);
                        break;
                    case MarkingOptions.PierceDrillingPoint:
                        result = new DrillingCommand(markingCommandArgs, CommonEnums.EOperationMode.OpenShape);
                        break;
                    case MarkingOptions.MarkCirclePoint:
                        result = new MarkCirclePointCommand(markingCommandArgs);
                        break;
                    case MarkingOptions.MarkCenterCross:
                        result = new MarkCenterCrossPointCommand(markingCommandArgs);
                        break;
                    default:
                        break;
                }
            }
            return result;
        }
    }
}
