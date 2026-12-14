using UnityEngine;

namespace TheyCantSeeUs
{
    /// <summary>
    /// Centralized tags, scene names, and pre-hashed Animator identifiers
    /// to avoid per-frame string allocations and typo-prone literals.
    /// </summary>
    public static class GameConstants
    {
        public static class Tags
        {
            public const string Player = "Player";
            public const string AntToJoin = "AntToJoin";
            public const string PowerUp = "PowerUp";
            public const string Obstacle = "Obstacle";
            public const string Pushable = "Pushable";
        }

        public static class Scenes
        {
            public const string Start = "Start";
            public const string Game = "Game";
            public const string FinalScene = "FinalScene";
        }

        public static class AnimatorParams
        {
            public static readonly int Walking = Animator.StringToHash("walking");
            public static readonly int Pushing = Animator.StringToHash("pushing");
            public static readonly int Death = Animator.StringToHash("death");
            public static readonly int Stomp = Animator.StringToHash("stomp");
            public static readonly int Lower = Animator.StringToHash("lower");
            public static readonly int Shadow = Animator.StringToHash("shadow");
            public static readonly int IsShadow = Animator.StringToHash("isShadow");
            public static readonly int FadeIn = Animator.StringToHash("FadeIn");
        }

        public static class AnimatorStates
        {
            public static readonly int AntPushing = Animator.StringToHash("formiga_Empurrando");
            public static readonly int AntIdle = Animator.StringToHash("formiga_Idle");
            public static readonly int AntWalk = Animator.StringToHash("formiga_Walk");
        }
    }
}
