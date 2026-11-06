// CartaDados.cs
// ScriptableObject que representa uma carta.
// Crie via: botão direito no Project > RPG > Carta
using UnityEngine;

[CreateAssetMenu(fileName = "NovaCarta", menuName = "RPG/Carta")]
public class CartaDados : ScriptableObject
{
    [Header("Identidade")]
    public string nome;
    public Sprite imagem;
    public Classe classe;
    public int custo;

    [Header("Efeitos")]
    public int dano;
    public int cura;
    public int escudo;

    [Header("Marcadores — aplica no alvo")]
    public Marcador aplicaMarcador;
    public int qtdMarcador;

    [Header("Marcadores — consome do alvo para bônus")]
    public Marcador consumeMarcador;
    public int bonusDano;
    public int bonusCura;
}
