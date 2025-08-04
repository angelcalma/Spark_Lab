using UnityEngine;

public class rotateAnimation : MonoBehaviour
{
    private Animator animator;
    private bool isOpen = false;  

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Open()
    {
        if (!isOpen)                         // if not open then oopen
        {
            animator.SetTrigger("open");
            isOpen = true;
        }
    }

    public void Close()                 
    {
        if (isOpen)                         // if open == close 
            {
            animator.SetTrigger("close");
            isOpen = false;
        }

    }

}
