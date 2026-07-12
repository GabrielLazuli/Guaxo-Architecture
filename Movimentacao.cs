using UnityEngine;
using UnityEngine.SceneManagement;

public class Movimentacao : MonoBehaviour
{
    float cronometro = 0;
    float velocidade = 30;
    public Animator anim;
    //corpo do guaxo 
    private Rigidbody2D rb;

    Vector2 movimento = Vector2.zero;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();   
    }


    void Update()
    {
        movimento = Vector2.zero;
        cronometro += Time.deltaTime;

        if (cronometro > 5)
        {
            Setar_animacao("suspenso");
            cronometro = 0;
        }

        // Inputs de movimentação
        if (Input.GetKey(KeyCode.UpArrow)) { movimento = Vector2.up; Setar_animacao("cima"); cronometro = 0; }
        else if (Input.GetKey(KeyCode.DownArrow)) { movimento = Vector2.down; Setar_animacao("baixo"); cronometro = 0; }
        else if (Input.GetKey(KeyCode.LeftArrow)) { movimento = Vector2.left; Setar_animacao("esquerda"); cronometro = 0; }
        else if (Input.GetKey(KeyCode.RightArrow)) { movimento = Vector2.right; Setar_animacao("direita"); cronometro = 0; }

        if (movimento.magnitude > 0)
        {

        }
        else
        {
            // Trava para o 'parado' não cancelar o 'suspenso' imediatamente
            if (cronometro > 1.1f)
            {
                Setar_animacao("parado");
            }
            else if (anim.GetBool("suspenso") == false)
            {
                // Se não está no especial e soltou a tecla, para na hora
                Setar_animacao("parado");

            }
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movimento.normalized * velocidade * Time.fixedDeltaTime);
    }

    void Setar_animacao(string nome)
    {
        if (anim.GetBool(nome) == true) return;

        anim.SetBool("baixo", false);
        anim.SetBool("cima", false);
        anim.SetBool("esquerda", false);
        anim.SetBool("direita", false);
        anim.SetBool("suspenso", false);
        anim.SetBool("parado", false);

        anim.SetBool(nome, true);
    }
}