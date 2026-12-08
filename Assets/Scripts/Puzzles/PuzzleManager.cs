using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: proximidad, apertura del panel, entradas, combinación, segundo puzzle,
     * resolución, puerta y efectos. También suspende combate mientras el jugador lee/resuelve.
     * Qué modificar: solution define respuesta correcta; interactRadius cambia alcance de E;
     * enableSecondPuzzle añade otra ronda; transitionDelay y solvedBannerDuration cambian ritmo.
     * Los índices de solution deben existir en symbolNames/symbolGlyphs o la UI será incorrecta.
     */
    /// <summary>
    /// Acertijo interactivo reutilizable de "El misterio de Tiwanaku".
    ///
    /// Funcionamiento:
    ///  - El jugador se acerca al mecanismo y aparece un aviso para pulsar E.
    ///  - Al pulsar E se abre un panel con tres sellos.
    ///  - Las teclas 1, 2 y 3 (o los botones del panel) giran cada piedra.
    ///  - Cuando las tres piedras muestran la combinación correcta, se abre la
    ///    puerta de piedra vinculada y se muestra un mensaje de éxito.
    ///
    /// El componente no modifica los controles existentes: el jugador puede
    /// seguir moviéndose y saltando mientras el panel está abierto; si se aleja,
    /// el panel se cierra solo.
    ///
    /// NOTA DE DISEÑO: este mecanismo es una invención lúdica inspirada en
    /// patrones geométricos andinos. No representa un ritual ni un dispositivo
    /// histórico real.
    /// </summary>
    public class PuzzleManager : MonoBehaviour
    {
        private const float CombatGraceDuration = 1.25f;
        private static int openPuzzlePanels;
        private static float combatResumeTime;

        /// <summary>
        /// Mientras un acertijo está abierto (y durante una breve gracia al cerrarlo),
        /// los guardianes no pueden atacar ni causar daño.
        /// </summary>
        public static bool IsCombatSuppressed =>
            openPuzzlePanels > 0 || Time.time < combatResumeTime;

        [Header("Identidad del acertijo")]
        [SerializeField] private string puzzleTitle = "MECANISMO DE LOS TRES CILINDROS";

        [TextArea(2, 4)]
        [SerializeField] private string clue =
            "«Primero el Sol, luego la Montaña, al final el Agua.»\nInscripción hallada junto al mecanismo.";

        [Header("Símbolos de los sellos")]
        [SerializeField] private string[] symbolNames = { "Chakana", "Sol", "Montaña", "Agua" };
        [SerializeField] private string[] symbolGlyphs = { "◆", "●", "▲", "■" };
        [SerializeField] private Color[] symbolColors =
        {
            new Color(0.35f, 0.85f, 0.78f), // turquesa
            new Color(1.00f, 0.82f, 0.25f), // oro
            new Color(0.85f, 0.45f, 0.28f), // terracota
            new Color(0.55f, 0.78f, 0.98f)  // agua
        };

        [Header("Combinación y piezas")]
        [Tooltip("Estado correcto de cada piedra (0 = primer símbolo, 1 = segundo...).")]
        public int[] solution = { 1, 2, 3 };

        [Tooltip("Piedras giratorias del mecanismo.")]
        public PuzzleBlock[] blocks;

        [Tooltip("Puerta de piedra que se abre al resolver el acertijo.")]
        public PuzzleGate gate;

        [Header("Interacción")]
        [Tooltip("Distancia a la que aparece el aviso y se puede interactuar.")]
        [SerializeField] private float interactRadius = 4.5f;

        [Tooltip("Tecla para abrir o cerrar el panel del acertijo.")]
        [SerializeField] private Key interactKey = Key.E;

        [Tooltip("Transform del jugador. Si se deja vacío se busca por la etiqueta 'Player'.")]
        [SerializeField] private Transform player;

        [Header("Interfaz (asignada por el generador de escena)")]
        public GameObject promptPanel;
        public GameObject panel;
        public Text titleText;
        public Text clueText;
        public Text[] slotGlyphTexts;
        public Text[] slotNameTexts;
        public Button[] slotButtons;
        public Text statusText;
        public GameObject solvedBanner;
        public Text solvedBannerTitle;
        public Text solvedBannerSubtitle;

        [Header("Efectos de resolución")]
        [Tooltip("Material emisivo que adoptan las piedras al resolverse el acertijo.")]
        public Material solvedStoneMaterial;

        [Tooltip("Luces que se encienden al resolver el acertijo.")]
        public Light[] celebrationLights;

        [SerializeField] private float celebrationIntensity = 3.5f;
        [SerializeField] private float solvedBannerDuration = 3.6f;

        [Header("Segundo acertijo opcional")]

        [SerializeField] private bool enableSecondPuzzle = false;

        [SerializeField]
        private string secondPuzzleTitle =
            "EL SECRETO DE TIWANAKU";

        [TextArea(3, 6)]
        [SerializeField]
        private string secondClue =
            "De los cuatro sellos, descarta aquel que representa la cruz andina. El agua no debe ocupar ningún extremo y la montaña debe aparecer antes que el Sol.";

        [SerializeField] private int[] secondSolution = { 2, 3, 1 };

        [SerializeField] private float transitionDelay = 1f;

        private bool isSecondPuzzle;
        private bool isTransitioning;
        private bool isPanelOpen;
        private bool isSolved;
        private bool isPlayerNear;
        private int[] blockAudioVersions;
        private CanvasGroup solvedCanvasGroup;

        /// <summary>Indica si el acertijo ya se ha resuelto.</summary>
        public bool IsSolved => isSolved;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ResetCombatSafety()
        {
            openPuzzlePanels = 0;
            combatResumeTime = 0f;
        }

        private void Awake()
        {
            if (solvedBanner != null)
            {
                solvedCanvasGroup = solvedBanner.GetComponent<CanvasGroup>();
                if (solvedCanvasGroup == null)
                {
                    solvedCanvasGroup = solvedBanner.AddComponent<CanvasGroup>();
                }

                solvedCanvasGroup.alpha = 0f;
                solvedBanner.SetActive(false);
            }

            if (celebrationLights != null)
            {
                foreach (Light celebrationLight in celebrationLights)
                {
                    if (celebrationLight != null)
                    {
                        celebrationLight.intensity = 0f;
                    }
                }
            }

            WireButtons();
        }

        private void Start()
        {
            if (titleText != null)
            {
                titleText.text = puzzleTitle;
            }

            if (clueText != null)
            {
                clueText.text = clue;
            }

            if (promptPanel != null)
            {
                promptPanel.SetActive(false);
            }

            if (panel != null)
            {
                panel.SetActive(false);
            }

            ResolvePlayer();
            RefreshSlotLabels();
        }

        private void Update()
        {
            // Si la partida termina (Game Over o nivel completado), el panel del
            // acertijo se cierra para no tapar la pantalla de resultado.
            if (GameManager.Instance != null &&
                (GameManager.Instance.IsGameOver || GameManager.Instance.IsLevelComplete))
            {
                if (isPanelOpen)
                {
                    ClosePanel();
                }

                if (promptPanel != null && promptPanel.activeSelf)
                {
                    promptPanel.SetActive(false);
                }

                return;
            }

            if (isSolved || isTransitioning)
            {
                return;
            }

            ResolvePlayer();
            if (player == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;

            // Distancia horizontal: el jugador puede estar un escalón por encima
            // o por debajo del mecanismo.
            Vector3 delta = player.position - transform.position;
            delta.y = 0f;
            isPlayerNear = delta.sqrMagnitude <= interactRadius * interactRadius;

            if (promptPanel != null && promptPanel.activeSelf != (isPlayerNear && !isPanelOpen))
            {
                promptPanel.SetActive(isPlayerNear && !isPanelOpen);
            }

            if (keyboard == null)
            {
                return;
            }

            if (isPlayerNear && keyboard[interactKey].wasPressedThisFrame)
            {
                if (isPanelOpen)
                {
                    ClosePanel();
                }
                else
                {
                    OpenPanel();
                }

                return;
            }

            if (!isPlayerNear && isPanelOpen)
            {
                ClosePanel();
                return;
            }

            if (isPanelOpen)
            {
                HandlePanelInput(keyboard);
            }
        }

        // ------------------------------------------------------------------
        // Panel del acertijo
        // ------------------------------------------------------------------

        private void OpenPanel()
        {
            if (isPanelOpen) return;
            isPanelOpen = true;
            openPuzzlePanels++;
            RefreshSlotLabels();

            if (panel != null)
            {
                panel.SetActive(true);
            }

            if (promptPanel != null)
            {
                promptPanel.SetActive(false);
            }
        }

        private void ClosePanel()
        {
            if (!isPanelOpen) return;
            isPanelOpen = false;
            openPuzzlePanels = Mathf.Max(0, openPuzzlePanels - 1);
            combatResumeTime = Mathf.Max(combatResumeTime, Time.time + CombatGraceDuration);

            if (panel != null)
            {
                panel.SetActive(false);
            }

            if (promptPanel != null)
            {
                promptPanel.SetActive(isPlayerNear);
            }
        }

        private void OnDisable()
        {
            if (!isPanelOpen) return;
            isPanelOpen = false;
            openPuzzlePanels = Mathf.Max(0, openPuzzlePanels - 1);
            combatResumeTime = Mathf.Max(combatResumeTime, Time.time + CombatGraceDuration);
        }

        private void HandlePanelInput(Keyboard keyboard)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                ClosePanel();
                return;
            }

            int blockCount = blocks != null ? Mathf.Min(blocks.Length, 9) : 0;
            for (int i = 0; i < blockCount; i++)
            {
                Key digitKey = (Key)((int)Key.Digit1 + i);
                if (keyboard[digitKey].wasPressedThisFrame)
                {
                    RotateBlock(i);
                    return;
                }
            }
        }

        private void WireButtons()
        {
            if (slotButtons == null)
            {
                return;
            }

            for (int i = 0; i < slotButtons.Length; i++)
            {
                if (slotButtons[i] == null)
                {
                    continue;
                }

                int blockIndex = i;
                slotButtons[i].onClick.AddListener(() =>
                {
                    if (isPanelOpen && !isSolved)
                    {
                        RotateBlock(blockIndex);
                    }
                });
            }
        }

        // ------------------------------------------------------------------
        // Lógica del acertijo
        // ------------------------------------------------------------------

        /// <summary>Gira una piedra y comprueba si la combinación ya es correcta.</summary>
        public void RotateBlock(int index)
        {
            if (isTransitioning || isSolved || blocks == null || index < 0 || index >= blocks.Length || blocks[index] == null)
            {
                return;
            }

            PuzzleBlock block = blocks[index];
            block.Rotate();
            GameAudioManager.PlayAt(GameAudioManager.Cue.PuzzleRotate, block.transform.position, 0.9f);

            if (blockAudioVersions == null || blockAudioVersions.Length != blocks.Length)
            {
                blockAudioVersions = new int[blocks.Length];
            }

            int audioVersion = ++blockAudioVersions[index];
            if (solution != null && index < solution.Length && block.State == solution[index])
            {
                StartCoroutine(PlayCorrectSoundAfterTurn(index, block, audioVersion));
            }

            RefreshSlotLabels();

            if (IsCombinationCorrect())
            {
                Solve();
            }
        }

        private IEnumerator PlayCorrectSoundAfterTurn(int index, PuzzleBlock block, int audioVersion)
        {
            yield return new WaitForSeconds(Mathf.Max(0.05f, block.TurnDuration));

            if (block == null || blockAudioVersions == null || index >= blockAudioVersions.Length ||
                blockAudioVersions[index] != audioVersion || solution == null || index >= solution.Length ||
                block.State != solution[index])
            {
                yield break;
            }

            GameAudioManager.PlayAt(GameAudioManager.Cue.PuzzleCorrect, block.transform.position, 1f);
        }

        private bool IsCombinationCorrect()
        {
            if (blocks == null || solution == null || blocks.Length == 0 || solution.Length < blocks.Length)
            {
                return false;
            }

            for (int i = 0; i < blocks.Length; i++)
            {
                if (blocks[i] == null || blocks[i].State != solution[i])
                {
                    return false;
                }
            }

            return true;
        }

        private void RefreshSlotLabels()
        {
            if (blocks == null)
            {
                return;
            }

            int correctSeals = 0;

            for (int i = 0; i < blocks.Length; i++)
            {
                if (blocks[i] == null)
                {
                    continue;
                }

                int symbolIndex = blocks[i].State % Mathf.Max(1, symbolGlyphs.Length);
                if (solution != null && i < solution.Length && blocks[i].State == solution[i])
                {
                    correctSeals++;
                }

                if (slotGlyphTexts != null && i < slotGlyphTexts.Length && slotGlyphTexts[i] != null)
                {
                    slotGlyphTexts[i].text = symbolGlyphs[symbolIndex];
                    if (symbolColors != null && symbolIndex < symbolColors.Length)
                    {
                        slotGlyphTexts[i].color = symbolColors[symbolIndex];
                    }
                }

                if (slotNameTexts != null && i < slotNameTexts.Length && slotNameTexts[i] != null)
                {
                    slotNameTexts[i].text = symbolNames[symbolIndex];
                }
            }

            if (statusText != null)
            {
                statusText.text = correctSeals == blocks.Length
                    ? "¡LOS TRES CILINDROS ESTÁN EN LA POSICIÓN CORRECTA!"
                    : $"PROGRESO  ·  {correctSeals} DE {blocks.Length} CILINDROS CORRECTOS";
            }
        }

        private IEnumerator TransitionToSecondPuzzle()
        {
            isTransitioning = true;

            if (statusText != null)
            {
                statusText.text = "¡CORRECTO!";
            }

            yield return new WaitForSecondsRealtime(transitionDelay);

            isSecondPuzzle = true;

            puzzleTitle = secondPuzzleTitle;
            clue = secondClue;
            solution = secondSolution;

            if (titleText != null)
            {
                titleText.text = puzzleTitle;
            }

            if (clueText != null)
            {
                clueText.text = clue;
            }

            // Reiniciar las tres piedras a Chakana.
            if (blocks != null)
            {
                foreach (PuzzleBlock block in blocks)
                {
                    if (block != null)
                    {
                        block.SetStateImmediate(0);
                    }
                }
            }

            RefreshSlotLabels();

            isTransitioning = false;
        }
        private void Solve()
        {
            if (isSolved || isTransitioning)
            {
                return;
            }

            if (enableSecondPuzzle && !isSecondPuzzle)
            {
                StartCoroutine(TransitionToSecondPuzzle());
                return;
            }

            isSolved = true;
            ClosePanel();

            if (promptPanel != null)
            {
                promptPanel.SetActive(false);
            }

            if (statusText != null)
            {
                statusText.text = "¡ACERTIJO RESUELTO!";
            }

            if (blocks != null)
            {
                foreach (PuzzleBlock block in blocks)
                {
                    if (block != null)
                    {
                        block.MarkSolved(solvedStoneMaterial);
                    }
                }
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.CheckGateConditions();
            }

            StartCoroutine(FlashAtMechanism());
            StartCoroutine(ActivateCelebrationLights());
            StartCoroutine(ShowSolvedBanner());
        }

        // ------------------------------------------------------------------
        // Efectos visuales
        // ------------------------------------------------------------------

        private IEnumerator FlashAtMechanism()
        {
            GameObject flashGo = new GameObject("Destello_Acertijo");
            flashGo.transform.SetParent(transform, false);
            flashGo.transform.position = transform.position + Vector3.up * 2.2f;

            Light flash = flashGo.AddComponent<Light>();
            flash.type = LightType.Point;
            flash.color = new Color(1f, 0.86f, 0.55f);
            flash.range = 14f;
            flash.shadows = LightShadows.None;
            flash.intensity = 0f;

            const float duration = 0.9f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                flash.intensity = Mathf.Lerp(7f, 0f, elapsed / duration);
                yield return null;
            }

            Destroy(flashGo);
        }

        private IEnumerator ActivateCelebrationLights()
        {
            if (celebrationLights == null)
            {
                yield break;
            }

            const float duration = 1.6f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.Clamp01(elapsed / duration);
                foreach (Light celebrationLight in celebrationLights)
                {
                    if (celebrationLight != null)
                    {
                        celebrationLight.intensity = celebrationIntensity * k;
                    }
                }

                yield return null;
            }
        }

        private IEnumerator ShowSolvedBanner()
        {
            if (solvedBanner == null || solvedCanvasGroup == null)
            {
                yield break;
            }

            if (solvedBannerTitle != null)
            {
                solvedBannerTitle.text = "¡ACERTIJO RESUELTO!";
            }

            if (solvedBannerSubtitle != null)
            {
                solvedBannerSubtitle.text =
                    GameManager.Instance != null &&
                    GameManager.Instance.CanCompleteLevel
                        ? "¡El camino hacia la Puerta del Sol está abierto!"
                        : "Continúa resolviendo los acertijos restantes.";
            }

            solvedBanner.SetActive(true);

            const float fadeIn = 0.35f;
            float elapsed = 0f;
            while (elapsed < fadeIn)
            {
                elapsed += Time.deltaTime;
                solvedCanvasGroup.alpha = Mathf.Clamp01(elapsed / fadeIn);
                yield return null;
            }

            solvedCanvasGroup.alpha = 1f;
            yield return new WaitForSeconds(solvedBannerDuration);

            const float fadeOut = 0.8f;
            elapsed = 0f;
            while (elapsed < fadeOut)
            {
                elapsed += Time.deltaTime;
                solvedCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeOut);
                yield return null;
            }

            solvedCanvasGroup.alpha = 0f;
            solvedBanner.SetActive(false);
        }

        private void ResolvePlayer()
        {
            if (player != null)
            {
                return;
            }

            GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
            if (playerGo != null)
            {
                player = playerGo.transform;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.82f, 0.2f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, interactRadius);
        }
    }
}
