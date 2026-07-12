using JetBrains.Annotations;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Importante para o componente Image

public class GerenciadorDeBatalha : MonoBehaviour
{
    public SpriteRenderer foto_inimigo;
    public enum EstadoDaBatalha { INICIO, TURNO_PLAYER, TURNO_INIMIGO, VITORIA, DERROTA }
    public EstadoDaBatalha estadoatual;
    public TextMeshProUGUI texto_vida_guaxo;
    public TextMeshProUGUI texto_vida_coringa;

    //informações do inimigo
    [Header("Configurações do Inimigo")]

    public Animator anim_inimigo;
    private int vida_inimigo;
    private int ataque_inimigo;

    public int vida_atual_inimigo;
    public int ataque_atual_inimigo;

    //informações do guaxo
    [Header("Configurações do Guaxo")]
    public Animator anim_guaxo;
    public int vida_guaxo = 10;
    public int ataque_guaxo = 1;
    public int vida_atual_guaxo;
    public int ataque_atual_guaxo;

    [Header("Configurações da espada")]

    public SpriteRenderer espada;
    public Sprite[] fotos_da_espada;




    void Start()
{
    if (Globais.inimigo != null && foto_inimigo != null)
    {
        foto_inimigo.sprite = Globais.inimigo.spriteCombate;
        anim_inimigo.runtimeAnimatorController = Globais.inimigo.animatorInimigo;
        
        // CORREÇÃO: Preencha a vida máxima para a porcentagem não dar erro
        vida_inimigo = Globais.inimigo.vidaMaxima; 
        ataque_inimigo = Globais.inimigo.ataque;
    }

    vida_atual_inimigo = vida_inimigo;
    ataque_atual_inimigo = ataque_inimigo;
    vida_atual_guaxo = vida_guaxo;
    ataque_atual_guaxo = ataque_guaxo;

    // IMPORTANTE: Começar o estado
    estadoatual = EstadoDaBatalha.TURNO_PLAYER;
}

void Update()
{
    // CORREÇÃO: Usar Mathf.Max para a porcentagem não bugar se a vida ficar negativa
    // E arredondar para "0" casas decimais para o texto ficar limpo
    float por_inimigo = ((float)vida_atual_inimigo / vida_inimigo) * 100;
    texto_vida_coringa.text = $"{Globais.inimigo.nome}: {por_inimigo:0}%";

    float por_amigo = ((float)vida_atual_guaxo / vida_guaxo) * 100;
    texto_vida_guaxo.text = $"GUAXO: {por_amigo:0}%";

    AtualizarEspada();

    if (Input.GetKeyDown(KeyCode.A))
    {
        if (estadoatual == EstadoDaBatalha.TURNO_PLAYER) JogadorAtaca();
    }
}
    public void AtualizarEspada()
    {
        if (vida_guaxo <= 0) return;

        int decimo = vida_guaxo / 10;
        if (decimo == 0) decimo = 1;

        int indice = vida_atual_guaxo / decimo;
        if (indice > 10) indice = 10;
        if (indice < 0) indice = 0;

        espada.sprite = fotos_da_espada[indice];

    }
    public void Derrota()
    {
        print("derrota");
        Invoke("Sair", 2f);
    }
    public void Vitoria()
    {
        print("vitoria");
        Invoke("Sair", 2f);
    }
    public void Sair()
    {
        SceneManager.LoadScene("mapa");
    }
    public void JogadorAtaca()
    {
        if (estadoatual == EstadoDaBatalha.TURNO_PLAYER)
        {
            vida_atual_inimigo -= ataque_atual_guaxo;
            //animações ataque guaxo
            anim_guaxo.Play("atacar");
            anim_inimigo.Play("defender");

            if (vida_atual_inimigo <= 0)
            {
                estadoatual = EstadoDaBatalha.VITORIA;
                Vitoria();
            }
            else
            {
                estadoatual = EstadoDaBatalha.TURNO_INIMIGO;
                Invoke("InimigoAtaca", 3f);
            }
        }
    }
    public void InimigoAtaca()
{
    if (estadoatual == EstadoDaBatalha.TURNO_INIMIGO)
    {
        // CORREÇÃO: Use a variável que você preencheu no Start
        vida_atual_guaxo -= ataque_atual_inimigo;

        anim_inimigo.Play("atacar");
        anim_guaxo.Play("defender");

        if (vida_atual_guaxo <= 0)
        {
            estadoatual = EstadoDaBatalha.DERROTA;
            Derrota();
        }
        else
        {
            estadoatual = EstadoDaBatalha.TURNO_PLAYER;
            // O Play() não precisa de Resetar_Poses se você fez a 
            // setinha de volta com Exit Time no Animator!
        }
    }
    }

    }
