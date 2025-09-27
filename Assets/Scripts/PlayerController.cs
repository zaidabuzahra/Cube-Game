using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    static public float JumpPower, Speed;
    public float JumpPressedRemember;
    private float GroundedRemember, DashPower = 28, DashCooldown = 1, DashingTime = 0.2f, Move;

    static public  int RotateAngle;
    public int JumpCount;

    static public bool bIsYellow, bFacingRight = true;
    public  bool bJumping, bYellowCanJump;
    private bool  bDashBonus, bDashing, bCanDash = true;

    public GameObject Square, ColorFrame;

    [SerializeField] LayerMask PlatformLayerMask;
    [SerializeField] TrailRenderer PlayerTR;
    [SerializeField] private AudioSource JumpSource;

    [HideInInspector]
    public Rigidbody2D PlayerRig;
    private BoxCollider2D boxCollider2D;

    // Start is called before the first frame update
    void Start()
    {
        boxCollider2D = GetComponentInChildren<BoxCollider2D>();
        PlayerRig = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("YellowButton") && CheckOnTriggerTransparent.AllowRotationNumber != 1)
        {
            SwitchGravity.GravityDirection = 0;
            RotateAngle = 90;
        }

        if (Input.GetButtonDown("RedButton") && CheckOnTriggerTransparent.AllowRotationNumber != 2)
        {
            SwitchGravity.GravityDirection = 0;
            RotateAngle = 0;
        }

        if (Input.GetButtonDown("GreenButton") && CheckOnTriggerTransparent.AllowRotationNumber != 3)
        {
            SwitchGravity.GravityDirection = 0;
            RotateAngle = 270;
        }

        if (Input.GetButtonDown("BlueButton") && CheckOnTriggerTransparent.AllowRotationNumber != 4)
        {
            SwitchGravity.GravityDirection = 0;
            RotateAngle = 180;
        }

        /*Jumping Mechanisim */
        JumpPressedRemember -= Time.deltaTime;
        GroundedRemember -= Time.deltaTime;

        if (!bGrounded())
        {
            bJumping = true;
            if (GroundedRemember < 0 && JumpCount == 0 && !bIsYellow)
            {
                JumpCount = 1;
            }
            else if (GroundedRemember < 0 && bIsYellow)
            {
                if (!bDashBonus)
                {
                    bYellowCanJump = false;
                }
                else
                {
                    bYellowCanJump = true;
                }
            }
        }
        if (!bJumping)
        {
            GroundedRemember = 0.2f;
            JumpCount = 0;
        }

        if (Input.GetButtonDown("Jump"))
        {
            JumpPressedRemember = 0.2f;
        }

        if (JumpPressedRemember > 0 && (JumpCount < 2 || GroundedRemember > 0))
        {
            JumpPressedRemember = 0f;
            GroundedRemember = 0f;

            Jump();
        }

        if (Input.GetButtonUp("Jump") && PlayerRig.velocity.y > 0f)
        {
            if (SwitchGravity.bRight)
            {
                PlayerRig.velocity = new Vector2(PlayerRig.velocity.x * 0.5f, PlayerRig.velocity.y);
            }
            else
            {
                PlayerRig.velocity = new Vector2(PlayerRig.velocity.x, PlayerRig.velocity.y * 0.5f);
            }
        }
        //

        /*Dash Check*/
        if (bDashing)
        {
            return;
        }
        //

        /*Moving Mechanism*/
        Move = Input.GetAxis("Horizontal");

        if (SwitchGravity.GravityDirection == 2 || SwitchGravity.GravityDirection == 3)
        {
            if (SwitchGravity.GravityDirection == 3)
            {
                PlayerRig.velocity = new Vector2(PlayerRig.velocity.x, Speed * Move);
            }

            else
            {
                PlayerRig.velocity = new Vector2(PlayerRig.velocity.x, Speed * (-1 * Move));
            }
        }
        else
        {
            PlayerRig.velocity = new Vector2(Speed * Move, PlayerRig.velocity.y);
        }
        //

        /*Dash Mechanism*/
        if (Input.GetButtonDown("Dash") && bCanDash && bIsYellow)
        {
            StartCoroutine(Dash());
        }
        //

        /*Flip*/
        Flip();
        //
    }
    /*
     * 
     * 
     * 
     * 
     * 
     * 
     * 
     */
    /*Jumping Methods*/

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground") || bGrounded())
        {
            bDashBonus = false;
            bYellowCanJump = true;
            bJumping = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground") || bGrounded())
        {
            bDashBonus = false;
            bYellowCanJump = true;
            bJumping = false;
        }
        if (other.gameObject.CompareTag("Wall") && JumpPressedRemember > 0)
        {
            bJumping = true;
        }
    }
    public void Jump()
    {
        if (!bYellowCanJump && bIsYellow)
        {
            return;
        }
        bDashBonus = false;
        bYellowCanJump = false;

        bJumping = true;
        if (JumpCount < 2)
        {
            JumpCount++;
        }

        JumpSource.Play();
        if (SwitchGravity.bRight)
        {
            PlayerRig.velocity = new Vector2(JumpPower, PlayerRig.velocity.y);
        }

        else if (SwitchGravity.GravityDirection == 1)
        {
            PlayerRig.velocity = new Vector2(PlayerRig.velocity.x, -JumpPower);
        }

        else if (SwitchGravity.GravityDirection == 3)
        {
            PlayerRig.velocity = new Vector2(-JumpPower, PlayerRig.velocity.y);
        }
        else
        {
            PlayerRig.velocity = new Vector2(PlayerRig.velocity.x, JumpPower);
        }
    }
    /*
     * 
     * 
     * 
     * 
     * 
     */ 

    /*Flip Method*/
    private void Flip()
    {
        if (bFacingRight && Move < 0f || !bFacingRight && Move > 0f)
        {
            Vector3 LocalScale = Square.transform.localScale;
            bFacingRight = !bFacingRight;
            LocalScale.x *= -1f;
            Square.transform.localScale = LocalScale;
        }
    }
    /*
     * 
     * 
     * 
     * 
     * 
     */

    /*Dash Method*/
    private IEnumerator Dash()
    {
        bDashBonus = true;
        bYellowCanJump = true;
        bCanDash = false;
        bDashing = true;

        float originalGravity = PlayerRig.gravityScale;
        PlayerRig.gravityScale = 0f;
        PlayerRig.velocity = new Vector2(Square.transform.localScale.x * DashPower, 0f);
        PlayerTR.emitting = true;

        JumpPower = 9;
        JumpCount--;

        yield return new WaitForSeconds(DashingTime);
        PlayerTR.emitting = false;
        PlayerRig.gravityScale = originalGravity;
        bDashing = false;

        yield return new WaitForSeconds(DashCooldown);
        bCanDash = true;
    }
    /*
     * 
     * 
     * 
     * 
     * 
     * 
     * 
     */

    private bool bGrounded()
    {
        float ExtraHeighText = 0.05f;
        Color RayColor;
        RaycastHit2D Hitcast2D;
        if (SwitchGravity.bNegativeGravity == 0 || SwitchGravity.bNegativeGravity == 4)
        {
            Hitcast2D = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0f, Vector2.down, ExtraHeighText, PlatformLayerMask);
        }

        else if (SwitchGravity.bNegativeGravity == 1)
        {
            Hitcast2D = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0f, Vector2.up, ExtraHeighText, PlatformLayerMask);
        }

        else if (SwitchGravity.bNegativeGravity == 2)
        {
            Hitcast2D = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0f, Vector2.left, ExtraHeighText, PlatformLayerMask);
        }

        else
        {
            Hitcast2D = Physics2D.BoxCast(boxCollider2D.bounds.center, boxCollider2D.bounds.size, 0f, Vector2.right, ExtraHeighText, PlatformLayerMask);
        }

        if (Hitcast2D.collider != null)
        {
            RayColor = Color.green;
        }
        else
        {
            RayColor = Color.blue;
        }

        if (SwitchGravity.GravityDirection == 0 || SwitchGravity.GravityDirection == 4)
        {
            Debug.DrawRay(boxCollider2D.bounds.center + new Vector3(boxCollider2D.bounds.extents.x, 0), Vector2.down * (boxCollider2D.bounds.extents.y + ExtraHeighText), RayColor);
            Debug.DrawRay(boxCollider2D.bounds.center - new Vector3(boxCollider2D.bounds.extents.x, 0), Vector2.down * (boxCollider2D.bounds.extents.y + ExtraHeighText), RayColor);
            Debug.DrawRay(boxCollider2D.bounds.center - new Vector3(boxCollider2D.bounds.extents.x, boxCollider2D.bounds.extents.y + ExtraHeighText), Vector2.right * (boxCollider2D.bounds.extents.x * 2), RayColor);
        }
        else if (SwitchGravity.GravityDirection == 1)
        {

            Debug.DrawRay(boxCollider2D.bounds.center + new Vector3(boxCollider2D.bounds.extents.x, 0), Vector2.up * (boxCollider2D.bounds.extents.y + ExtraHeighText), RayColor);
            Debug.DrawRay(boxCollider2D.bounds.center - new Vector3(boxCollider2D.bounds.extents.x, 0), Vector2.up * (boxCollider2D.bounds.extents.y + ExtraHeighText), RayColor);
            Debug.DrawRay(boxCollider2D.bounds.center + new Vector3(boxCollider2D.bounds.extents.x, boxCollider2D.bounds.extents.y + ExtraHeighText), Vector2.left * (boxCollider2D.bounds.extents.x * 2), RayColor);
        }
        else if (SwitchGravity.GravityDirection == 2)
        {
            Debug.DrawRay(boxCollider2D.bounds.center - new Vector3(boxCollider2D.bounds.extents.x, boxCollider2D.bounds.extents.y), Vector2.right * (boxCollider2D.bounds.extents.x * 2), RayColor);
            Debug.DrawRay(boxCollider2D.bounds.center - new Vector3(boxCollider2D.bounds.extents.x, boxCollider2D.bounds.extents.y), Vector2.up * (boxCollider2D.bounds.extents.y * 2), RayColor);
            Debug.DrawRay(boxCollider2D.bounds.center + new Vector3(boxCollider2D.bounds.extents.x, boxCollider2D.bounds.extents.y), Vector2.left * (boxCollider2D.bounds.extents.x * 2), RayColor);
        } 
        
        else
        {
            Debug.DrawRay(boxCollider2D.bounds.center - new Vector3(boxCollider2D.bounds.extents.x, boxCollider2D.bounds.extents.y), Vector2.right * (boxCollider2D.bounds.extents.x * 2), RayColor);
            Debug.DrawRay(boxCollider2D.bounds.center + new Vector3(boxCollider2D.bounds.extents.x, boxCollider2D.bounds.extents.y), Vector2.down * (boxCollider2D.bounds.extents.y * 2), RayColor);
            Debug.DrawRay(boxCollider2D.bounds.center + new Vector3(boxCollider2D.bounds.extents.x, boxCollider2D.bounds.extents.y), Vector2.left * (boxCollider2D.bounds.extents.x * 2), RayColor);
        }
        return Hitcast2D.collider != null;
    }
}
