using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: estado central de la partida: chakanas, escudo, vidas, puzzles,
     * puerta final, victoria, derrota, transición de nivel, créditos y reinicio.
     * Qué modificar: chakanasPerShield cambia economía del escudo; completedDuration y
     * nextLevelDuration cambian la transición; CanCompleteLevel define la regla de victoria.
     * Es Singleton: los demás scripts usan GameManager.Instance para hablar con él.
     */
    /// <summary>
    /// Administrador central del juego (GameManager).
    /// Controla la puntuación de chakanas, las vidas del jugador, la pantalla Game Over,
    /// el mensaje de victoria y el reinicio de la partida.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Puntuación de Chakanas")]
        [Tooltip("Cantidad actual de chakanas recogidas.")]
        [SerializeField] private int currentCoins = 0;

        [Tooltip("Total de chakanas existentes en el nivel. Si es 0, se calcula automáticamente al iniciar.")]
        [SerializeField] private int totalCoins = 0;

        [Header("Utilidad de Chakanas")]
        [Tooltip("Chakanas necesarias para obtener un escudo ceremonial de un solo golpe.")]
        [SerializeField] private int chakanasPerShield = 5;
        [SerializeField] private int shieldCharge = 0;
        [SerializeField] private bool hasCeremonialShield;

        [Header("Vidas del Jugador")]
        [Tooltip("Vidas restantes del jugador.")]
        [SerializeField] private int currentLives = 3;

        [Header("Interfaz de Usuario")]
        [Tooltip("Texto (UI clásica) para mostrar la puntuación de chakanas.")]
        [SerializeField] private Text scoreText;

        [Tooltip("Texto (UI clásica) para mostrar las vidas restantes.")]
        [SerializeField] private Text livesText;

        [Tooltip("Texto opcional de TextMeshPro para las chakanas.")]
#pragma warning disable 0649 // Se asigna desde el Inspector
        [SerializeField] private TextMeshProUGUI tmpScoreText;

        [Tooltip("Texto opcional de TextMeshPro para las vidas.")]
        [SerializeField] private TextMeshProUGUI tmpLivesText;
