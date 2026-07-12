using UnityEngine;
using UnityEngine.UI; // Importante para o componente Image

public class GerenciadorDeCena : MonoBehaviour
{
    public Image foto_cenario;

    void Start()
    {
        // Verifica se temos uma foto salva e se o campo no Inspector foi preenchido
        if (Globais.fotoCenario != null && foto_cenario != null)
        {
            foto_cenario.sprite = Globais.fotoCenario;
        }
    }
}