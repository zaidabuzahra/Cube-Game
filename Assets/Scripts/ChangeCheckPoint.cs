using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeCheckPoint : MonoBehaviour
{
    public Transform CheckPoint;
    public Respawn RespawnReference;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            RespawnReference.RespawnPosition.position = CheckPoint.position;
            Destroy(this);
        }
    }
}
