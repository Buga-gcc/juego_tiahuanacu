using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: presenta transición entre niveles y créditos con estética ceremonial.
     * Qué modificar: duraciones cambian ritmo; colores/tamaños de elementos cambian jerarquía;
     * ReturnToTitle carga MainScene. Usa tiempo no escalado porque estas pantallas pausan juego.
     */
    /// <summary>
    /// Presentación ceremonial para el cambio de capítulo y los créditos finales.
    /// Se construye en tiempo de ejecución para mantener el mismo aspecto en ambas escenas.
    /// </summary>
    public sealed class CeremonialPresentationController : MonoBehaviour
    {
        private static readonly Color Night = new Color32(13, 20, 27, 255);
        private static readonly Color DeepStone = new Color32(29, 37, 43, 250);
        private static readonly Color RaisedStone = new Color32(48, 56, 60, 255);
        private static readonly Color Terracotta = new Color32(150, 66, 42, 255);
        private static readonly Color Gold = new Color32(208, 158, 62, 255);
        private static readonly Color GoldBright = new Color32(239, 194, 91, 255);
        private static readonly Color Sand = new Color32(244, 226, 184, 255);
        private static readonly Color MutedSand = new Color32(190, 173, 140, 255);

        private GameObject root;
        private CanvasGroup rootGroup;
        private GameObject transitionScreen;
        private CanvasGroup transitionContent;
        private TextMeshProUGUI transitionEyebrow;
        private TextMeshProUGUI transitionTitle;
        private TextMeshProUGUI transitionSubtitle;
        private TextMeshProUGUI transitionStat;
        private RectTransform progressLine;

        private GameObject creditsScreen;
        private CanvasGroup creditsContent;
        private RectTransform creditsCard;

        public IEnumerator PlayLevelTransition(int coins, int totalCoins, float completedHold, float nextHold)
        {
            EnsureBuilt();
            root.SetActive(true);
            transitionScreen.SetActive(true);
            creditsScreen.SetActive(false);
            rootGroup.alpha = 0f;
            transitionContent.alpha = 0f;
            transitionContent.transform.localScale = Vector3.one * 0.94f;

            transitionEyebrow.text = "CAPÍTULO I COMPLETADO";
            transitionTitle.text = "EL PRIMER SELLO\nHA SIDO ABIERTO";
            transitionSubtitle.text = "Las piedras de Tiwanaku respondieron a tu camino.";
            transitionStat.text = $"CHAKANAS RECUPERADAS   {coins} / {Mathf.Max(totalCoins, coins)}";
            progressLine.sizeDelta = new Vector2(0f, progressLine.sizeDelta.y);

            yield return Fade(rootGroup, 0f, 1f, 0.65f);
            yield return Reveal(transitionContent, 0.55f);
            yield return WaitRealtime(Mathf.Max(1.35f, completedHold));
            yield return Fade(transitionContent, 1f, 0f, 0.35f);

            transitionEyebrow.text = "EL VIAJE CONTINÚA";
            transitionTitle.text = "CAPÍTULO II";
            transitionSubtitle.text = "EL SANTUARIO DE LAS ALTURAS\nMás allá de la Puerta del Sol, el misterio aguarda.";
            transitionStat.text = "PREPARANDO EL CAMINO ANCESTRAL";
            transitionContent.transform.localScale = Vector3.one * 0.94f;
            yield return Reveal(transitionContent, 0.5f);
            yield return GrowLine(760f, 1.25f);
            yield return WaitRealtime(Mathf.Max(1.4f, nextHold - 1.25f));
            yield return Fade(rootGroup, 1f, 0f, 0.75f);
        }

        public void ShowCredits(int coins, int totalCoins)
        {
            EnsureBuilt();
            root.SetActive(true);
            transitionScreen.SetActive(false);
            creditsScreen.SetActive(true);
            rootGroup.alpha = 0f;
            creditsContent.alpha = 0f;
            creditsCard.anchoredPosition = new Vector2(0f, -42f);

            TextMeshProUGUI journey = FindText("JourneySummary");
            if (journey != null)
            {
                journey.text = $"AVENTURA COMPLETADA   ·   {coins} / {Mathf.Max(totalCoins, coins)} CHAKANAS";
            }

            StartCoroutine(RevealCredits());
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private IEnumerator RevealCredits()
        {
            yield return Fade(rootGroup, 0f, 1f, 0.8f);

            float elapsed = 0f;
            const float duration = 0.9f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Smooth(Mathf.Clamp01(elapsed / duration));
                creditsContent.alpha = k;
                creditsCard.anchoredPosition = Vector2.Lerp(new Vector2(0f, -42f), Vector2.zero, k);
                yield return null;
            }

            creditsContent.alpha = 1f;
            creditsCard.anchoredPosition = Vector2.zero;
        }

        private void EnsureBuilt()
        {
            if (root != null) return;

            root = new GameObject("CeremonialPresentation", typeof(RectTransform), typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster), typeof(CanvasGroup));
            root.transform.SetParent(transform, false);
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;

            UnityEngine.UI.CanvasScaler scaler = root.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            rootGroup = root.GetComponent<CanvasGroup>();

            CreatePanel("Backdrop", root.transform, Stretch(), Night);
            CreatePanel("TopBand", root.transform, Anchored(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(1920f, 14f), new Vector2(0f, -7f)), Terracotta);
            CreatePanel("BottomBand", root.transform, Anchored(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(1920f, 14f), new Vector2(0f, 7f)), Gold);

            BuildTransitionScreen();
            BuildCreditsScreen();
            root.SetActive(false);
        }

        private void BuildTransitionScreen()
        {
            transitionScreen = CreateEmpty("TransitionScreen", root.transform, Stretch());
            GameObject card = CreatePanel("TransitionStone", transitionScreen.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(1280f, 720f), Vector2.zero), DeepStone);
            AddOutline(card, Gold, new Vector2(3f, -3f));
            CreatePanel("InnerStone", card.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(1232f, 672f), Vector2.zero), RaisedStone);
            CreateCornerSteps(card.transform, 610f, 330f);
            CreateChakana(card.transform, new Vector2(0f, 254f));

            GameObject content = CreateEmpty("TransitionContent", card.transform, Stretch());
            transitionContent = content.AddComponent<CanvasGroup>();
            transitionEyebrow = CreateText("TransitionEyebrow", content.transform, string.Empty, 24f,
                FontStyles.Bold, GoldBright, TextAlignmentOptions.Center, new Vector2(0f, 174f), new Vector2(980f, 42f));
            transitionTitle = CreateText("TransitionTitle", content.transform, string.Empty, 66f,
                FontStyles.Bold, Sand, TextAlignmentOptions.Center, new Vector2(0f, 68f), new Vector2(1080f, 150f));
            transitionSubtitle = CreateText("TransitionSubtitle", content.transform, string.Empty, 28f,
                FontStyles.Normal, MutedSand, TextAlignmentOptions.Center, new Vector2(0f, -58f), new Vector2(980f, 100f));
            transitionStat = CreateText("TransitionStat", content.transform, string.Empty, 23f,
                FontStyles.Bold, GoldBright, TextAlignmentOptions.Center, new Vector2(0f, -166f), new Vector2(820f, 44f));

            GameObject lineTrack = CreatePanel("ProgressTrack", content.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(760f, 5f), new Vector2(0f, -226f)),
                new Color(Gold.r, Gold.g, Gold.b, 0.22f));
            GameObject line = CreatePanel("ProgressLine", lineTrack.transform,
                Anchored(new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 5f), Vector2.zero), GoldBright);
            progressLine = line.GetComponent<RectTransform>();
            progressLine.pivot = new Vector2(0f, 0.5f);
        }

        private void BuildCreditsScreen()
        {
            creditsScreen = CreateEmpty("CreditsScreen", root.transform, Stretch());
            GameObject card = CreatePanel("CreditsStone", creditsScreen.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(1450f, 910f), Vector2.zero), DeepStone);
            creditsCard = card.GetComponent<RectTransform>();
            AddOutline(card, Gold, new Vector2(3f, -3f));
            CreatePanel("CreditsInner", card.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(1402f, 862f), Vector2.zero), RaisedStone);
            CreateCornerSteps(card.transform, 695f, 425f);
            CreateChakana(card.transform, new Vector2(0f, 370f));

            GameObject content = CreateEmpty("CreditsContent", card.transform, Stretch());
            creditsContent = content.AddComponent<CanvasGroup>();
            CreateText("CreditsEyebrow", content.transform, "EL LEGADO CONTINÚA", 23f, FontStyles.Bold,
                GoldBright, TextAlignmentOptions.Center, new Vector2(0f, 302f), new Vector2(900f, 38f));
            CreateText("CreditsTitle", content.transform, "EL MISTERIO DE TIWANAKU", 55f, FontStyles.Bold,
                Sand, TextAlignmentOptions.Center, new Vector2(0f, 246f), new Vector2(1100f, 76f));
            CreateText("JourneySummary", content.transform, string.Empty, 20f, FontStyles.Bold,
                MutedSand, TextAlignmentOptions.Center, new Vector2(0f, 192f), new Vector2(900f, 34f));
            CreatePanel("CreditsDivider", content.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(820f, 3f), new Vector2(0f, 156f)), Gold);

            const string team =
                "<color=#EFC25B><b>CARLOS JAVIER CALLIZAYA ROSAS</b></color>\n" +
                "Director y coordinador del proyecto\n\n" +
                "<color=#EFC25B><b>MARIA BELEN TICONA QUISPE</b></color>\n" +
                "Diseño visual y escenarios 3D\n\n" +
                "<color=#EFC25B><b>JORGE RODRIGO VELEZ SOTO</b></color>\n" +
                "Programación y desarrollo del juego\n\n" +
                "<color=#EFC25B><b>ELIAS DANIEL BELTRAN SELAEZ</b></color>\n" +
                "Diseño de niveles y mecánicas\n\n" +
                "<color=#EFC25B><b>EDGAR GABRIEL CHOQUE CHAVEZ</b></color>\n" +
                "Pruebas, sonido y control de calidad";
            TextMeshProUGUI teamText = CreateText("TeamCredits", content.transform, team, 23f, FontStyles.Normal,
                Sand, TextAlignmentOptions.Center, new Vector2(0f, -70f), new Vector2(1180f, 430f));
            teamText.richText = true;
            teamText.lineSpacing = 4f;

            CreateText("CreditsThanks", content.transform,
                "GRACIAS POR RECORRER NUESTRA HISTORIA", 24f, FontStyles.Bold, GoldBright,
                TextAlignmentOptions.Center, new Vector2(0f, -306f), new Vector2(900f, 42f));
            CreateText("CreditsCourse", content.transform, "INF-263  ·  MULTIMEDIA", 18f, FontStyles.Normal,
                MutedSand, TextAlignmentOptions.Center, new Vector2(0f, -342f), new Vector2(600f, 30f));
            CreateButton("ReturnButton", content.transform, "VOLVER AL INICIO", new Vector2(0f, -392f), ReturnToTitle);
        }

        private void ReturnToTitle()
        {
            GameAudioManager.Play(GameAudioManager.Cue.UiConfirm);
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainScene");
        }

        private TextMeshProUGUI FindText(string objectName)
        {
            TextMeshProUGUI[] texts = root.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (TextMeshProUGUI text in texts)
            {
                if (text.name == objectName) return text;
            }
            return null;
        }

        private IEnumerator Reveal(CanvasGroup group, float duration)
        {
            group.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Smooth(Mathf.Clamp01(elapsed / duration));
                group.alpha = k;
                group.transform.localScale = Vector3.one * Mathf.Lerp(0.94f, 1f, k);
                yield return null;
            }
            group.alpha = 1f;
            group.transform.localScale = Vector3.one;
        }

        private IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
        {
            float elapsed = 0f;
            group.alpha = from;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(from, to, Smooth(Mathf.Clamp01(elapsed / duration)));
                yield return null;
            }
            group.alpha = to;
        }

        private IEnumerator GrowLine(float width, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float k = Smooth(Mathf.Clamp01(elapsed / duration));
                progressLine.sizeDelta = new Vector2(width * k, progressLine.sizeDelta.y);
                yield return null;
            }
        }

        private static IEnumerator WaitRealtime(float duration)
        {
            float end = Time.realtimeSinceStartup + duration;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        private static float Smooth(float value) => value * value * (3f - 2f * value);

        private static GameObject CreateEmpty(string name, Transform parent, RectSpec spec)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            ApplyRect(go.GetComponent<RectTransform>(), spec);
            return go;
        }

        private static GameObject CreatePanel(string name, Transform parent, RectSpec spec, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
            go.transform.SetParent(parent, false);
            ApplyRect(go.GetComponent<RectTransform>(), spec);
            UnityEngine.UI.Image image = go.GetComponent<UnityEngine.UI.Image>();
            image.color = color;
            image.raycastTarget = false;
            return go;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string value, float size,
            FontStyles style, Color color, TextAlignmentOptions alignment, Vector2 position, Vector2 dimensions)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            ApplyRect(go.GetComponent<RectTransform>(),
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, dimensions, position));
            TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
            text.text = value;
            text.font = TMP_Settings.defaultFontAsset;
            text.fontSize = size;
            text.fontStyle = style;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Truncate;
            text.raycastTarget = false;
            return text;
        }

        private static void CreateChakana(Transform parent, Vector2 position)
        {
            const float step = 18f;
            for (int row = -2; row <= 2; row++)
            {
                int halfWidth = 2 - Mathf.Abs(row);
                for (int column = -halfWidth; column <= halfWidth; column++)
                {
                    Vector2 cell = new Vector2(column * step, row * step);
                    CreatePanel("ChakanaStone", parent,
                        Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f,
                            new Vector2(16f, 16f), position + cell), GoldBright);
                }
            }
        }

        private static void CreateCornerSteps(Transform parent, float halfWidth, float halfHeight)
        {
            for (int xSign = -1; xSign <= 1; xSign += 2)
            {
                for (int ySign = -1; ySign <= 1; ySign += 2)
                {
                    for (int step = 0; step < 3; step++)
                    {
                        Vector2 position = new Vector2(
                            xSign * (halfWidth - 30f - step * 22f),
                            ySign * (halfHeight - 30f - step * 22f));
                        Color color = step == 1
                            ? new Color(Terracotta.r, Terracotta.g, Terracotta.b, 0.78f)
                            : new Color(Gold.r, Gold.g, Gold.b, 0.62f);
                        CreatePanel("CornerStep", parent,
                            Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(14f, 14f), position), color);
                    }
                }
            }
        }

        private static void CreateButton(string name, Transform parent, string label, Vector2 position,
            UnityEngine.Events.UnityAction action)
        {
            GameObject go = CreatePanel(name, parent,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(390f, 58f), position), Terracotta);
            UnityEngine.UI.Image image = go.GetComponent<UnityEngine.UI.Image>();
            image.raycastTarget = true;
            UnityEngine.UI.Button button = go.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;
            UnityEngine.UI.ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.16f, 1.16f, 1.16f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.fadeDuration = 0.16f;
            button.colors = colors;
            button.onClick.AddListener(action);
            TextMeshProUGUI text = CreateText("Label", go.transform, label, 22f, FontStyles.Bold, Sand,
                TextAlignmentOptions.Center, Vector2.zero, new Vector2(370f, 50f));
            text.raycastTarget = false;
            AddOutline(go, GoldBright, new Vector2(2f, -2f));
        }

        private static void AddOutline(GameObject target, Color color, Vector2 distance)
        {
            UnityEngine.UI.Outline outline = target.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = color;
            outline.effectDistance = distance;
            outline.useGraphicAlpha = true;
        }

        private static RectSpec Stretch() => new RectSpec(Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Vector2.one * 0.5f);

        private static RectSpec Anchored(Vector2 min, Vector2 max, Vector2 size, Vector2 position) =>
            new RectSpec(min, max, size, position, Vector2.one * 0.5f);

        private static void ApplyRect(RectTransform rect, RectSpec spec)
        {
            rect.anchorMin = spec.Min;
            rect.anchorMax = spec.Max;
            rect.pivot = spec.Pivot;
            rect.sizeDelta = spec.Size;
            rect.anchoredPosition = spec.Position;
            rect.localScale = Vector3.one;
        }

        private readonly struct RectSpec
        {
            public readonly Vector2 Min;
            public readonly Vector2 Max;
            public readonly Vector2 Size;
            public readonly Vector2 Position;
            public readonly Vector2 Pivot;

            public RectSpec(Vector2 min, Vector2 max, Vector2 size, Vector2 position, Vector2 pivot)
            {
                Min = min;
                Max = max;
                Size = size;
                Position = position;
                Pivot = pivot;
            }
        }
    }
}
