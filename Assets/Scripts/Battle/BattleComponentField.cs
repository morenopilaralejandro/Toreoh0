using UnityEngine;
using System.Threading.Tasks;

public class BattleComponentField
{
    private Battle battle;
    public Field Field;

    public BattleComponentField(
        Battle battle, 
        Transform parentTileMap, 
        Transform parentProtectObstacle, 
        Transform parentBarrier) 
    {
        this.battle = battle;
        Field = new Field(
            DatabaseManager.Instance.DatabaseRegistry.FieldData.Get(BattleArgs.FieldId),
            battle.BattleComponentConfig.BattleConfig,
            parentTileMap,
            parentProtectObstacle,
            parentBarrier
        );
    }

    public async Task LoadAsync()
    {

try 
{
        await Field.TilemapComponent.SetAsync();
        await Field.FieldComponentProtectObstacle.LoadAsync();
        await Field.BarrierComponent.LoadAsync();
        await Field.FieldComponentCapturePortal.LoadAsync();

}
catch (System.Exception e)
{
    CustomLog.Error($"{e}");
}
    }

    public void Dispose() 
    {
        Field.Dispose();
    }
}
