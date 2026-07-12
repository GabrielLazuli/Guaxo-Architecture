using UnityEngine;

[CreateAssetMenu(fileName = "NovoInimigo", menuName = "RPG/Inimigo")]
public class DadosInimigo : ScriptableObject
{
    public string nome;
    public Sprite spriteCombate;
    public RuntimeAnimatorController animatorInimigo; // O Animator do inimigo
    
    public int vidaMaxima = 100;
    public int ataque = 10;
}