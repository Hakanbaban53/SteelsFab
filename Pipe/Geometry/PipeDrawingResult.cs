using System.Diagnostics.CodeAnalysis;

namespace SteelsFab.Pipe.Geometry
{
    internal sealed class PipeDrawingResult
    {
        internal PipeDrawingResult(PipeDevelopment[] drawings, PipePreviewPart[] model, string? detail = null)
        {
            Drawings = drawings;
            Model = model;
            Detail = detail;
        }

        internal PipeDrawingResult(int errorField, string error)
        {
            ErrorField = errorField;
            Error = error;
        }

        internal PipeDevelopment[]? Drawings { get; }
        internal PipePreviewPart[]? Model { get; }
        internal string? Detail { get; }
        internal int ErrorField { get; }
        internal string? Error { get; }

        [MemberNotNullWhen(true, nameof(Drawings), nameof(Model))]
        [MemberNotNullWhen(false, nameof(Error))]
        internal bool Succeeded => Error is null;
    }
}
