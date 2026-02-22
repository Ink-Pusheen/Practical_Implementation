using UnityEditor;
using UnityEngine;

public class PlayerLogicController
{
    [Header("Base Variables")]

    public Rigidbody2D playerRb;

    private float playerSpeed = 4f;
    private float speedClamp = 4f;
    private float jumpPower= 15f; 

    [Header("Jump Variables")]

    public bool jumping;
    public float jumpHoldTime;

    private bool canDoubleJump = false;

    private float lastJumpTime;

    public bool leftWallDetected, rightWallDetected;

    #region Basic Movement

    //Basic horizontal movement
    public void Move(float horizontalInput)
    { 
        Vector2 moveDir = Vector2.ClampMagnitude(Vector2.Normalize(Vector2.right * horizontalInput) * playerSpeed, speedClamp);

        playerRb.AddForce(moveDir, ForceMode2D.Force);
    }

    #endregion

    #region Jump Movement
    public void Jump(LayerMask whatIsGround, GameObject groundCheck)
    {
        //Wall Jump
        if (leftWallDetected || rightWallDetected)
        {
            if (Physics2D.OverlapCircle(groundCheck.transform.position, 0.1f, whatIsGround))
            {
                //Do Nothing, enact normal jump;
            }
            else
            {
                playerRb.linearVelocityY = 0;
                playerRb.gravityScale = 1;

                if (leftWallDetected)
                {
                    playerRb.AddForce(Vector2.up * jumpPower/1.5f + Vector2.right * jumpPower/3, ForceMode2D.Impulse);
                }

                if (rightWallDetected)
                {
                    playerRb.AddForce(Vector2.up * jumpPower/1.5f + -Vector2.right * jumpPower/3, ForceMode2D.Impulse);
                }
                Debug.Log("Wall Jump");
                return;
            }
        }

        //Double Jump
        if (canDoubleJump)
        {
            playerRb.linearVelocityY = 0;
            playerRb.gravityScale = 1;

            playerRb.AddForce(Vector2.up * jumpPower/2.5f, ForceMode2D.Impulse);
            canDoubleJump = !canDoubleJump;

            return;
        }

        //Base and Coyote Jump
        if (Physics2D.OverlapCircle(groundCheck.transform.position, 0.1f, whatIsGround) || Time.time < lastJumpTime + 0.2f)
        {
            SetRigidbodyFriction(true);

            playerRb.linearVelocityY = 0;

            canDoubleJump = !canDoubleJump;

            jumping = true;

            playerRb.AddForce(Vector2.up * jumpPower / 3.25f, ForceMode2D.Impulse);

            return;
        }
    }

    //Variable Jump Height
    public void AddJumpForce()
    {
        playerRb.AddForce(Vector2.up * jumpPower/5f, ForceMode2D.Force);
    }

    //Reset Attributes once hitting the ground
    public void ResetDoubleJump()
    {
        jumpHoldTime = 0;

        canDoubleJump = false;

        SetRigidbodyFriction(false);
    }

    //Set timer for Coyote Jump
    public void CoyoteTimer()
    {
        lastJumpTime = Time.time;
    }

    #endregion

    #region Physics

    //Set Rigidbody and Speed Clamp based on airborne state
    public void SetRigidbodyFriction(bool frictionless)
    {
        if (frictionless)
        {
            playerRb.sharedMaterial.friction = 0f;
            playerRb.linearDamping = 1.25f;

            speedClamp = 1.75f;
        }
        else
        {
            playerRb.sharedMaterial.friction = 0.6f;
            playerRb.linearDamping = 4;
            playerRb.gravityScale = 1f;

            speedClamp = 4f;
        }
    }

    //Add Gravity Whilst Falling
    public void AddGravity(float addedGravity)
    {
        playerRb.gravityScale += addedGravity;
    }

    #endregion
}
