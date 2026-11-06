using UnityEngine;

[ExecuteInEditMode]
public class CardHandLayout : MonoBehaviour
{
    public float spacing = 100f;
    public float curveHeight = 30f;
    public float maxRotation = 15f;
    public int selectedIndex = 0;
    public float selectedOffset = 35f;
    public float selectionSmoothness = 12f;

    void Awake()
    {
        Canvas cardsCanvas = GetComponent<Canvas>();
        if (cardsCanvas == null)
            cardsCanvas = gameObject.AddComponent<Canvas>();

        cardsCanvas.overrideSorting = true;
        cardsCanvas.sortingLayerName = "New Layer 3";
        cardsCanvas.sortingOrder = 10;
    }

    void Update()
    {
        int cardCount = transform.childCount;
        if (cardCount == 0) return;

        selectedIndex = Mathf.Clamp(selectedIndex, 0, cardCount - 1);

        for (int i = 0; i < cardCount; i++)
        {
            Transform card = transform.GetChild(i);
            
            // Centraliza se houver apenas 1 carta
            if (cardCount == 1)
            {
                float selectedY = i == selectedIndex ? selectedOffset : 0f;
                Vector3 singleCardPosition = new Vector3(0f, selectedY, 0f);
                card.localPosition = Vector3.Lerp(card.localPosition, singleCardPosition,
                    1f - Mathf.Exp(-selectionSmoothness * Time.deltaTime));
                card.localEulerAngles = Vector3.zero;
                continue;
            }

            // Normaliza a posição entre -1 (esquerda) e 1 (direita)
            float normalizedPosition = (2f * i / (cardCount - 1)) - 1f; 
            
            // Calcula o arco parabólico
            float posX = normalizedPosition * spacing * (cardCount / 2f);
            float posY = (1 - (normalizedPosition * normalizedPosition)) * curveHeight;
            float rotZ = -normalizedPosition * maxRotation;

            Vector3 targetPosition = new Vector3(posX, posY + (i == selectedIndex ? selectedOffset : 0f), 0);
            card.localPosition = Vector3.Lerp(card.localPosition, targetPosition,
                1f - Mathf.Exp(-selectionSmoothness * Time.deltaTime));
            card.localEulerAngles = new Vector3(0, 0, rotZ);
        }
    }
}