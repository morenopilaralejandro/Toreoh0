using UnityEngine;
using Aremoreno.Enums.Animation;

public class CharacterComponentControllerTouchBattle : CharacterComponentControllerTouch
{
    [SerializeField] private CharacterEntityBattle entity;
    public bool IsControlled;
    private Move move;

    public void Initialize()
    {
        // if (! is controlled) this.SetActive(false)
    }

    public override void LateUpdateInternal()
    {
        if (BattleManager.Instance.Battle.BattleComponentPause.IsPausedBattle) return;
        base.LateUpdateInternal();
        LateUpdateAnimation();
    }

    private void LateUpdateAnimation() 
    {
        if (entity.CharacterComponentStateLock.IsStateLocked) return;
        if (IsMoving())
            entity.CharacterComponentAnimationController.Play(CharacterAnimationBattleState.Run);
        else
            entity.CharacterComponentAnimationController.Play(CharacterAnimationBattleState.Idle);
    }

    public void SetIsControlled(bool isControlled) => IsControlled = isControlled;

    protected override bool CanMove() => entity.CanMove && !BattleManager.Instance.Battle.BattleComponentPause.IsPausedBattle;
    protected override bool CanAct() => entity.CanAct && !BattleManager.Instance.Battle.BattleComponentPause.IsPausedBattle;

    //protected override float GetSpeedMovement() => entity.Character.CharacterComponentSpeed.SpeedMovement;
    protected override float GetSpeedMovement() => entity.Character.CharacterComponentSpeed.SpeedMovement;
    protected override float GetSpeedRotation() => entity.CharacterComponentModel.SpeedRotation;
    protected override float GetAcceleration() => entity.CharacterComponentRigidbody.Acceleration;

    protected override void ExecuteActionTap()
    {
        entity.CharacterComponentMovePerform.PerformMoveNormal();
        CustomLog.Error($"[CharacterControllerComponentTouchBattle] ExecuteActionTap");
    }

    protected override void ExecuteActionSwipeUp()
    {
        // CustomLog.Error($"[CharacterControllerComponentTouchBattle] ExecuteActionSwipeUp");
        // if (!CanAct()) return;
        // ExecuteActionSwipeDown();
    }

    protected override void ExecuteActionSwipeDown()
    {
        if (BattleManager.Instance.Battle.BattleComponentPause.IsPausedBattle) return;
        CustomLog.Error($"[CharacterControllerComponentTouchBattle] ExecuteActionSwipeDown");
        UIEvents.RaiseMenuBattleCommandOpenRequested();
    }

    protected override void ExecuteActionSwipeLeft()
    {
        // CustomLog.Error($"[CharacterControllerComponentTouchBattle] ExecuteActionSwipeLeft");
        // if (!CanAct()) return;
        // ExecuteActionSwipeDown();
    }

    protected override void ExecuteActionSwipeRight()
    {
        // CustomLog.Error($"[CharacterControllerComponentTouchBattle] ExecuteActionSwipeRight");
        // if (!CanAct()) return;
        // ExecuteActionSwipeDown();
    }
}
