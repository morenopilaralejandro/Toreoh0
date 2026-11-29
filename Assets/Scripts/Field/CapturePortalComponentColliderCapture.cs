using UnityEngine;
using Aremoreno.Enums.Battle;

public class CapturePortalComponentColliderCapture : MonoBehaviour
{
    public CapturePortalEntity CapturePortalEntity;
    [SerializeField] private Collider colliderObstacle;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public void Capture(CharacterEntityBattle entityCharacter)
    {
        colliderObstacle.enabled = false;
        spriteRenderer.enabled = false;
        _ = AudioManager.Instance.Sfx.Play(CapturePortalEntity.CapturePortal.CapturePortalComponentSfx.SfxAddress);
        UIEvents.RaiseCharacterCaptured(entityCharacter);
    }

    // event
    private void OnEnable()
    {               
        BattleEvents.OnBattlePhaseChanged += OnBattlePhaseChanged;
    }

    private void OnDisable()
    {
        BattleEvents.OnBattlePhaseChanged -= OnBattlePhaseChanged;
    }

    private void OnBattlePhaseChanged(BattlePhase battlePhaseCurrent, BattlePhase battlePhasePrev) 
    {
        switch(battlePhaseCurrent) 
        {
            case BattlePhase.Captura:
                colliderObstacle.enabled = true;
                spriteRenderer.enabled = true;
                break;
        }
    }
}
