using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckOnTriggerTransparent : MonoBehaviour
{
    static public int AllowRotationNumber;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (this.CompareTag("Yellow"))
            {
                AllowRotationNumber = 1;
            }

            else if (this.CompareTag("Scarlet"))
            {
                AllowRotationNumber = 2;
            }

            else if (this.CompareTag("Green"))
            {
                AllowRotationNumber = 3;
            }

            else if (this.CompareTag("Blue"))
            {
                AllowRotationNumber = 4;
            }
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AllowRotationNumber = 0;
        }
    }
}
