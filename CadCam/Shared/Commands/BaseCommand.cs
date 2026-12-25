using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Input;
using SteelsFab.CadCam.CAM.Nesting;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal abstract class BaseCommand : ICommand
    {
        private bool bool_0;

        private bool bool_1 = true;
        [CompilerGenerated]
        // Assigned by the canvas before the command runs.
        private CommonCanvas wpfcommonCanvas_0 = null!;

        [CompilerGenerated]
        private CommandEnums.CommandStatus commandStatus_0;

        [CompilerGenerated]
        private CommandEnums.CommandStatusExtended commandStatusExtended_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        private LineTool? GuideLineState
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public virtual bool CanCompleteExecution
        {
            get => bool_0; set => bool_0 = value;
        }

        public virtual bool CanCancelExecution
        {
            get => bool_1; set => bool_1 = value;
        }

        public virtual CommonCanvas CurrentCanvas
        {
            [CompilerGenerated]
            get => wpfcommonCanvas_0; [CompilerGenerated]
            set => wpfcommonCanvas_0 = value;
        }

        public virtual CommandEnums.CommandStatus CurrentOperationStatus
        {
            [CompilerGenerated]
            get => commandStatus_0; [CompilerGenerated]
            set => commandStatus_0 = value;
        }

        public virtual CommandEnums.CommandStatusExtended CurrentCommandStatusExtended
        {
            [CompilerGenerated]
            get => commandStatusExtended_0; [CompilerGenerated]
            set => commandStatusExtended_0 = value;
        }

        public virtual UnitPoint MousePoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        public bool CaptureSnapPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        protected LineTool? GuideLine
        {
            get => GuideLineState; private set => GuideLineState = value;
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

        protected Avalonia.Controls.Window? GetParentWindow()
        {
            return CurrentCanvas?.GetOwnerWindow();
        }

        public virtual void ShowCommandStatus()
        {
        }

        public virtual void ShowCommandStatus(CommandEnums.CommandStatusExtended commandStatusExtended1)
        {
            CurrentCommandStatusExtended = commandStatusExtended1;
            ShowCommandStatus();
        }

        /// <summary>Shows the status bar text of the current step, under the title if there is one.</summary>
        protected void ShowStepStatus(string? titleKey, params (CommandEnums.CommandStatusExtended Step, string Key)[] steps)
        {
            string title = titleKey == null ? string.Empty : CurrentCanvas.GetStatusBarMessage(titleKey);
            string message = string.Empty;
            foreach ((CommandEnums.CommandStatusExtended step, string key) in steps)
            {
                if (step == CurrentCommandStatusExtended)
                {
                    message = CurrentCanvas.GetStatusBarMessage(key);
                }
            }
            CurrentCanvas.SetStatusBarMessage(title, message);
        }

        protected static void IsCancellationRequested(NestingTaskContext nestingTaskContext0)
        {
            if (nestingTaskContext0 != null && nestingTaskContext0.CancellationToken.IsCancellationRequested && (nestingTaskContext0.NestingTask ?? throw new UnreachableException("NestingTask has no value.")).Status != TaskStatus.Canceled)
            {
                nestingTaskContext0.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        protected void CreateGuideLine(UnitPoint unitPoint1)
        {
            CreateGuideLine(unitPoint1, unitPoint1);
        }

        protected void CreateGuideLine(UnitPoint unitPoint1, UnitPoint unitPoint2)
        {
            if (!unitPoint1.IsNullOrEmpty() && !unitPoint2.IsNullOrEmpty())
            {
                GuideLine = GuideLineTool.GetGuideLine(new LineParameter(unitPoint1, unitPoint2));
                if (GuideLine != null)
                {
                    GuideLine.IsSelected = false;
                    GuideLine.Id = IDrawObject.GenerateNewID(CommonConstants.GuideObject);
                    CurrentCanvas.DataModel.TemporaryLayer.AddGuideObject(GuideLine);
                }
            }
        }

        protected void UpdateGuideLine(bool bool3, UnitPoint unitPoint1)
        {
            if (!unitPoint1.IsNullOrEmpty() && GuideLine != null)
            {
                if (bool3)
                {
                    GuideLine.LineParam.StartPoint = unitPoint1;
                }
                else
                {
                    GuideLine.LineParam.EndPoint = unitPoint1;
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
