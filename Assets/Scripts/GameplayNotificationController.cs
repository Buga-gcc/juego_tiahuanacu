using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: construye avisos temporales para checkpoint y escudo sin pausar juego.
     * Qué modificar: duration cambia permanencia; fadeIn/fadeOut cambian velocidad; sortingOrder
     * controla prioridad visual. Usa unscaledDeltaTime para animarse aunque el juego esté pausado.
     */
    /// <summary>Muestra avisos breves de gameplay sin detener la partida.</summary>
    public sealed class GameplayNotificationController : MonoBehaviour
    {
        private static GameplayNotificationController instance;
        private CanvasGroup canvasGroup;
        private RectTransform cardRect;
        private Image accentLine;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI subtitleText;
        private Coroutine animationRoutine;

        public static void Show(string title, string subtitle, Color accent, float duration = 2.2f)
        {
            EnsureExists().Present(title, subtitle, accent, duration);
        }

        private static GameplayNotificationController EnsureExists()
        {
            if (instance != null) return instance;
            GameplayNotificationController existing = FindAnyObjectByType<GameplayNotificationController>();
            if (existing != null) return instance = existing;
            return new GameObject("GameplayNotifications").AddComponent<GameplayNotificationController>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            BuildInterface();
        }

        private void BuildInterface()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 120;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject card = new GameObject("CeremonialNotice", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            card.transform.SetParent(transform, false);
            cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.76f);
            cardRect.pivot = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(720f, 132f);

            Image background = card.GetComponent<Image>();
            background.color = new Color(0.025f, 0.035f, 0.05f, 0.94f);
            background.raycastTarget = false;
            canvasGroup = card.GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            GameObject accentObject = new GameObject("Accent", typeof(RectTransform), typeof(Image));
            accentObject.transform.SetParent(card.transform, false);
            RectTransform accentRect = accentObject.GetComponent<RectTransform>();
            accentRect.anchorMin = new Vector2(0f, 0f);
            accentRect.anchorMax = new Vector2(0f, 1f);
            accentRect.pivot = new Vector2(0f, 0.5f);
            accentRect.sizeDelta = new Vector2(9f, 0f);
            accentLine = accentObject.GetComponent<Image>();
            accentLine.raycastTarget = false;

            titleText = CreateText(card.transform, "Title", 31f, FontStyles.Bold,
                new Vector2(32f, 64f), new Vector2(-58f, -13f));
            subtitleText = CreateText(card.transform, "Subtitle", 21f, FontStyles.Normal,
                new Vector2(32f, 12f), new Vector2(-58f, -65f));
            subtitleText.color = new Color(0.86f, 0.89f, 0.9f, 1f);
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, float size,
            FontStyles style, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }

        private void Present(string title, string subtitle, Color accent, float duration)
        {
            titleText.text = title;
            subtitleText.text = subtitle;
            accentLine.color = accent;
            titleText.color = Color.Lerp(accent, Color.white, 0.3f);
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            animationRoutine = StartCoroutine(Animate(Mathf.Max(1f, duration)));
        }

        private IEnumerator Animate(float duration)
        {
            const float fadeIn = 0.22f;
            const float fadeOut = 0.35f;
            float elapsed = 0f;
            while (elapsed < fadeIn)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / fadeIn));
                canvasGroup.alpha = t;
                cardRect.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, t);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(Mathf.Max(0f, duration - fadeIn - fadeOut));
            elapsed = 0f;
            while (elapsed < fadeOut)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeOut);
                yield return null;
            }

            canvasGroup.alpha = 0f;
            animationRoutine = null;
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }
    }
}
