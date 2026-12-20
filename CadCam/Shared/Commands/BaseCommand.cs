using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Input;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public abstract class BaseCommand : ICommand
    {
        private bool bool_0;

        private bool bool_1 = true;

        [CompilerGenerated]
        private LineTool lineTool_0;

        [CompilerGenerated]
        private CommonCanvas wpfcommonCanvas_0;

        [CompilerGenerated]
        private CommandEnums.CommandStatus commandStatus_0;

        [CompilerGenerated]
        private CommandEnums.CommandStatusExtended commandStatusExtended_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private bool bool_2;

        private LineTool _GuideLine
        {
            [CompilerGenerated]
            get
            {
                return lineTool_0;
            }
            [CompilerGenerated]
            set
            {
                lineTool_0 = value;
            }
        }

        public virtual bool CanCompleteExecution
        {
            get
            {
                return bool_0;
            }
            set
            {
                bool_0 = value;
            }
        }

        public virtual bool CanCancelExecution
        {
            get
            {
                return bool_1;
            }
            set
            {
                bool_1 = value;
            }
        }

        public virtual CommonCanvas CurrentCanvas
        {
            [CompilerGenerated]
            get
            {
                return wpfcommonCanvas_0;
            }
            [CompilerGenerated]
            set
            {
                wpfcommonCanvas_0 = value;
            }
        }

        public virtual CommandEnums.CommandStatus CurrentOperationStatus
        {
            [CompilerGenerated]
            get
            {
                return commandStatus_0;
            }
            [CompilerGenerated]
            set
            {
                commandStatus_0 = value;
            }
        }

        public virtual CommandEnums.CommandStatusExtended CurrentCommandStatusExtended
        {
            [CompilerGenerated]
            get
            {
                return commandStatusExtended_0;
            }
            [CompilerGenerated]
            set
            {
                commandStatusExtended_0 = value;
            }
        }

        public virtual UnitPoint MousePoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public bool CaptureSnapPoint
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        protected LineTool GuideLine
        {
            get
            {
                return _GuideLine;
            }
            private set
            {
                _GuideLine = value;
            }
        }

        public virtual bool CanExecute()
        {
            return CurrentCanvas != null;
        }

        public virtual void Execute()
        {
        }

        public virtual void Execute(UnitPoint mousePoint)
        {
        }

        public virtual void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
        }

        public virtual void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
        }

        public virtual void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key)
        {
        }

        public virtual void Complete()
        {
        }

        public virtual void Cancel()
        {
        }

        protected Avalonia.Controls.Window GetParentWindow() => CurrentCanvas?.GetOwnerWindow();

        public virtual void ShowCommandStatus()
        {
        }

        public virtual void ShowCommandStatus(CommandEnums.CommandStatusExtended commandStatusExtended_1)
        {
            CurrentCommandStatusExtended = commandStatusExtended_1;
            ShowCommandStatus();
        }

        protected void IsCancellationRequested(NestingTaskContext nestingTaskContext_0)
        {
            if (nestingTaskContext_0 != null && nestingTaskContext_0.CancellationToken.IsCancellationRequested && nestingTaskContext_0.NestingTask.Status != TaskStatus.Canceled)
            {
                nestingTaskContext_0.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        protected void CreateGuideLine(UnitPoint unitPoint_1)
        {
            CreateGuideLine(unitPoint_1, unitPoint_1);
        }

        protected void CreateGuideLine(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            if (!unitPoint_1.IsNullOrEmpty() && !unitPoint_2.IsNullOrEmpty())
            {
                GuideLine = GuideLineTool.GetGuideLine(new LineParameter(unitPoint_1, unitPoint_2));
                if (GuideLine != null)
                {
                    GuideLine.IsSelected = false;
                    GuideLine.Id = IDrawObject.GenerateNewID(CommonConstants.GuideObject);
                    CurrentCanvas.DataModel.TemporaryLayer.AddGuideObject(GuideLine);
                }
            }
        }

        protected void UpdateGuideLine(bool bool_3, UnitPoint unitPoint_1)
        {
            if (!unitPoint_1.IsNullOrEmpty() && GuideLine != null)
            {
                if (bool_3)
                {
                    GuideLine.LineParam.StartPoint = unitPoint_1;
                }
                else
                {
                    GuideLine.LineParam.EndPoint = unitPoint_1;
                }
            }
        }

        protected void DeleteGuideLine()
        {
            if (GuideLine != null)
            {
                CurrentCanvas.DataModel.TemporaryLayer.DeleteGuideObject(GuideLine);
                GuideLine = null;
            }
        }
    }
}