#pragma warning restore 0649

        [Header("Pantalla Game Over")]
        [Tooltip("Panel emergente que se muestra al perder todas las vidas.")]
        [SerializeField] private GameObject gameOverPanel;

        [Tooltip("Botón para reiniciar la partida desde la pantalla de Game Over.")]
        [SerializeField] private Button restartButton;

        [Header("Mensajes de Victoria")]
        [Tooltip("Banner que se muestra al recuperar todas las chakanas.")]
        [SerializeField] private GameObject victoryMessage;

        [Header("Pantalla de Nivel Completado")]
        [Tooltip("Panel que se muestra al abrir la Puerta del Sol.")]
        [SerializeField] private GameObject levelCompletePanel;

        [Tooltip("Botón de reinicio de la pantalla de nivel completado.")]
        [SerializeField] private Button levelCompleteRestartButton;

        [Tooltip("Texto con el resumen de chakanas al completar el nivel.")]
        [SerializeField] private Text levelCompleteCoinsText;
        [Header("Créditos finales")]
        [SerializeField] private GameObject creditsPanel;

        [Header("Reinicio Rápido")]
        [Tooltip("Permite reiniciar con R/Enter (teclado) o Start/A (mando) tras el Game Over o al completar el nivel.")]
        [SerializeField] private bool allowKeyboardRestart = true;

        [Header("Condiciones de apertura del nivel")]
        [Tooltip("Puerta de piedra que bloquea el acceso a la meta.")]
        [SerializeField] private PuzzleGate finalGate;

        private PuzzleManager[] levelPuzzles;

        [Header("Transicion entre niveles")]
        [SerializeField] private GameObject transitionPanel;
        [SerializeField] private TMP_Text transitionText;
        [SerializeField] private float completedDuration = 2f;
        [SerializeField] private float nextLevelDuration = 3f;
        private bool isTransitioningLevel = false;
        private CeremonialPresentationController presentation;
        private bool isGameOver;
        private bool isLevelComplete;
        private bool hasWon;

        public int CurrentCoins => currentCoins;
        public int TotalCoins => totalCoins;
        public int CurrentLives => currentLives;
        public int ShieldCharge => shieldCharge;
        public int ChakanasPerShield => chakanasPerShield;
        public bool HasCeremonialShield => hasCeremonialShield;
        public bool IsGameOver => isGameOver;
        public bool IsLevelComplete => isLevelComplete;
        public bool HasWon => hasWon;
        public bool AllCoinsCollected =>
    totalCoins > 0 && currentCoins >= totalCoins;

        public bool AllPuzzlesSolved
        {
            get
            {
                if (levelPuzzles == null || levelPuzzles.Length == 0)
                    return false;

                foreach (PuzzleManager puzzle in levelPuzzles)
                {
                    if (puzzle == null || !puzzle.IsSolved)
                        return false;
                }

                return true;
            }
        }

        public bool CanCompleteLevel =>
            AllCoinsCollected || AllPuzzlesSolved;

        private void Awake()
        {
            // Patrón Singleton para acceso global
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            presentation = gameObject.GetComponent<CeremonialPresentationController>();
            if (presentation == null)
            {
                presentation = gameObject.AddComponent<CeremonialPresentationController>();
            }
        }

        private void Start()
        {
            Time.timeScale = 1.0f; // Asegurar tiempo normal al iniciar

            // Contabilizar automáticamente el total de chakanas si no se definió en el Inspector
            // Calcular automáticamente el total de chakanas del nivel
            CalculateTotalCoins();
            // Detectar todos los acertijos activos del nivel
            levelPuzzles = FindObjectsByType<PuzzleManager>(
                FindObjectsInactive.Exclude);

            Debug.Log(
                $"[GameManager] Acertijos del nivel: {levelPuzzles.Length}");

            if (victoryMessage != null)
            {
                victoryMessage.SetActive(false);
            }

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }

            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(false);
            }

            if (creditsPanel != null)
            {
                creditsPanel.SetActive(false);
            }

            RegisterRestartButtons();

            PrepareShieldHud();
            UpdateUI();
            UpdateLivesUI();
        }

        private void CalculateTotalCoins()
        {
            int sceneCoins = 0;
            int enemyCoins = 0;

            // Contabilizar las chakanas existentes en el escenario
            Coin[] coinsInScene = FindObjectsByType<Coin>(
                FindObjectsInactive.Exclude);

            foreach (Coin coin in coinsInScene)
            {
                sceneCoins += Mathf.Max(0, coin.CoinValue);
            }

            // Contabilizar las futuras recompensas de los enemigos
            Enemy[] enemiesInScene = FindObjectsByType<Enemy>(
                FindObjectsInactive.Exclude);

            foreach (Enemy enemy in enemiesInScene)
            {
                enemyCoins += enemy.RewardCoinValue;
            }

            // Total de chakanas disponibles en el nivel
            totalCoins = sceneCoins + enemyCoins;

            Debug.Log(
                $"[GameManager] Chakanas del escenario: {sceneCoins} | " +
                $"Recompensas de enemigos: {enemyCoins} | " +
                $"Total del nivel: {totalCoins}");
        }
        public void CheckGateConditions()
        {
            if (isGameOver || isLevelComplete) return;

            if (!CanCompleteLevel) return;

            if (finalGate == null)
            {
                Debug.LogWarning(
                    "[GameManager] No se ha asignado la puerta final.");
                return;
            }

            if (finalGate.IsOpen) return;

            finalGate.Open();
            GameAudioManager.Play(GameAudioManager.Cue.GateOpen);

            Debug.Log(
                "[GameManager] ¡Condición cumplida! Puerta abierta.");
        }
        private void Update()
        {
            if ((isGameOver || isLevelComplete) && allowKeyboardRestart && RestartRequested())
            {
                RestartGame();
            }
        }

        /// <summary>
        /// Añade puntos por cada chakana recogida y actualiza el HUD.
        /// </summary>
        public void AddCoin(int amount = 1)
        {
            if (amount <= 0) return;

            currentCoins += amount;
            AddShieldEnergy(amount);
            Debug.Log($"[GameManager] ¡Chakana recogida! Total: {currentCoins}/{totalCoins}");

            UpdateUI();

            if (AllCoinsCollected)
            {
                OnAllCoinsCollected();
            }

            CheckGateConditions();
        }

        private void AddShieldEnergy(int amount)
        {
            if (hasCeremonialShield) return;

            chakanasPerShield = Mathf.Max(1, chakanasPerShield);
            shieldCharge = Mathf.Min(chakanasPerShield, shieldCharge + amount);
            if (shieldCharge < chakanasPerShield) return;

            shieldCharge = 0;
            hasCeremonialShield = true;
            GameAudioManager.Play(GameAudioManager.Cue.ShieldEarned);
            GameplayNotificationController.Show(
                "ESCUDO CEREMONIAL OBTENIDO",
                "El próximo golpe será absorbido.",
                new Color(0.15f, 0.9f, 0.82f));
        }

        public bool TryConsumeCeremonialShield()
        {
            if (!hasCeremonialShield) return false;

            hasCeremonialShield = false;
            shieldCharge = 0;
            GameAudioManager.Play(GameAudioManager.Cue.ShieldBreak);
            GameplayNotificationController.Show(
                "ESCUDO ACTIVADO",
                "El golpe fue absorbido.",
                new Color(0.15f, 0.9f, 0.82f), 1.6f);
            UpdateUI();
            return true;
        }

        /// <summary>
        /// Actualiza las vidas del jugador y refresca el contador en pantalla.
        /// </summary>
        public void UpdateLives(int lives)
        {
            currentLives = Mathf.Max(0, lives);
            UpdateLivesUI();
        }

        /// <summary>
        /// Muestra la pantalla de Game Over y pausa la física del juego.
        /// </summary>
        public void GameOver()
        {
            if (isGameOver) return;
            isGameOver = true;

            GameAudioManager.Play(GameAudioManager.Cue.GameOver);

            Debug.Log("[GameManager] ¡Game Over activado!");

            if (victoryMessage != null)
            {
                victoryMessage.SetActive(false);
            }

            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(false);
            }

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            // Liberar el cursor para poder pulsar el botón de reinicio
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Time.timeScale = 0.0f; // Pausar juego
        }

        /// <summary>
        /// Finaliza el nivel al alcanzar la Puerta del Sol.
        /// Muestra el panel de nivel completado y congela la partida.
        /// </summary>

        public void LevelCompleted()
        {
            if (isLevelComplete || isGameOver) return;

            isLevelComplete = true;
            GameAudioManager.Play(GameAudioManager.Cue.Milestone);

            // TRANSICIÓN DE MAINSCENE A LEVEL2
            if (SceneManager.GetActiveScene().name == "MainScene")
            {
                Time.timeScale = 0f;
                StartCoroutine(TransitionToNextLevel());
                return;
            }

            // FINALIZACIÓN DEL SEGUNDO NIVEL: MOSTRAR CRÉDITOS
            if (SceneManager.GetActiveScene().name == "Level2")
            {
                Debug.Log("[GameManager] ¡Juego completado! Mostrando créditos.");

                if (victoryMessage != null)
                {
                    victoryMessage.SetActive(false);
                }

                if (levelCompletePanel != null)
                {
                    levelCompletePanel.SetActive(false);
                }

                if (creditsPanel != null) creditsPanel.SetActive(false);
                presentation.ShowCredits(currentCoins, totalCoins);

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                Time.timeScale = 0f;
                return;
            }

            // COMPORTAMIENTO ORIGINAL PARA OTROS NIVELES
            Debug.Log($"[GameManager] ¡Nivel completado! Chakanas: {currentCoins}/{totalCoins}");

            if (victoryMessage != null)
            {
                victoryMessage.SetActive(false);
            }

            if (levelCompleteCoinsText != null)
            {
                levelCompleteCoinsText.text = $"Chakanas: {currentCoins} / {totalCoins}";
            }

            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Time.timeScale = 0.0f;
        }


        /// <summary>
        /// Reinicia la partida recargando la escena actual y restaurando el tiempo normal.
        /// </summary>
        private System.Collections.IEnumerator TransitionToNextLevel()
        {
            isTransitioningLevel = true;

            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);

            if (transitionPanel != null)
                transitionPanel.SetActive(false);

            yield return presentation.PlayLevelTransition(
                currentCoins, totalCoins, completedDuration, nextLevelDuration);

            Time.timeScale = 1f;

            SceneManager.LoadScene("Level2");
        }
        public void RestartGame()
        {
            if (isTransitioningLevel) return;
            Debug.Log("[GameManager] Reiniciando la partida...");
            Time.timeScale = 1.0f;

            Scene activeScene = SceneManager.GetActiveScene();
            if (activeScene.buildIndex >= 0)
            {
                SceneManager.LoadScene(activeScene.buildIndex);
            }
            else
            {
                // La escena no está en Build Settings (por ejemplo, al probar en el editor)
                SceneManager.LoadScene(activeScene.name);
            }
        }

        /// <summary>
        /// Comprueba si el jugador pide reiniciar desde el Game Over con teclado o mando.
        /// </summary>
        private bool RestartRequested()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null &&
                (keyboard.rKey.wasPressedThisFrame ||
                 keyboard.enterKey.wasPressedThisFrame ||
                 keyboard.numpadEnterKey.wasPressedThisFrame))
            {
                return true;
            }

            Gamepad gamepad = Gamepad.current;
            if (gamepad != null &&
                (gamepad.startButton.wasPressedThisFrame || gamepad.buttonSouth.wasPressedThisFrame))
            {
                return true;
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return))
            {
                return true;
            }
