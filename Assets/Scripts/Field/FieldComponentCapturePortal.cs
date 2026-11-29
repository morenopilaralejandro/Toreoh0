using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aremoreno.Enums.Battle;

public class FieldComponentCapturePortal
{
    private Field field;
    private string CapturePortalId;
    private Transform parentCapturePortal;
    private readonly AddressableBinding<GameObject> binding = new();
    public List<CapturePortal> ListCapturePortal = new ();

    public FieldComponentCapturePortal(FieldData data, Field field, Transform parentCapturePortal)
    {
        this.field = field;
        this.CapturePortalId = data.CapturePortalId;
        this.parentCapturePortal = parentCapturePortal;
    }

    public void Clear()
    {
        ListCapturePortal.Clear();
        binding.CancelAndRelease();
    }

    public async Task LoadAsync()
    {
        var prefab = await binding.LoadAssetAsync("prefab-CapturePortalEntity");
        var listFormationCoord = field.FieldComponentFormation.Formation.CoordsComponent.ListFormationCoord;
        var data = DatabaseManager.Instance.DatabaseRegistry.CapturePortalData.Get(CapturePortalId);

            var go = BattleManager.Instance.InstantiateGameObject(
                prefab,
                listFormationCoord[0].PositionComponent.FormationCoordPosition,
                Quaternion.identity,
                parentCapturePortal) as GameObject;
            var entity = go.GetComponent<CapturePortalEntity>();
            ListCapturePortal.Add(entity.CapturePortal);
            entity.Initialize(data);
            await entity.LoadAsync();

        binding.CancelAndRelease();
    }
}
