using UnityEngine;
using Aremoreno.Enums.Character;
using Aremoreno.Enums.Move;

public class CharacterComponentColliderCharge : MonoBehaviour
{
    public CharacterEntityBattle CharacterEntityBattle;
    [SerializeField] private BattleConfig battleConfig;
    [SerializeField] private CharacterConfig characterConfig;

    private void OnCollisionEnter(Collision other) 
    {
        HandleCollision(other);
    }

    private void OnCollisionStay(Collision other) 
    {
        HandleCollision(other);
    }

    private void HandleCollision(Collision other) 
    {
        if (!CharacterEntityBattle.CharacterComponentCharge.IsCharging) return;
        string tag = other.gameObject.tag;
        if (tag == battleConfig.TagCharacter)
            HandleCollisionCharacter(other);
        else if (tag == battleConfig.TagBarrier)
            HandleCollisionBarrier(other);
        else if (tag == battleConfig.TagProtectObstacle)
            HandleCollisionProtectObstacle(other);
        else if (tag == battleConfig.TagCapturePortal)
            HandleCollisionCapturePortal(other);
    }

    private void HandleCollisionCharacter(Collision other) 
    {
        CharacterEntityBattle.CharacterComponentCharge.SetIsCharging(false);
        CharacterEntityBattle.CharacterComponentStateLock.StartStateLock(characterConfig.ChargeFrameRecovery);
        CharacterEntityBattle character = other.gameObject.GetComponent<CharacterComponentColliderCharge>().CharacterEntityBattle;
        // if (CharacterEntityBattle.Character.CharacterComponentSide.IsSameTeam(character.Character)) return;
        // if (character.CharacterComponentAIBehaviour.AIBehaviour == AIBehaviour.Weak) return;
        // insta kill version -> character.Character.CharacterComponentStats.ModifyStatsBattleWithClamp(Stat.Hp, -(character.Character.CharacterComponentStats.StatsBattle.Get(Stat.Hp) + 10));
        BattleManager.Instance.Battle.BattleComponentDamageCalculator.ApplyDamage(
            character,
            character.Character.CharacterComponentElement.ListElement[0],
            MoveCategory.Melee,
            characterConfig.ChargeBaseDamage
        );
        UIEvents.RaiseCharacterHpDecreased(character);
    }

    private void HandleCollisionBarrier(Collision other)
    {
        CharacterEntityBattle.CharacterComponentCharge.SetIsCharging(false);
        other.gameObject.GetComponent<BarrierComponentColliderBreak>().Break();
        CharacterEntityBattle.Character.CharacterComponentStatusEffectVolatile.ApplyStatus(StatusEffectVolatile.Stunned);
    }

    private void HandleCollisionProtectObstacle(Collision other)
    {
        CharacterEntityBattle.CharacterComponentCharge.SetIsCharging(false);
        other.gameObject.GetComponent<ProtectObstacleComponentColliderBreak>().Break();
        CharacterEntityBattle.Character.CharacterComponentStatusEffectVolatile.ApplyStatus(StatusEffectVolatile.Stunned);
    }

    private void HandleCollisionCapturePortal(Collision other)
    {
        CharacterEntityBattle.CharacterComponentCharge.SetIsCharging(false);
        // insta kill
        CharacterEntityBattle.Character.CharacterComponentStats.ModifyStatsBattleWithClamp(Stat.Hp, -(CharacterEntityBattle.Character.CharacterComponentStats.StatsBattle.Get(Stat.Hp) + 10));
        UIEvents.RaiseCharacterHpDecreased(CharacterEntityBattle);

        other.gameObject.GetComponent<CapturePortalComponentColliderCapture>().Capture(CharacterEntityBattle);
    }
}

/*
        CustomLog.Error(
            $"[CharacterComponentColliderCharge] [OnCollisionEnter] " +
            $"--- This data --- " +
            $"CharacterId: {CharacterEntityBattle.Character.CharacterComponentAttributes.CharacterId}, " +
            $"IsCharging: {CharacterEntityBattle.CharacterComponentCharge.IsCharging}. " +
            $"--- Other data --- " +
            $"name: {other.gameObject.name}, " +
            $"tag: {other.gameObject.tag}, " +
            $"is equal TagCharacter: {other.gameObject.tag == battleConfig.TagCharacter}, " +
            $"is equal TagBarrier: {other.gameObject.tag == battleConfig.TagBarrier}, " +
            $"is equal TagProtectObstacle: {other.gameObject.tag == battleConfig.TagProtectObstacle}, "
        );
*/
