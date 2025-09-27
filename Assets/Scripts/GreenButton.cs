using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GreenButton : MonoBehaviour
{
    public Light2D Light;
    public GameObject Button, Door;

    private bool bOpened = false;

    private Animator DoorAnimator, ButtonAnimator, LightAnimator;
    
    [SerializeField] PlayerController PCReference;

    private void Awake()
    {
        DoorAnimator = Door.GetComponent<Animator>();
        ButtonAnimator = Button.GetComponent<Animator>();
        LightAnimator = Light.GetComponent<Animator>();
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && PCReference.PlayerRig.mass == 2f && !bOpened)
        {
            ButtonAnimator.SetTrigger(name: "Open");
            DoorAnimator.SetTrigger(name: "Opened");
            LightAnimator.SetTrigger(name: "Decrees");

            bOpened = true;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && PCReference.PlayerRig.mass == 2f && !bOpened)
        {
            ButtonAnimator.SetTrigger(name: "Open");
            DoorAnimator.SetTrigger(name:"Opened");
            LightAnimator.SetTrigger(name: "Decrees");

            bOpened = true;
        }
    }
}
