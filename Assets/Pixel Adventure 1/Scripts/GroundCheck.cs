using Unity.VisualScripting;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public PlayerMovement playerMovement;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            // Gọi phương thức để nhân vật có thể nhảy lại
            PlayerMovement playerMovement = GetComponentInParent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.isGrounded = true;
            }
        }
    }
}
