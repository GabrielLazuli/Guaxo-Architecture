using UnityEngine;
using UnityEngine.SceneManagement;

public class Batalha : MonoBehaviour
{
    public DadosInimigo meusdados;
    public Sprite meuCenario;
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Salva a foto na "mochila" global antes de trocar de cena
            print("começou a batatalha");
            

            Globais.inimigo = meusdados;
            Globais.fotoCenario = meuCenario;
            
            SceneManager.LoadScene("_Recovery/0");
        }
    }
}