#endif

            return false;
        }

        /// <summary>
        /// Registra los botones de reinicio evitando listeners duplicados.
        /// </summary>
        private void RegisterRestartButtons()
        {
            RegisterRestartButton(restartButton);
            RegisterRestartButton(levelCompleteRestartButton);
        }

        private void RegisterRestartButton(Button button)
        {
            if (button == null) return;

            button.onClick.RemoveListener(RestartGame);
            button.onClick.AddListener(RestartGame);
        }

        /// <summary>
        /// Actualiza el texto de las chakanas en pantalla.
        /// </summary>
        private void UpdateUI()
        {
            string chakanaText = totalCoins > 0
                ? $"Chakanas: {currentCoins} / {totalCoins}"
                : $"Chakanas: {currentCoins}";
            string shieldText = hasCeremonialShield
                ? "Escudo: ACTIVO  ◆"
                : $"Escudo: {shieldCharge} / {Mathf.Max(1, chakanasPerShield)}";
            string formattedText = $"{chakanaText}\n{shieldText}";

            if (scoreText != null)
            {
                scoreText.text = formattedText;
            }

            if (tmpScoreText != null)
            {
                tmpScoreText.text = formattedText;
            }
        }

        private void PrepareShieldHud()
        {
            if (scoreText != null)
            {
                scoreText.fontSize = Mathf.Min(scoreText.fontSize, 22);
                scoreText.lineSpacing = 0.85f;
                RectTransform panel = scoreText.transform.parent as RectTransform;
                if (panel != null)
                {
                    panel.sizeDelta = new Vector2(Mathf.Max(340f, panel.sizeDelta.x), Mathf.Max(94f, panel.sizeDelta.y));
                }
            }

            if (tmpScoreText != null)
            {
                tmpScoreText.fontSize = Mathf.Min(tmpScoreText.fontSize, 22f);
                RectTransform panel = tmpScoreText.transform.parent as RectTransform;
                if (panel != null)
                {
                    panel.sizeDelta = new Vector2(Mathf.Max(340f, panel.sizeDelta.x), Mathf.Max(94f, panel.sizeDelta.y));
                }
            }
        }

        /// <summary>
        /// Actualiza el texto de vidas en pantalla.
        /// </summary>
        private void UpdateLivesUI()
        {
            string formattedLives = $"Vidas: {currentLives} \u2665";

            if (livesText != null)
            {
                livesText.text = formattedLives;
            }

            if (tmpLivesText != null)
            {
                tmpLivesText.text = formattedLives;
            }
        }

        private void OnAllCoinsCollected()
        {
            if (hasWon) return;
            hasWon = true;

            GameAudioManager.Play(GameAudioManager.Cue.Milestone);

            Debug.Log("[GameManager] ¡Felicidades! Has recuperado todas las chakanas del nivel.");

            if (victoryMessage != null)
            {
                victoryMessage.SetActive(true);
            }
        }

        public void SetScoreText(Text newScoreText)
        {
            scoreText = newScoreText;
            UpdateUI();
        }

        public void SetLivesText(Text newLivesText)
        {
            livesText = newLivesText;
            UpdateLivesUI();
        }

        public void SetGameOverPanel(GameObject panel, Button btn)
        {
            gameOverPanel = panel;
            restartButton = btn;
            RegisterRestartButtons();
        }

        public void SetLevelCompletePanel(GameObject panel, Button btn, Text coinsText)
        {
            levelCompletePanel = panel;
            levelCompleteRestartButton = btn;
            levelCompleteCoinsText = coinsText;
            RegisterRestartButtons();
        }

        public void SetVictoryMessage(GameObject message)
        {
            victoryMessage = message;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
