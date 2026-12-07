using UnityEngine;

public class animationStateController : MonoBehaviour
{
    private Animator animator; 
    public bool walking;
    public bool shooting;
    public bool idling = true;
    void Start()
    {
        animator = GameManager.instance.player.GetComponent<Animator>();
    }

   
    void Update()
    {
        if(walking)
        {
        animator.SetBool("isWalking", true);    
        animator.SetBool("isShooting",false);    
            
        }
        
        else if(shooting)
        {
        animator.SetBool("isWalking", false);    
        animator.SetBool("isShooting", true);    
        }

        else if(idling)
        {
            animator.SetBool("isShooting", false);
            animator.SetBool("isWalking", false);
        }

    }
}
