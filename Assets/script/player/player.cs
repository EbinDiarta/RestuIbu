using UnityEngine;
using System.Runtime.CompilerServices;
using UnityEngine.InputSystem;
public class player : MonoBehaviour
{
    public float speed = 5f;
    public float speedrun = 8f;
    private Rigidbody2D rb;
    private Animator animator;
    private float moveInput;
    private bool isRun;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    void Update()
    {
        GetInput();
        Flipp();
        UpdateAnimasi();
    }

    void FixedUpdate()
    {
        Move();
    }

    void GetInput()
    {
        moveInput = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ) moveInput = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveInput = 1f;

        isRun = Keyboard.current.shiftKey.isPressed;
    }

    void Move()
    {
        float kecepatan = isRun ? speedrun : speed;

        rb.linearVelocity = new Vector2(moveInput * kecepatan,rb.linearVelocityY);

    }

    void Flipp()
    {
        if (moveInput > 0)
        {
            transform.localScale = new Vector3(3,3,3);

        } else if (moveInput < 0)
        {
            transform.localScale = new Vector3(-3,3,3);
        }
    }

    void UpdateAnimasi()
    {
        if (moveInput == 0f)
        {
            animator.Play("idle");
        }else if (isRun)
        {
            animator.Play("run");
        } 
        else
        {
            animator.Play("walk");
        }
    }

}
