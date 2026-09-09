// dados_inimigos.cs
// ScriptableObject do inimigo — agora inclui o deck de cartas dele.
using UnityEngine;

[CreateAssetMenu(fileName = "NovoInimigo", menuName = "RPG/Inimigo")]
public class DadosInimigo : ScriptableObject
{
    [Header("Identidade")]
    public string nome;
    public Sprite spriteCombate;
    public RuntimeAnimatorController animatorInimigo;

    [Header("Stats")]
    public int vidaMaxima = 30;
    public int ataque     = 2;      // mantido para compatibilidade com ataque legado (tecla A)

    [Header("Deck de Cartas")]
    [Tooltip("Arraste aqui os assets CartaDados que este inimigo vai usar na batalha")]
    public CartaDados[] deck;       // você monta direto no Inspector, por inimigo
}
