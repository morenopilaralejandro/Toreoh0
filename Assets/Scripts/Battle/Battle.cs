using UnityEngine;
using Unity.Cinemachine;

public class Battle 
{
    public BattleComponentConfig BattleComponentConfig;
    public BattleComponentAttributes BattleComponentAttributes;
    public BattleComponentField BattleComponentField;
    public BattleComponentTeam BattleComponentTeam;
    public BattleComponentCharacter BattleComponentCharacter;
    public BattleComponentPersistence BattleComponentPersistence;
    public BattleComponentTarget BattleComponentTarget;
    public BattleComponentCamera BattleComponentCamera;
    public BattleComponentBullet BattleComponentBullet;
    public BattleComponentDamageCalculator BattleComponentDamageCalculator;
    public BattleComponentPhase BattleComponentPhase;
    public BattleComponentEnd BattleComponentEnd;
    public BattleComponentWinCondition BattleComponentWinCondition;
    public BattleComponentCutsceneBattle BattleComponentCutsceneBattle;
    public BattleComponentPause BattleComponentPause;
    public BattleComponentMessage BattleComponentMessage;
    public BattleComponentEffect BattleComponentEffect;

    public Battle(
        BattleConfig battleConfig, 
        CinemachineTargetGroup cinemachineTargetGroup,
        BattleComponentIndicatorTarget battleComponentIndicatorTarget,
        Transform tileMapParent,
        Transform parentProtectObstacle,
        Transform parentBarrier,
        Transform parentCharacter,
        ParticleSystem particleSystemEssence,
        ParticleSystem particleSystemCapture)
    {
        BattleComponentConfig = new BattleComponentConfig(battleConfig);
        BattleComponentAttributes = new BattleComponentAttributes();
        BattleComponentTarget = new BattleComponentTarget(this, battleComponentIndicatorTarget);
        BattleComponentField = new BattleComponentField(this, tileMapParent, parentProtectObstacle, parentBarrier);
        BattleComponentTeam = new BattleComponentTeam(this);
        BattleComponentCharacter = new BattleComponentCharacter(this, parentCharacter);
        BattleComponentPersistence = new BattleComponentPersistence(this);
        BattleComponentCamera = new BattleComponentCamera(this, cinemachineTargetGroup);
        BattleComponentBullet = new BattleComponentBullet(this, battleConfig);
        BattleComponentDamageCalculator = new BattleComponentDamageCalculator(this, battleConfig);
        BattleComponentPhase = new BattleComponentPhase(this);
        BattleComponentEnd = new BattleComponentEnd(this);
        BattleComponentWinCondition = new BattleComponentWinCondition(this);
        BattleComponentCutsceneBattle = new BattleComponentCutsceneBattle(this);
        BattleComponentPause = new BattleComponentPause(this, battleConfig);
        BattleComponentMessage = new BattleComponentMessage(this, battleConfig);
        BattleComponentEffect = new BattleComponentEffect(this, particleSystemEssence, particleSystemCapture);

        BattleComponentPhase.Subscribe();
        BattleComponentWinCondition.Subscribe();
        BattleComponentEnd.Subscribe();
        BattleComponentEffect.Subscribe();
    }

    public void Dispose() 
    {
        BattleComponentField.Dispose();
        BattleComponentCharacter.Dispose();
        BattleComponentEffect.Dispose();

        BattleComponentPhase.Unsubscribe();
        BattleComponentWinCondition.Unsubscribe();
        BattleComponentEnd.Unsubscribe();
        BattleComponentEffect.Unsubscribe();
    }

    public void UpdateInternal() 
    {
        BattleComponentBullet.UpdateInternal();
    }
}
