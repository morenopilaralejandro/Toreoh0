using UnityEngine;
using System.Threading.Tasks;
using Aremoreno.Enums.Battle;

public class CapturePortalComponentAppearanceBattle : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    private readonly AddressableBinding<Sprite> binding = new();

    private CapturePortalEntity CapturePortalEntity;
 
    public void Initialize(CapturePortalEntity CapturePortalEntity)
    {
        this.CapturePortalEntity = CapturePortalEntity;
    }

    public void Clear()
    {
        spriteRenderer.sprite = null;
        binding.CancelAndRelease();
    }

    public async Task SetAsync() 
    {
        var sprite = await binding.LoadAssetAsync(CapturePortalEntity.CapturePortal.CapturePortalComponentAppearance.AddressSprite);
        spriteRenderer.sprite = sprite;
    }
}
