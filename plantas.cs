using UnityEngine;
using System;
public class Plantas : MonoBehaviour
{
    public Animator anim;

    public bool colidindo;
    public bool inteira = true;


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {

            print("está atualmente colidindo");
            anim.SetTrigger("mexer");
            colidindo = true;
            
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            print("não está mais colidindo");
            colidindo = false;
        }

    }

    void Update()
    {
        if(colidindo &&  Input.GetKeyDown(KeyCode.A) && inteira){
            print("era pr ta cordando");
            anim.SetTrigger("cortar");
            inteira = false;
        }
    }


}




 





