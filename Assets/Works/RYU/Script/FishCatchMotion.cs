using System.Collections.Generic;
using UnityEngine;

namespace Works.RYU.Script
{
    internal sealed class FishCatchMotion
    {
        public const float Duration = 2.1f;

        private static readonly AnimationCurve Tail = Curve(
            (0f, 0f), (.095f, 0f), (.154f, .60f), (.236f, -.99f), (.320f, 1.06f),
            (.403f, -.90f), (.491f, .75f), (.581f, -.52f), (.674f, .28f), (.77f, 0f),
            (.89f, 0f), (.945f, -.36f), (1.031f, .80f), (1.122f, -.73f),
            (1.216f, .49f), (1.325f, -.23f), (1.43f, 0f), (1.54f, 0f),
            (1.61f, .19f), (1.70f, -.34f), (1.79f, .23f), (1.88f, -.12f), (1.97f, 0f));

        private static readonly AnimationCurve Body = Curve(
            (0f, 0f), (.185f, 0f), (.301f, .75f), (.432f, -.65f), (.553f, .34f),
            (.75f, 0f), (.96f, 0f), (1.082f, .55f), (1.229f, -.36f), (1.43f, 0f),
            (1.67f, 0f), (1.80f, .15f), (2.04f, 0f));

        private static readonly AnimationCurve Lift = Curve(
            (0f, 0f), (.18f, 0f), (.22f, -.014f), (.321f, .047f), (.455f, -.019f),
            (.558f, .019f), (.70f, 0f), (.94f, 0f), (1.083f, .029f), (1.24f, -.014f), (1.41f, 0f));

        private static readonly float[] TailYaw = { 16.5f, 22.5f, 18.5f, 12f, 6f };
        private static readonly float[] TailPitch = { 11.5f, 16.5f, 10.5f, 8f, 4f };
        private static readonly float[] RayWing = { 15f, 17f, 14f, 10f, 6f, 3f };
        private static readonly float[] TurtleFront = { 23f, 17f, 9f };
        private static readonly float[] TurtleBack = { 13f };

        private readonly Transform _fish;
        private readonly Quaternion _restRotation;
        private readonly Vector3 _restPosition;
        private readonly Vector3 _pivotOffset;
        private readonly float _size;
        private readonly float _bodyStrength;
        private readonly List<Joint> _joints = new();

        public FishCatchMotion(Transform fish, string fishId, Vector3 center, float size)
        {
            _fish = fish;
            _restRotation = fish.localRotation;
            _restPosition = fish.localPosition;
            _size = size / Mathf.Max(.001f, Mathf.Abs(fish.parent.lossyScale.y));
            _pivotOffset = Vector3.Scale(center, fish.localScale) + Vector3.forward * (_size * .14f);

            FishShape shape = GetShape(fishId);
            _bodyStrength = shape == FishShape.Fish ? 1f : .76f;
            var bones = CollectBones(fish);
            AddSpine(bones, shape);
            if (shape == FishShape.Ray)
            {
                AddFlipper(bones, "Bone013", RayWing, -1f, 0f);
                AddFlipper(bones, "Bone019", RayWing, 1f, .032f);
            }
            else if (shape == FishShape.Turtle)
            {
                AddFlipper(bones, "front left 1", TurtleFront, -1f, 0f);
                AddFlipper(bones, "front right 1", TurtleFront, 1f, .035f);
                AddFlipper(bones, "left back flipper", TurtleBack, -1f, .052f);
                AddFlipper(bones, "right back flipper", TurtleBack, 1f, .068f);
            }
        }

        public static Quaternion PreviewRotation(string fishId)
        {
            return GetShape(fishId) switch
            {
                FishShape.Ray => Quaternion.AngleAxis(-39f, Vector3.right) * Quaternion.AngleAxis(55f, Vector3.up),
                FishShape.Turtle => Quaternion.AngleAxis(-22f, Vector3.right) * Quaternion.AngleAxis(68f, Vector3.up),
                _ => Quaternion.Euler(0f, 90f, 0f)
            };
        }

        public void Apply(float time)
        {
            float recoil = Body.Evaluate(time) * _bodyStrength;
            Quaternion rotation = _restRotation * Quaternion.Euler(-17.5f * recoil, 8.5f * recoil, 24f * recoil);
            Vector3 lift = Vector3.up * (_size * (.033f * recoil + _bodyStrength * Lift.Evaluate(time)));
            _fish.localRotation = rotation;
            _fish.localPosition = _restPosition + _restRotation * _pivotOffset - rotation * _pivotOffset + lift;

            foreach (Joint joint in _joints)
                joint.Apply(time);
        }

