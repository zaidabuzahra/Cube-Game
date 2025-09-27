using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GroundColorChanging : MonoBehaviour
{
    public Color Red = new Color();
    public Color Yellow = new Color();
    public Color Blue = new Color();
    public Color Green = new Color();

    public Light2D PlayerLight;

    [SerializeField] PlayerController PCReference;

    public List<GameObject> YellowPlatforms = new List<GameObject>();
    public List<GameObject> RedPlatforms = new List<GameObject>();
    public List<GameObject> GreenPlatforms = new List<GameObject>();
    public List<GameObject> BluePlatforms = new List<GameObject>();
    public List<GameObject> TransYellowPlatforms = new List<GameObject>();
    public List<GameObject> TransRedPlatforms = new List<GameObject>();
    public List<GameObject> TransGreenPlatforms = new List<GameObject>();
    public List<GameObject> TransBluePlatforms = new List<GameObject>();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerController.RotateAngle != 90)
        {
            PlayerController.bIsYellow = false;
            foreach (GameObject Platform in YellowPlatforms)
            {
                Platform.SetActive(false);
            }

            foreach (GameObject Platform in TransYellowPlatforms)
            {
                Platform.SetActive(true);
            }
        }

        else
        {
            PlayerLight.color = Yellow;
            PlayerController.Speed = 13;
            PCReference.PlayerRig.gravityScale = 3.8f;
            PCReference.ColorFrame.transform.localScale = new Vector3(1.1f, 0.75f, 1); 
            PCReference.PlayerRig.mass = 0.82f;
            PlayerController.JumpPower = 15;
            PlayerController.bIsYellow = true;

            PCReference.ColorFrame.GetComponent<SpriteRenderer>().color = Yellow;
            foreach (GameObject Platform in YellowPlatforms)
            {
                Platform.SetActive(true);
            }

            foreach (GameObject Platform in TransYellowPlatforms)
            {
                Platform.SetActive(false);
            }
        }
        /*
         * 
         * 
         * 
         * 
         */

        if (PlayerController.RotateAngle != 0)
        {
            foreach (GameObject Platform in RedPlatforms)
            {
                Platform.SetActive(false);
            }

            foreach (GameObject Platform in TransRedPlatforms)
            {
                Platform.SetActive(true);
            }
        }

        else
        {
            PlayerLight.color = Red;
            PlayerController.Speed = 10;
            PCReference.PlayerRig.gravityScale = 3.5f;
            PCReference.ColorFrame.transform.localScale = new Vector3(1, 1, 1);
            PCReference.PlayerRig.mass = 0.82f;
            PlayerController.JumpPower = 15;

            PCReference.ColorFrame.GetComponent<SpriteRenderer>().color = Red;
            foreach (GameObject Platform in RedPlatforms)
            {
                Platform.SetActive(true);
            }

            foreach (GameObject Platform in TransRedPlatforms)
            {
                Platform.SetActive(false);
            }
        }
        /*
         * 
         * 
         * 
         * 
         */

        if (PlayerController.RotateAngle != 270)
        {
            foreach (GameObject Platform in GreenPlatforms)
            {
                Platform.SetActive(false);
            }

            foreach (GameObject Platform in TransGreenPlatforms)
            {
                Platform.SetActive(true);
            }
        }

        else
        {
            PlayerLight.color = Green;
            PlayerController.Speed = 5;
            PCReference.PlayerRig.gravityScale = 6.5f;
            PCReference.ColorFrame.transform.localScale = new Vector3(1, 1.2f, 1);
            PCReference.PlayerRig.mass = 2;
            PlayerController.JumpPower = 30;

            PCReference.ColorFrame.GetComponent<SpriteRenderer>().color = Green;
            foreach (GameObject Platform in GreenPlatforms)
            {
                Platform.SetActive(true);
            }

            foreach (GameObject Platform in TransGreenPlatforms)
            {
                Platform.SetActive(false);
            }
        }
        /*
         * 
         * 
         * 
         * 
         * 
         */

        if (PlayerController.RotateAngle != 180)
        {
            foreach (GameObject Platform in BluePlatforms)
            {
                Platform.SetActive(false);
            }

            foreach (GameObject Platform in TransBluePlatforms)
            {
                Platform.SetActive(true);
            }
        }

        else
        {
            PlayerLight.color = Blue;
            PlayerController.Speed = 7;
            PCReference.PlayerRig.gravityScale = 1.3f;
            PCReference.ColorFrame.transform.localScale = new Vector3(0.9f, 0.9f, 1);
            PCReference.PlayerRig.mass = 1;
            PlayerController.JumpPower = 15;

            PCReference.ColorFrame.GetComponent<SpriteRenderer>().color = Blue;
            foreach (GameObject Platform in BluePlatforms)
            {
                Platform.SetActive(true);
            }

            foreach (GameObject Platform in TransBluePlatforms)
            {
                Platform.SetActive(false);
            }
        }
    }
}
