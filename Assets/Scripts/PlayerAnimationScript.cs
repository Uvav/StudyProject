using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        float speed = new Vector2(h, v).magnitude;
        animator.SetFloat("Speed", speed);

        if (Input.GetKeyDown(KeyCode.Space))
            animator.SetTrigger("Jump");

        if (Input.GetKeyDown(KeyCode.Alpha1))
            animator.SetTrigger("Dance1");

        if (Input.GetKeyDown(KeyCode.Alpha2))
            animator.SetTrigger("Dance2");
    }
}