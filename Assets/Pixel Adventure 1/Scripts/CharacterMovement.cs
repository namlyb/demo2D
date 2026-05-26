using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody2D rb;
    public Animator anim;

    [Header("Movement Settings")]
    public float moveSpeed = 4f;
    public float horizontalInput;
    public bool isFacingRight = true;
    public float jumpForce = 6f; // Lực nhảy'

    public bool isGrounded = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {

        // Nếu muốn dùng cả A/D và Mũi tên:
        horizontalInput = 0;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1;

        // Áp dụng vận tốc
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        CheckFlip();

        // Cập nhật Animation
        anim.SetFloat("moveSpeed", Mathf.Abs(horizontalInput));
        if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) && isGrounded)
        {
            isGrounded = false;
            // Sử dụng AddForce như yêu cầu
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }


    }
    private void CheckFlip()
    {
        if (isFacingRight && horizontalInput < 0) Flip();
        else if (!isFacingRight && horizontalInput > 0) Flip();
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}