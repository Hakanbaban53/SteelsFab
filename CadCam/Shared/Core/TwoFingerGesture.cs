using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class TwoFingerGesture
    {
        private readonly Dictionary<IPointer, Point> contacts = [];

        internal bool IsClaimed { get; private set; }

        internal void Press(Control surface, PointerPressedEventArgs args)
        {
            contacts[args.Pointer] = args.GetPosition(surface);
            IsClaimed |= contacts.Count >= 2;
            args.Pointer.Capture(surface);
        }

        internal bool Move(Control surface, PointerEventArgs args, Action<Point, Point, double> transform)
        {
            if (!contacts.ContainsKey(args.Pointer))
            {
                return false;
            }

            (Point Center, double Distance) = Pair();
            contacts[args.Pointer] = args.GetPosition(surface);
            if (Distance >= 1 && Pair() is { Distance: >= 1 } current)
            {
                transform(Center, current.Center, current.Distance / Distance);
            }

            return IsClaimed;
        }

        /// <summary>A finger that stays down keeps belonging to the gesture until the last one is lifted.</summary>
        internal void Release(IPointer pointer)
        {
            _ = contacts.Remove(pointer);
            if (contacts.Count == 0)
            {
                IsClaimed = false;
            }
        }

        internal void Cancel()
        {
            contacts.Clear();
            IsClaimed = false;
        }

        private (Point Center, double Distance) Pair()
        {
            if (contacts.Count != 2)
            {
                return default;
            }

            using Dictionary<IPointer, Point>.ValueCollection.Enumerator points = contacts.Values.GetEnumerator();
            _ = points.MoveNext();
            Point first = points.Current;
            _ = points.MoveNext();
            Point span = points.Current - first;
            return (first + (span / 2), Math.Sqrt((span.X * span.X) + (span.Y * span.Y)));
        }
    }
}
