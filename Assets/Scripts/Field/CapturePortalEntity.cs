using UnityEngine;
using System.Threading.Tasks;

public class CapturePortalEntity : MonoBehaviour
{
    public CapturePortalComponentAppearanceBattle AppearanceComponentBattle;
    public CapturePortal CapturePortal;

    public void Initialize(CapturePortalData data)
    {
        CapturePortal = CapturePortalFactory.Create(data);
        AppearanceComponentBattle.Initialize(this);
    }

    public async Task LoadAsync()
    {
        await AppearanceComponentBattle.SetAsync();
    }

    public void OnDestroy()
    {
        AppearanceComponentBattle.Clear();
    }
}
