using UnityEngine;

public class SwitchGravity : MonoBehaviour
{
    static public int GravityDirection;
    public GameObject Player;
    public PlayerController PCReference;

    private bool bRotate;

    static public bool  bRight;
    static public int bNegativeGravity;


    private void Update()
    {
        if (GravityDirection == 0)
        {
            bNegativeGravity = 0;
            bRight = false;
            Physics2D.gravity = new Vector2(0, -9.81f);
        }
        if (GravityDirection == 1)
        {
            bNegativeGravity = 1;
            bRight = false;
            Physics2D.gravity = new Vector2(0, 9.81f);

        }
        else if (GravityDirection == 2)
        {
            bNegativeGravity = 2;
            bRight = true;
            Physics2D.gravity = new Vector2(-9.81f, 0);
        }
        else if (GravityDirection == 3)
        {
            bNegativeGravity = 3;
            Physics2D.gravity = new Vector2(9.81f, 0);
        }
        else if (GravityDirection == 4)
        {
            bNegativeGravity = 4;
            Physics2D.gravity = new Vector2(0, -30);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Gravity"))
        {
            bNegativeGravity = 1;
            Rotate();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Gravity"))
        {
            bNegativeGravity = 0;
            Rotate();
        }
    }

    private void Rotate()
    {
        if (!bRotate)
        {
            Player.transform.eulerAngles = new Vector3(0, 0, 180);
        }
        else
        {
            Player.transform.eulerAngles = Vector3.zero;
        }

        PlayerController.bFacingRight = !PlayerController.bFacingRight;
        bRotate = !bRotate;
    }
}
