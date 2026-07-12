using UnityEngine;
using UnityEngine.UIElements;

public class golem : MonoBehaviour
{
    public Animator anim;
    public Transform alvo;
    //quando criamos um Transform, libera uma bara para adicionar um vetor3(objeto) dentro da unity 
    //transform por padrão é sempre objeto que contem esse script no caso o 'golem'


    void Update()
    {
        if (alvo == null) return;
        //estou guardando a distancia entre eles
        float distancia = Vector2.Distance(transform.position, alvo.position);


        if (distancia < 40f)
        {
            //faz o golem tranfromar a distancia, equivalente a interpolação 
            transform.position = Vector2.MoveTowards(transform.position, alvo.position, Time.deltaTime * 2);
            anim.SetBool("andando", true);
            //print("alvo detectado");
        }
        else
        {
            anim.SetBool("andando", false);
        }
    }

}
