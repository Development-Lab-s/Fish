using System;
using System.Collections.Generic;

namespace Works.RYU.Script.MiniGame.Board
{
    public enum BandColor { Red, Green, Yellow, Gray }

    public enum ReelDirection { Clockwise, CounterClockwise }

    [Serializable]
    public struct BandSpec
    {
        public BandColor color;
        public float length;
    }

    public class ReelBand
    {
        public BandColor Color;
        public float Head;     
        public float Length;   
        public float Min, Max; 
        public bool Used;     

        public bool Covers(float pos) => pos >= Min && pos <= Max;
    }

    public class ReferencePoint
    {
        public float Position;
        public float Home;
        public float Velocity;
    }

    public class ReelLane
    {
        public readonly ReelDirection Direction;
        public readonly float Start;
        public readonly float End;
        public readonly List<ReelBand> Bands = new();
        public int NextSpec;

        public ReelLane(ReelDirection direction, float start, float end)
        {
            Direction = direction;
            Start = start;
            End = end;
        }

        public int Sign => Direction == ReelDirection.Clockwise ? -1 : 1;

        public void UpdateBounds(ReelBand band, float lengthScale)
        {
            float tail = band.Head - Sign * band.Length * lengthScale;
            band.Min = Math.Min(band.Head, tail);
            band.Max = Math.Max(band.Head, tail);
        }

        public ReelBand BandAt(float pos, bool loop)
        {
            foreach (ReelBand band in Bands)
            {
                if (band.Covers(pos)) return band;
                if (loop && (band.Covers(pos + 1f) || band.Covers(pos - 1f))) return band;
            }
            return null;
        }
    }

    public class ReelBoard
    {
        public readonly List<ReelLane> Lanes = new();
        public readonly List<ReferencePoint> References = new();
        public readonly IReadOnlyList<BandSpec> Pattern;
        public float Time;
        public float LengthScale = 1f;
        public float ViewOffset;   
        public bool Loop;        

        public float FlowSpeedMultiplier { get; }

        public ReelBoard(IReadOnlyList<BandSpec> pattern, float flowSpeedMultiplier = 1f)
        {
            Pattern = pattern;
            FlowSpeedMultiplier = flowSpeedMultiplier;
        }

        public ReelBand AnyBandAt(float pos)
        {
            foreach (ReelLane lane in Lanes)
            {
                ReelBand band = lane.BandAt(pos, Loop);
                if (band != null) return band;
            }
            return null;
        }
    }
}
