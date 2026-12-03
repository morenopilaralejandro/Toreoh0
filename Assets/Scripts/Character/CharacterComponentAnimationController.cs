using UnityEngine;
using Aremoreno.Enums.Animation;

public class CharacterComponentAnimationController : MonoBehaviour
{
    // fields
    [SerializeField] private Animator animator;

    private CharacterAnimationBattleState state;
    private int hashState = Animator.StringToHash("State");

    public void Play(CharacterAnimationBattleState state, bool isForced = false)
    {
        if (this.state == state && !isForced) return;
        this.state = state;
        animator.SetInteger(hashState, (int) state);
    }
}
