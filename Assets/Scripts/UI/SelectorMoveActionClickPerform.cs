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
            _ = AudioManager.Instance.SfxUI.Play("sfx-ui_tap");
        } 
        else 
        {
            _ = AudioManager.Instance.SfxUI.Play("sfx-ui_cancel");
        }
    }
}
