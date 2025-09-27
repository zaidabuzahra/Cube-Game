using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampoline : MonoBehaviour
{
    private Animator TrampolineAnimator;
    private int Force = 20;
    static public bool bTrambolineJump;

    [SerializeField] PlayerController PCReference;
    [SerializeField] AudioSource TrampolineSource;

    private void Awake()
    {
        TrampolineAnimator = GetComponent<Animator>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PCReference.JumpCount = 1;
            if (PlayerController.bIsYellow)
            {
                PCReference.bYellowCanJump = true;
            }
            if (PCReference.PlayerRig.gravityScale == 6.5f)
            {
                Force = 60;
            }

            else if (PCReference.PlayerRig.gravityScale == 1.3f)
            {
                Force = 15;
            }
            else
            {
                Force = 20;
            }
            TrampolineSource.Play();
            TrampolineAnimator.SetBool("bPlay", true);
            StartCoroutine(ChangeBool());
            collision.gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * Force, ForceMode2D.Impulse);
        }
    }

    IEnumerator ChangeBool()
    {
        yield return new WaitForSeconds(0.2f);
        TrampolineAnimator.SetBool("bPlay", false);
    }
}
