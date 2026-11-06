using UnityEngine;
using UnityEngine.UI;

public class CardPreviewController : MonoBehaviour
{
    [Header("Opcional - configure no Inspector")]
    public GameObject previewPanel;
    public Image previewImage;
    public Canvas canvasRoot;
    [Range(0.7f, 0.98f)]
    public float screenCoverage = 0.92f;

    private Image backgroundImage;

    void Awake()
    {
        if (previewPanel != null)
            previewPanel.SetActive(false);
    }

    public void Show(Sprite cardSprite)
    {
        if (cardSprite == null)
        {
            Debug.LogWarning("[PREVIA] A carta selecionada não possui imagem.");
            return;
        }

        EnsurePreviewCreated();
        if (previewPanel == null || previewImage == null)
            return;

        previewImage.sprite = cardSprite;
        previewImage.preserveAspect = true;
        previewPanel.SetActive(true);
        Canvas.ForceUpdateCanvases();
        ResizePreview(cardSprite);
        previewPanel.transform.SetAsLastSibling();
    }

    public void Hide()
    {
        if (previewPanel != null)
            previewPanel.SetActive(false);
    }

    public bool IsVisible()
    {
        return previewPanel != null && previewPanel.activeSelf;
    }

    private void EnsurePreviewCreated()
    {
        if (previewPanel != null && previewImage != null)
            return;

        Canvas canvas = canvasRoot != null ? canvasRoot : GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[PREVIA] Não foi encontrado um Canvas para criar a pré-visualização.");
            return;
        }

        if (previewPanel == null)
        {
            previewPanel = new GameObject("CardPreviewPanel", typeof(RectTransform), typeof(Image), typeof(Canvas));
            previewPanel.transform.SetParent(null, false);

            RectTransform panelRect = previewPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            panelRect.localScale = Vector3.one;

            backgroundImage = previewPanel.GetComponent<Image>();
            backgroundImage.color = new Color(0f, 0f, 0f, 0.75f);

            Canvas previewCanvas = previewPanel.GetComponent<Canvas>();
            previewCanvas.overrideSorting = true;
            previewCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            previewCanvas.sortingOrder = short.MaxValue;
        }

        if (previewImage == null)
        {
            GameObject imageObject = new GameObject("CardPreviewImage", typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(previewPanel.transform, false);
            previewImage = imageObject.GetComponent<Image>();

            RectTransform imageRect = previewImage.rectTransform;
            imageRect.anchorMin = new Vector2(0.5f, 0.5f);
            imageRect.anchorMax = new Vector2(0.5f, 0.5f);
            imageRect.pivot = new Vector2(0.5f, 0.5f);
            imageRect.anchoredPosition = Vector2.zero;
            imageRect.localScale = Vector3.one;
        }
    }

    private void ResizePreview(Sprite cardSprite)
    {
        RectTransform panelRect = previewPanel.GetComponent<RectTransform>();
        RectTransform imageRect = previewImage.rectTransform;
        float availableWidth = panelRect.rect.width * screenCoverage;
        float availableHeight = panelRect.rect.height * screenCoverage;
        float aspect = cardSprite.rect.width / cardSprite.rect.height;

        float width = availableWidth;
        float height = width / aspect;
        if (height > availableHeight)
        {
            height = availableHeight;
            width = height * aspect;
        }

        imageRect.sizeDelta = new Vector2(width, height);
    }
}
