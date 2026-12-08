using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: crea y controla menú principal, pausa, controles y selección visual.
     * Qué modificar: ShellState define qué pantalla está activa; Time.timeScale=0 congela el
     * gameplay durante menús y =1 lo reanuda. Cambiar sortingOrder altera qué UI queda encima.
     * Los métodos de botones son públicos porque Unity los invoca desde eventos de interfaz.
     */
    /// <summary>
    /// Controla la portada principal y el menú de pausa del juego.
    /// La interfaz se genera en tiempo de ejecución para conservar las escenas existentes.
    /// </summary>
    public sealed class GameShellController : MonoBehaviour
    {
        public enum ShellState
        {
            Title,
            Playing,
            Paused
        }

        private static readonly Color StoneDark = new Color32(13, 25, 32, 255);
        private static readonly Color StonePanel = new Color32(28, 45, 51, 246);
        private static readonly Color StoneRaised = new Color32(48, 68, 70, 255);
        private static readonly Color Gold = new Color32(234, 181, 64, 255);
        private static readonly Color GoldBright = new Color32(255, 215, 112, 255);
        private static readonly Color Terracotta = new Color32(181, 83, 51, 255);
        private static readonly Color Sand = new Color32(239, 225, 190, 255);
        private static readonly Color MutedSand = new Color32(190, 181, 157, 255);

        private readonly List<Canvas> gameplayCanvases = new List<Canvas>();

        private Canvas shellCanvas;
        private GameObject titlePanel;
        private GameObject pausePanel;
        private GameObject controlsPanel;
        private GameObject characterPanel;
        private Button[] characterButtons;
        private Button titleFirstButton;
        private Button pauseFirstButton;
        private Button controlsBackButton;
        private ShellState state = ShellState.Playing;

        public ShellState CurrentState => state;
        public bool IsPaused => state == ShellState.Paused;

        private void Awake()
        {
            GameAudioManager.EnsureExists();
            RememberGameplayCanvases();
            BuildShell();
            EnsureEventSystem();
        }

        private IEnumerator Start()
        {
            yield return null;

            if (SceneManager.GetActiveScene().name == "MainScene")
            {
                ShowTitle();
            }
            else
            {
                BeginGame();
            }
        }

        private void Update()
        {
            if (!PausePressed()) return;

            if (state == ShellState.Playing && CanPause())
            {
                PauseGame();
            }
            else if (state == ShellState.Paused)
            {
                ResumeGame();
            }
            else if ((controlsPanel != null && controlsPanel.activeSelf) ||
                     (characterPanel != null && characterPanel.activeSelf))
            {
                ShowTitle();
            }
        }

        public void ShowTitle()
        {
            state = ShellState.Title;
            Time.timeScale = 0f;
            GameAudioManager.SetPaused(true);
            SetGameplayCanvasVisibility(false);
            titlePanel.SetActive(true);
            pausePanel.SetActive(false);
            controlsPanel.SetActive(false);
            characterPanel.SetActive(false);
            ShowCursor();
            Select(titleFirstButton);
        }

        public void BeginGame()
        {
            state = ShellState.Playing;
            Time.timeScale = 1f;
            GameAudioManager.SetPaused(false);
            SetGameplayCanvasVisibility(true);
            titlePanel.SetActive(false);
            pausePanel.SetActive(false);
            controlsPanel.SetActive(false);
            characterPanel.SetActive(false);
            EventSystem.current?.SetSelectedGameObject(null);
            HideCursor();
        }

        public void PauseGame()
        {
            if (!CanPause()) return;

            state = ShellState.Paused;
            Time.timeScale = 0f;
            GameAudioManager.SetPaused(true);
            titlePanel.SetActive(false);
            controlsPanel.SetActive(false);
            pausePanel.SetActive(true);
            ShowCursor();
            Select(pauseFirstButton);
        }

        public void ResumeGame()
        {
            BeginGame();
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0)
            {
                SceneManager.LoadScene(scene.buildIndex);
            }
            else
            {
                SceneManager.LoadScene(scene.name);
            }
        }

        public void ReturnToTitle()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainScene");
        }

        public void ShowControls()
        {
            titlePanel.SetActive(false);
            pausePanel.SetActive(false);
            controlsPanel.SetActive(true);
            ShowCursor();
            Select(controlsBackButton);
        }

        public void ShowCharacterSelect()
        {
            titlePanel.SetActive(false);
            characterPanel.SetActive(true);
            ShowCursor();
            Select(characterButtons[CharacterSelector.Selected]);
        }

        public void ChooseCharacter(int index)
        {
            CharacterSelector.Choose(index);
            BeginGame();
        }

        public void QuitGame()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private bool CanPause()
        {
            GameManager manager = GameManager.Instance;
            return manager == null || (!manager.IsGameOver && !manager.IsLevelComplete);
        }

        private void RememberGameplayCanvases()
        {
            gameplayCanvases.Clear();
            Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include);
            foreach (Canvas canvas in canvases)
            {
                if (canvas != null)
                {
                    gameplayCanvases.Add(canvas);
                }
            }
        }

        private void SetGameplayCanvasVisibility(bool visible)
        {
            foreach (Canvas canvas in gameplayCanvases)
            {
                if (canvas != null)
                {
                    canvas.enabled = visible;
                }
            }
        }

        private void BuildShell()
        {
            GameObject canvasObject = new GameObject("GameShellCanvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);

            shellCanvas = canvasObject.GetComponent<Canvas>();
            shellCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            shellCanvas.sortingOrder = 2000;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            titlePanel = BuildTitlePanel(canvasObject.transform);
            pausePanel = BuildPausePanel(canvasObject.transform);
            controlsPanel = BuildControlsPanel(canvasObject.transform);
            characterPanel = BuildCharacterPanel(canvasObject.transform);

            titlePanel.SetActive(false);
            pausePanel.SetActive(false);
            controlsPanel.SetActive(false);
            characterPanel.SetActive(false);
        }

        private GameObject BuildTitlePanel(Transform parent)
        {
            GameObject root = CreatePanel("TitleMenu", parent, Stretch(), new Color(StoneDark.r, StoneDark.g, StoneDark.b, 0.72f));

            GameObject accentBand = CreatePanel("SunsetBand", root.transform,
                Anchored(new Vector2(0f, 0f), new Vector2(0.012f, 1f), Vector2.zero, Vector2.zero), Terracotta);
            accentBand.GetComponent<Image>().raycastTarget = false;

            GameObject card = CreatePanel("MenuCard", root.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(680f, 820f), Vector2.zero), StonePanel);
            AddOutline(card, Gold, new Vector2(3f, -3f));

            CreateChakanaMark(card.transform, new Vector2(0f, 290f));
            CreateText("Eyebrow", card.transform, "AVENTURA EN EL ALTIPLANO", 22f, FontStyles.Bold,
                GoldBright, TextAlignmentOptions.Center, new Vector2(0f, 212f), new Vector2(560f, 48f));
            CreateText("GameTitle", card.transform, "EL MISTERIO\nDE TIWANAKU", 60f, FontStyles.Bold,
                Sand, TextAlignmentOptions.Center, new Vector2(0f, 112f), new Vector2(590f, 150f));
            CreateText("Tagline", card.transform, "Recupera las chakanas y despierta\nlos secretos de la Puerta del Sol.", 28f,
                FontStyles.Normal, MutedSand, TextAlignmentOptions.Center, new Vector2(0f, 12f), new Vector2(560f, 82f));

            titleFirstButton = CreateButton("PlayButton", card.transform, "JUGAR", new Vector2(0f, -105f), ShowCharacterSelect, true);
            CreateButton("ControlsButton", card.transform, "CONTROLES", new Vector2(0f, -205f), ShowControls, false);
            CreateButton("QuitButton", card.transform, "SALIR", new Vector2(0f, -305f), QuitGame, false);

            CreateText("Footer", root.transform, "WASD / FLECHAS  ·  ESPACIO PARA SALTAR  ·  ESC PARA PAUSAR", 21f,
                FontStyles.Bold, new Color(Sand.r, Sand.g, Sand.b, 0.72f), TextAlignmentOptions.Center,
                new Vector2(0f, 42f), new Vector2(1050f, 38f), new Vector2(0.5f, 0f));

            return root;
        }

        private GameObject BuildPausePanel(Transform parent)
        {
            GameObject root = CreatePanel("PauseMenu", parent, Stretch(), new Color(StoneDark.r, StoneDark.g, StoneDark.b, 0.78f));
            GameObject card = CreatePanel("PauseCard", root.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(620f, 690f), Vector2.zero), StonePanel);
            AddOutline(card, Gold, new Vector2(3f, -3f));

            CreateChakanaMark(card.transform, new Vector2(0f, 238f), 0.72f);
            CreateText("PauseTitle", card.transform, "PAUSA", 58f, FontStyles.Bold, Sand,
                TextAlignmentOptions.Center, new Vector2(0f, 130f), new Vector2(520f, 85f));
            CreateText("PauseSubtitle", card.transform, "El tiempo espera entre las piedras.", 23f,
                FontStyles.Italic, MutedSand, TextAlignmentOptions.Center, new Vector2(0f, 72f), new Vector2(520f, 44f));

            pauseFirstButton = CreateButton("ResumeButton", card.transform, "CONTINUAR", new Vector2(0f, -35f), ResumeGame, true);
            CreateButton("RestartButton", card.transform, "REINICIAR NIVEL", new Vector2(0f, -140f), RestartLevel, false);
            CreateButton("TitleButton", card.transform, "MENÚ PRINCIPAL", new Vector2(0f, -245f), ReturnToTitle, false);
            return root;
        }

        private GameObject BuildControlsPanel(Transform parent)
        {
            GameObject root = CreatePanel("ControlsMenu", parent, Stretch(), new Color(StoneDark.r, StoneDark.g, StoneDark.b, 0.82f));
            GameObject card = CreatePanel("ControlsCard", root.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(820f, 760f), Vector2.zero), StonePanel);
            AddOutline(card, Gold, new Vector2(3f, -3f));

            CreateText("ControlsTitle", card.transform, "CONTROLES", 54f, FontStyles.Bold, Sand,
                TextAlignmentOptions.Center, new Vector2(0f, 276f), new Vector2(700f, 82f));
            CreateText("MovementLabel", card.transform, "MOVIMIENTO", 22f, FontStyles.Bold, GoldBright,
                TextAlignmentOptions.Left, new Vector2(-240f, 165f), new Vector2(240f, 40f));
            CreateText("MovementValue", card.transform, "WASD  /  FLECHAS\nStick izquierdo", 28f, FontStyles.Normal, Sand,
                TextAlignmentOptions.Left, new Vector2(135f, 142f), new Vector2(430f, 90f));
            CreateDivider(card.transform, 80f);
            CreateText("JumpLabel", card.transform, "SALTAR", 22f, FontStyles.Bold, GoldBright,
                TextAlignmentOptions.Left, new Vector2(-240f, 28f), new Vector2(240f, 40f));
            CreateText("JumpValue", card.transform, "ESPACIO  /  BOTÓN SUR", 28f, FontStyles.Normal, Sand,
                TextAlignmentOptions.Left, new Vector2(135f, 28f), new Vector2(430f, 55f));
            CreateDivider(card.transform, -40f);
            CreateText("PuzzleLabel", card.transform, "ACERTIJOS", 22f, FontStyles.Bold, GoldBright,
                TextAlignmentOptions.Left, new Vector2(-240f, -95f), new Vector2(240f, 40f));
            CreateText("PuzzleValue", card.transform, "E para interactuar\nRatón para elegir símbolos", 28f, FontStyles.Normal, Sand,
                TextAlignmentOptions.Left, new Vector2(135f, -118f), new Vector2(430f, 90f));

            controlsBackButton = CreateButton("BackButton", card.transform, "VOLVER", new Vector2(0f, -278f), ShowTitle, true);
            return root;
        }

        private GameObject BuildCharacterPanel(Transform parent)
        {
            GameObject root = CreatePanel("CharacterMenu", parent, Stretch(), new Color(StoneDark.r, StoneDark.g, StoneDark.b, 0.82f));
            GameObject card = CreatePanel("CharacterCard", root.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(1000f, 960f), Vector2.zero), StonePanel);
            AddOutline(card, Gold, new Vector2(3f, -3f));

            CreateText("CharacterTitle", card.transform, "ELIGE TU PERSONAJE", 50f, FontStyles.Bold, Sand,
                TextAlignmentOptions.Center, new Vector2(0f, 410f), new Vector2(900f, 80f));

            characterButtons = new Button[CharacterSelector.Names.Length];
            for (int i = 0; i < characterButtons.Length; i++)
            {
                characterButtons[i] = CreateCharacterButton(card.transform, i,
                    new Vector2((i - (characterButtons.Length - 1) * 0.5f) * 420f, 35f));
            }

            CreateButton("CharacterBackButton", card.transform, "VOLVER", new Vector2(0f, -405f), ShowTitle, false);
            return root;
        }

        private Button CreateCharacterButton(Transform parent, int index, Vector2 position)
        {
            string characterName = CharacterSelector.Names[index];
            GameObject tile = CreatePanel(characterName + "Button", parent,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(380f, 650f), position), Color.white);
            AddOutline(tile, Gold, new Vector2(3f, -3f));

            Button button = tile.AddComponent<Button>();
            button.targetGraphic = tile.GetComponent<Image>();
            ColorBlock colors = button.colors;
            colors.normalColor = StoneRaised;
            colors.highlightedColor = Terracotta;
            colors.selectedColor = Terracotta;
            colors.pressedColor = Terracotta * 0.8f;
            colors.fadeDuration = 0.16f;
            button.colors = colors;
            button.onClick.AddListener(() => GameAudioManager.Play(GameAudioManager.Cue.UiConfirm));
            button.onClick.AddListener(() => ChooseCharacter(index));

            // Retrato en Assets/Resources/Characters
            GameObject portrait = new GameObject("Portrait", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            portrait.transform.SetParent(tile.transform, false);
            ApplyRect(portrait.GetComponent<RectTransform>(),
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(370f, 538f), new Vector2(0f, 32f)));
            RawImage image = portrait.GetComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>("Characters/" + characterName);
            image.enabled = image.texture != null;
            image.raycastTarget = false;

            CreateText("Name", tile.transform, characterName.ToUpperInvariant(), 34f, FontStyles.Bold, Sand,
                TextAlignmentOptions.Center, new Vector2(0f, -284f), new Vector2(340f, 50f));
            return button;
        }

        private Button CreateButton(string name, Transform parent, string label, Vector2 position,
            UnityEngine.Events.UnityAction action, bool primary)
        {
            Color normal = primary ? Terracotta : StoneRaised;

            GameObject buttonObject = CreatePanel(name, parent,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(480f, 76f), position), normal);
            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = buttonObject.GetComponent<Image>();
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = primary
                ? new Color(1.12f, 1.12f, 1.12f, 1f)
                : new Color(1.22f, 1.22f, 1.22f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.disabledColor = new Color(0.42f, 0.42f, 0.42f, 0.65f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.16f;
            button.colors = colors;
            button.onClick.AddListener(() => GameAudioManager.Play(GameAudioManager.Cue.UiConfirm));
            button.onClick.AddListener(action);
            AddOutline(buttonObject, primary ? GoldBright : Gold, new Vector2(2f, -2f));

            TextMeshProUGUI text = CreateText("Label", buttonObject.transform, label, 28f, FontStyles.Bold,
                Sand, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, Vector2.one * 0.5f, true);
            text.raycastTarget = false;
            return button;
        }

        private static GameObject CreatePanel(string name, Transform parent, RectSpec spec, Color color)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            gameObject.transform.SetParent(parent, false);
            ApplyRect(gameObject.GetComponent<RectTransform>(), spec);
            Image image = gameObject.GetComponent<Image>();
            image.color = color;
            return gameObject;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string value, float size,
            FontStyles style, Color color, TextAlignmentOptions alignment, Vector2 position, Vector2 dimensions,
            Vector2? anchor = null, bool stretch = false)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            gameObject.transform.SetParent(parent, false);
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            if (stretch)
            {
                ApplyRect(rect, Stretch());
            }
            else
            {
                Vector2 resolvedAnchor = anchor ?? Vector2.one * 0.5f;
                ApplyRect(rect, Anchored(resolvedAnchor, resolvedAnchor, dimensions, position));
            }

            TextMeshProUGUI text = gameObject.GetComponent<TextMeshProUGUI>();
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

        private static void CreateChakanaMark(Transform parent, Vector2 position, float scale = 1f)
        {
            GameObject mark = new GameObject("ChakanaMark", typeof(RectTransform));
            mark.transform.SetParent(parent, false);
            ApplyRect(mark.GetComponent<RectTransform>(),
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(150f, 150f) * scale, position));

            CreatePanel("Vertical", mark.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(42f, 138f) * scale, Vector2.zero), Gold);
            CreatePanel("Horizontal", mark.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(138f, 42f) * scale, Vector2.zero), Gold);
            CreatePanel("Core", mark.transform,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(62f, 62f) * scale, Vector2.zero), Terracotta);

            foreach (Image image in mark.GetComponentsInChildren<Image>())
            {
                image.raycastTarget = false;
            }
        }

        private static void CreateDivider(Transform parent, float y)
        {
            GameObject divider = CreatePanel("Divider", parent,
                Anchored(Vector2.one * 0.5f, Vector2.one * 0.5f, new Vector2(680f, 2f), new Vector2(0f, y)),
                new Color(Gold.r, Gold.g, Gold.b, 0.36f));
            divider.GetComponent<Image>().raycastTarget = false;
        }

        private static void AddOutline(GameObject target, Color color, Vector2 distance)
        {
            Outline outline = target.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = distance;
            outline.useGraphicAlpha = true;
        }

        private static void ApplyRect(RectTransform rect, RectSpec spec)
        {
            rect.anchorMin = spec.anchorMin;
            rect.anchorMax = spec.anchorMax;
            rect.pivot = spec.pivot;

            if (spec.anchorMin == spec.anchorMax)
            {
                rect.sizeDelta = spec.size;
                rect.anchoredPosition = spec.position;
            }
            else
            {
                rect.offsetMin = spec.offsetMin;
                rect.offsetMax = spec.offsetMax;
            }
        }

        private static RectSpec Stretch()
        {
            return new RectSpec
            {
                anchorMin = Vector2.zero,
                anchorMax = Vector2.one,
                pivot = Vector2.one * 0.5f,
                size = Vector2.zero,
                position = Vector2.zero,
                offsetMin = Vector2.zero,
                offsetMax = Vector2.zero
            };
        }

        private static RectSpec Anchored(Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Vector2 position)
        {
            return new RectSpec
            {
                anchorMin = anchorMin,
                anchorMax = anchorMax,
                pivot = Vector2.one * 0.5f,
                size = size,
                position = position,
                offsetMin = Vector2.zero,
                offsetMax = Vector2.zero
            };
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            eventSystem.AddComponent<StandaloneInputModule>();
#endif
        }

        private static void Select(Button button)
        {
            if (button == null || EventSystem.current == null) return;
            EventSystem.current.SetSelectedGameObject(button.gameObject);
        }

        private static void ShowCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private static void HideCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
        }

        private static bool PausePressed()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) return true;

            Gamepad gamepad = Gamepad.current;
            if (gamepad != null && gamepad.startButton.wasPressedThisFrame) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape)) return true;
#endif
            return false;
        }

        private struct RectSpec
        {
            public Vector2 anchorMin;
            public Vector2 anchorMax;
            public Vector2 pivot;
            public Vector2 size;
            public Vector2 position;
            public Vector2 offsetMin;
            public Vector2 offsetMax;
        }
    }
}
