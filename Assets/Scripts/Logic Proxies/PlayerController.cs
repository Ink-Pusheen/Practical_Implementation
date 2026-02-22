using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    PlayerInput pInput;
    InputAction jumpAction;
    InputAction moveAction;

    private PlayerLogicController playerLogic = new PlayerLogicController();

    [SerializeField] LayerMask groundLayer;
    [SerializeField] GameObject groundCheck;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pInput = GetComponent<PlayerInput>();

        jumpAction = pInput.actions.FindAction("Jump");
        moveAction = pInput.actions.FindAction("Horizontal");

        playerLogic.playerRb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.WasPressedThisFrame())
        {
            playerLogic.Jump(groundLayer, groundCheck);
        }

        if (jumpAction.WasReleasedThisFrame())
        {
            playerLogic.jumping = false;
        }

        if (playerLogic.jumping)
        {
            playerLogic.jumpHoldTime += 1f * Time.deltaTime;

            playerLogic.AddJumpForce();

            if(playerLogic.jumpHoldTime >= 0.25f) playerLogic.jumping = false;
        }

        if (playerLogic.playerRb.linearVelocityY < 0f)
        {
            playerLogic.AddGravity(1.5f * Time.deltaTime);
        }

        if (moveAction.IsPressed())
        {
            playerLogic.Move(moveAction.ReadValue<float>());
        }
    }

    public PlayerLogicController returnPlayerLogic()
    {
        return playerLogic;
    }

    
}
