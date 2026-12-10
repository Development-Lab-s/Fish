using System;
using UnityEngine;

namespace Works.SUH._Scripts.Rod
{
    public sealed class RodAnimator
    {
        private const float FadeTime = 0.12f;
        private const float SkipFadeTime = 0.03f;

        private static readonly int[] PoseHashes = CreateHashes();

        private readonly Animator _animator;

        public RodAnimator(Animator animator) => _animator = animator;

        public void Play(RodPose pose)
        {
            _animator.speed = 1f;
            _animator.CrossFadeInFixedTime(PoseHashes[(int)pose], FadeTime);
        }

        public void PlayFrom(RodPose pose, float normalizedTime)
        {
            _animator.speed = 1f;
            _animator.CrossFade(PoseHashes[(int)pose], SkipFadeTime, 0, normalizedTime);
        }

        public void Hold(RodPose pose, float normalizedTime)
        {
            _animator.speed = 0f;
            _animator.Play(PoseHashes[(int)pose], 0, normalizedTime);
        }

        public void Resume() => _animator.speed = 1f;

        private static int[] CreateHashes()
        {
            string[] names = Enum.GetNames(typeof(RodPose));
            int[] hashes = new int[names.Length];
            for (int i = 0; i < names.Length; i++)
                hashes[i] = Animator.StringToHash(names[i]);
            return hashes;
        }
    }
}
