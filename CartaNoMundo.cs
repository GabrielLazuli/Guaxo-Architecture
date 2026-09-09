// CartaNoMundo.cs
// Coloque este script num GameObject no mapa.
// Quando o player colidir, a carta é adicionada ao deck global e o objeto some.
using UnityEngine;

public class CartaNoMundo : MonoBehaviour
{
    [Tooltip("Arraste o asset CartaDados aqui no Inspector")]
    public CartaDados carta;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (carta == null) { Debug.LogWarning("[CARTA NO MUNDO] Nenhuma carta atribuída!"); return; }

        Globais.deckPlayer.Add(carta);
        Debug.Log($"[CARTA COLETADA] '{carta.nome}' adicionada ao deck! Total: {Globais.deckPlayer.Count} cartas.");

        gameObject.SetActive(false); // ou Destroy(gameObject)
    }
}
