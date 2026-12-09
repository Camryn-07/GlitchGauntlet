using UnityEngine;

public class BossHoverRemote : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public void startHover()
    {
        animator.SetTrigger("startHover");
    }
}
