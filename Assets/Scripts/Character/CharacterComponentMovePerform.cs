using Aremoreno.Enums.Animation;
using Aremoreno.Enums.Battle;
using Aremoreno.Enums.Move;

public class CharacterComponentMovePerform
{
    private CharacterEntityBattle entity;
    private float rangeMeleeSqr;
    private Move move;

    public CharacterComponentMovePerform(CharacterEntityBattle entity) 
    {
        this.entity = entity;
        rangeMeleeSqr = entity.Character.CharacterComponentConfig.Config.RangeMelee * entity.Character.CharacterComponentConfig.Config.RangeMelee;
    }

    public bool IsMeleeRange => (entity.CharacterComponentTarget.TargetEntity.transform.position - entity.transform.position).sqrMagnitude < rangeMeleeSqr;

    public void PerformMoveNormal()
    {
        if (IsMeleeRange)
            move = entity.Character.CharacterComponentMove.MoveMelee;
        else 
            move = entity.Character.CharacterComponentMove.MoveRange;

        PerformMove(move);
    }

    public void PerformMoveSpecialAI()
    {
        if (IsMeleeRange)
            move = entity.CharacterComponentAIDecisionMove.GetSpecialMoveMeleeSecuencial();
        else 
            move = entity.CharacterComponentAIDecisionMove.GetSpecialMoveRangeSecuencial();

        PerformMove(move, false);
    }

    public void PerformMove(Move move, bool isUpdateMpEnabled = true)
    {
        if (entity.CharacterComponentTarget.HasTarget)
            entity.CharacterComponentModel.RotateInstant(entity.CharacterComponentTarget.GetDirectionToTarget());

        HandleMoveSpecial(move, isUpdateMpEnabled);

        entity.CharacterComponentStateLock.StartStateLock(move.MoveComponentFrame.FrameRecovery);
        HandleMoveAnimation(move);
        BattleManager.Instance.Battle.BattleComponentBullet.AddBullet(entity, move);
        // play sfx
    }

    private void HandleMoveSpecial(Move move, bool isUpdateMpEnabled) 
    {
        if (move.MoveComponentAttributes.MoveCommandType != MoveCommandType.Special) return;
        BattleManager.Instance.Battle.BattleComponentCutsceneBattle.PlayCutsceneMove(move);
        if (!isUpdateMpEnabled) return;
        entity.Character.CharacterComponentStatsMp.ModifyMpWithClamp(-move.MoveComponentAttributes.Cost);
        UIEvents.RaiseCharacterMpDecreased(entity);
    }

    private void HandleMoveAnimation(Move move)
    {
        if (move.MoveComponentAttributes.MoveCategory == MoveCategory.Melee)
            entity.CharacterComponentAnimationController.Play(CharacterAnimationBattleState.Melee, true);
        else
            entity.CharacterComponentAnimationController.Play(CharacterAnimationBattleState.Range, true);
    }
}
