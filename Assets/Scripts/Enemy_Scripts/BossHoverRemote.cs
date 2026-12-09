using UnityEngine;

public class BossHoverRemote : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // Update is called once per frame
    void Update()
    {
        
    }

    void startHover()
    {
        animator.SetTrigger("startHover");
    }
}
