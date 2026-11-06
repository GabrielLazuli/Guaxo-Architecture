// Globais.cs
// Dados persistidos entre cenas.
using System.Collections.Generic;
using UnityEngine;

public static class Globais
{
    public static DadosInimigo inimigo;
    public static Sprite fotoCenario;

    // Deck do player — cartas coletadas no mapa
    // Persiste entre cenas; nunca se perde ao trocar de cena
    public static List<CartaDados> deckPlayer = new List<CartaDados>();
}
