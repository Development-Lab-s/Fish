using System;
using System.Collections.Generic;

namespace Works.RYU.Script.MiniGame.Board
{
    public enum BandColor { Red, Green, Yellow, Gray }

    // 위치 0 = 무지개 왼쪽 끝, 1 = 오른쪽 끝. 왼→오 흐름 = 시계방향.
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
        public float Head;     // 진행 방향 앞쪽 끝
        public float Length;   // 기본 길이 (고무줄 배율 적용 전)
        public float Min, Max; // 실제 차지 구간 (흐름 전략이 매 프레임 갱신)
        public bool Used;      // 노랑 보너스 1회 사용 여부

        public bool Covers(float pos) => pos >= Min && pos <= Max;
    }

    public class ReferencePoint
    {
        public float Position;
        public float Home;
        public float Velocity;
    }

    // 한 방향으로 흐르는 띠 줄. Direction = 맞춰야 하는 회전 방향.
    // 규칙: 띠가 오는 쪽으로 돌린다 (오른쪽에서 오면 시계, 왼쪽에서 오면 반시계) → 띠의 움직임과 반대.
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

        // 띠가 움직이는 방향 (+ = 위치 0→1, 왼쪽→오른쪽). 시계로 돌려야 하는 줄의 띠는 오른쪽에서 왼쪽으로 온다.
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

    // 무지개 위의 모든 상태. 판정과 화면이 둘 다 이것만 읽는다.
    public class ReelBoard
    {
        public readonly List<ReelLane> Lanes = new();
        public readonly List<ReferencePoint> References = new();
        public readonly IReadOnlyList<BandSpec> Pattern;
        public float Time;
        public float LengthScale = 1f;
        public float ViewOffset;   // 무지개 자체 회전 각도 (역전)
        public bool Loop;          // 보름달: 원형으로 이어짐

        public ReelBoard(IReadOnlyList<BandSpec> pattern) => Pattern = pattern;

        public ReelLane LaneFor(ReelDirection dir) => Lanes.Find(l => l.Direction == dir);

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
