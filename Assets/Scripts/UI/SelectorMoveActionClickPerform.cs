public class SelectorMoveActionClickPerform : ISelectorActionClick<Move>
{
    public CharacterEntityBattle Entity;

    public SelectorMoveActionClickPerform(CharacterEntityBattle entity) 
    {
        Entity = entity;
    }

    public void Execute(Move obj, IMenuClosable menu)
    {
        if (Entity.Character.CharacterComponentMove.IsAffordable(obj))
        {
            menu.RequestClose();
            UIEvents.RaiseMenuBattleCommandCloseRequested();
            // TODO clear state lock for combos
            Entity.CharacterComponentMovePerform.PerformMove(obj);
        } 
        else 
        {
            CustomLog.Error($"[SelectorMoveActionClickPerform] cant afford");
            // TODO play sfx
        }
    }
}
