using UnityEngine;
using System;

public class Plantas : MonoBehaviour
{
    public Animator anim;


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                anim.SetTrigger("cortar");
            }
            else
            {
                anim.SetTrigger("mexer");
            }
        }
    }
}