        private void AddSpine(HashSet<Transform> bones, FishShape shape)
        {
            // The imported meshes face +Z. Following the rearmost weighted bone back to the
            // root selects the spine without including jaw and pectoral fin branches.
            Transform tip = null;
            float tipZ = float.PositiveInfinity;
            foreach (Transform bone in bones)
            {
                float z = _fish.InverseTransformPoint(bone.position).z;
                if (z >= tipZ) continue;
                tip = bone;
                tipZ = z;
            }

            var spine = new List<Transform>();
            for (Transform bone = tip; bone != null && bone != _fish; bone = bone.parent)
            {
                if (bones.Contains(bone)) spine.Add(bone);
            }
            if (spine.Count < 2) return;
            spine.Reverse();

            float firstZ = _fish.InverseTransformPoint(spine[0].position).z;
            float tailStart = (firstZ + tipZ) * .5f;
            int tailIndex = 1;
            while (tailIndex < spine.Count - 1 && _fish.InverseTransformPoint(spine[tailIndex].position).z > tailStart)
                tailIndex++;

            for (int i = 1; i < tailIndex; i++)
            {
                float angle = 4.3f * (i - 1) / Mathf.Max(1, tailIndex - 2);
                _joints.Add(new Joint(spine[i], _fish, Body, Vector3.up, angle * _bodyStrength, 0f, .018f));
            }

            float strength = shape switch
            {
                FishShape.Ray => .45f,
                FishShape.Turtle => .22f,
                FishShape.Shark => .84f,
                _ => 1f
            };
            int count = spine.Count - tailIndex;
            strength *= Mathf.Min(1.4f, TailYaw.Length / (float)count);
            for (int i = 0; i < count; i++)
            {
                float progress = i / (float)Mathf.Max(1, count - 1);
                _joints.Add(new Joint(spine[tailIndex + i], _fish, Tail, Vector3.up,
                    Sample(TailYaw, progress) * strength, Sample(TailPitch, progress) * strength, .047f * progress));
            }
        }

        private void AddFlipper(HashSet<Transform> bones, string firstBone, float[] angles, float side, float delay)
        {
            Transform bone = null;
            foreach (Transform candidate in bones)
            {
                if (candidate.name != firstBone) continue;
                bone = candidate;
                break;
            }

            for (int i = 0; i < angles.Length && bone != null && bones.Contains(bone); i++)
            {
                _joints.Add(new Joint(bone, _fish, Tail, Vector3.forward, side * angles[i], 0f, delay + .014f * i));
                bone = bone.childCount > 0 ? bone.GetChild(0) : null;
            }
        }

        private static HashSet<Transform> CollectBones(Transform fish)
        {
            var bones = new HashSet<Transform>();
            foreach (var skin in fish.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                foreach (Transform bone in skin.bones)
                {
                    if (bone != null && bone != fish) bones.Add(bone);
                }
            }
            return bones;
        }

        private static float Sample(float[] values, float progress)
        {
            float index = progress * (values.Length - 1);
            int first = Mathf.Min(Mathf.FloorToInt(index), values.Length - 2);
            return Mathf.Lerp(values[first], values[first + 1], index - first);
        }

        private static AnimationCurve Curve(params (float time, float value)[] points)
        {
            var keys = new Keyframe[points.Length];
            for (int i = 0; i < points.Length; i++)
                keys[i] = new Keyframe(points[i].time, points[i].value);
            return new AnimationCurve(keys);
        }

        private static FishShape GetShape(string fishId) => fishId switch
        {
            "eagle_ray" or "manta_ray" => FishShape.Ray,
            "green_turtle" or "olive_ridley" => FishShape.Turtle,
            "mako_shark" or "tiger_shark" or "whale_shark" => FishShape.Shark,
            _ => FishShape.Fish
        };

        private enum FishShape
        {
            Fish, Shark, Ray, Turtle
        }

        private readonly struct Joint
        {
            private readonly Transform _bone;
            private readonly Quaternion _rest;
            private readonly Vector3 _axis;
            private readonly Vector3 _pitchAxis;
            private readonly AnimationCurve _curve;
            private readonly float _angle;
            private readonly float _pitch;
            private readonly float _delay;

            public Joint(Transform bone, Transform fish, AnimationCurve curve, Vector3 axis, float angle, float pitch, float delay)
            {
                _bone = bone;
                _rest = bone.localRotation;
                _axis = bone.InverseTransformDirection(fish.TransformDirection(axis));
                _pitchAxis = bone.InverseTransformDirection(fish.right);
                _curve = curve;
                _angle = angle;
                _pitch = pitch;
                _delay = delay;
            }

            public void Apply(float time)
            {
                float step = time - _delay;
                _bone.localRotation = _rest
                    * Quaternion.AngleAxis(_angle * _curve.Evaluate(step), _axis)
                    * Quaternion.AngleAxis(_pitch * _curve.Evaluate(step - .025f), _pitchAxis);
            }
        }
    }
}
