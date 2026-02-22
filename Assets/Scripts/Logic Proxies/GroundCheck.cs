using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] PlayerLogicController playerLogicController;

    private void Start()
    {
        playerLogicController = GetComponentInParent<PlayerController>().returnPlayerLogic();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            playerLogicController.ResetDoubleJump();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            playerLogicController.SetRigidbodyFriction(true);
            playerLogicController.CoyoteTimer();
        }
    }
}
