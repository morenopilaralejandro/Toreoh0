namespace Aremoreno.Enums.Animation
{
    public enum CharacterAnimationEntryDirection 
    {
        FourDirections,
        DownOnly
    }

    public enum AnimationPriority 
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public enum CharacterAnimationBattleState
    {
        Idle = 0,
        Melee = 1,
        Range = 2,
        Bait = 3,
        Charge = 4,
        Essence = 5,
        Run = 6,
        Stun = 7,
        Wing = 8
    }

    public enum CharacterDirection
    {
        Down = 0,
        Up = 1,
        Left = 2,
        Right = 3
    }

    public enum AnimationFacingMode 
    {
        Transform,
        Formation,
        ActionOverride,
        DownOnly
    }
}
