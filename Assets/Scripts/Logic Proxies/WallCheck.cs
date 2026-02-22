using UnityEngine;

public class WallCheck : MonoBehaviour
{
    [SerializeField] PlayerLogicController playerLogicController;

    [SerializeField] bool isLeftDetection;

    private void Start()
    {
        playerLogicController = GetComponentInParent<PlayerController>().returnPlayerLogic();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            if (isLeftDetection)
            {
                playerLogicController.leftWallDetected = true;
            }
            else
            {
                playerLogicController.rightWallDetected = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            if (isLeftDetection)
            {
                playerLogicController.leftWallDetected = false;
            }
            else
            {
                playerLogicController.rightWallDetected = false;
            }
        }
    }
}
