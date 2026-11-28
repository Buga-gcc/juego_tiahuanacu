using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace CoinAdventure3D.Editor
{
    /// <summary>
    /// Prueba de humo temporal. Solo se ejecuta si se lanza Unity con el argumento -smokeTest.
    /// No tiene ningún efecto en el uso normal del editor.
    /// </summary>
    [InitializeOnLoad]
    public static class PlayModeSmokeTest
    {
        private const string StartedKey = "CAD3D_SmokeStarted";
        private const string TimeKey = "CAD3D_SmokeTime";
        private const string ScenePath = "Assets/Scenes/MainScene.unity";
        private const int ExpectedCoins = 24;
        private const int ExpectedEnemies = 7;
        private const string ExpectedProductName = "El misterio de Tiwanaku";

        private static int phase;
        private static double phaseTime;
        private static Vector3 enemyStartPosition;
        private static bool completed;

        static PlayModeSmokeTest()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-smokeTest") < 0)
            {
                return;
            }

            EditorApplication.update += UpdateLoop;

            if (!SessionState.GetBool(StartedKey, false))
            {
                SessionState.SetBool(StartedKey, true);
                SessionState.SetString(TimeKey, EditorApplication.timeSinceStartup.ToString("R"));
                EditorApplication.delayCall += Begin;
            }
        }

        private static void Begin()
        {
            Debug.Log("[SmokeTest] Abriendo MainScene y entrando en Play Mode...");
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.EnterPlaymode();
        }

        private static void UpdateLoop()
        {
            if (completed || !SessionState.GetBool(StartedKey, false) || !EditorApplication.isPlaying)
            {
                return;
            }

            double start = double.Parse(SessionState.GetString(TimeKey, "0"));
            double elapsed = EditorApplication.timeSinceStartup - start;

            if (GameManager.Instance == null || Time.frameCount < 5)
            {
                if (elapsed > 60)
                {
                    Finish(false, "Timeout esperando al GameManager.");
                }

                return;
            }

            if (phase == 0)
            {
                if (elapsed < 2.0) return;

                try
                {
                    RunInitialChecks();
                }
                catch (Exception exception)
                {
                    Debug.LogError($"[SmokeTest] FALLO: {exception}");
                    Finish(false, exception.Message);
                    return;
                }

                phase = 1;
                phaseTime = EditorApplication.timeSinceStartup;
                return;
            }

            if (phase == 1)
            {
                if (EditorApplication.timeSinceStartup - phaseTime < 1.2) return;

                try
                {
                    RunGameplayChecks();
                    Finish(true, "Todas las comprobaciones han pasado.");
                }
                catch (Exception exception)
                {
                    Debug.LogError($"[SmokeTest] FALLO: {exception}");
                    Finish(false, exception.Message);
                }
            }
        }

        private static void RunInitialChecks()
        {
            GameManager manager = GameManager.Instance;
            Assert(manager != null, "GameManager.Instance es null");
            Assert(manager.TotalCoins == ExpectedCoins, $"TotalCoins esperado {ExpectedCoins}, real {manager.TotalCoins}");

            GameObject player = GameObject.FindWithTag("Player");
            Assert(player != null, "No se encontró el Player con tag Player");
            Assert(player.transform.position.y > -1f, "El jugador ha caído al iniciar");

            PlayerHealth health = player.GetComponent<PlayerHealth>();
            Assert(health != null, "El Player no tiene PlayerHealth");
            Assert(health.CurrentLives == 3, $"Vidas iniciales esperadas 3, reales {health.CurrentLives}");

            Assert(GameObject.Find("LivesText") != null, "No existe el objeto LivesText");
            Assert(GameObject.Find("CoinText") != null, "No existe el objeto CoinText");

            Text coinText = GameObject.Find("CoinText").GetComponent<Text>();
            Assert(coinText != null && coinText.text.Contains("Chakanas"), $"El HUD no muestra chakanas: {(coinText != null ? coinText.text : "null")}");

            GameObject title = GameObject.Find("TitleText");
            Assert(title != null, "No existe el título del juego en el HUD");
            Text titleText = title.GetComponent<Text>();
            Assert(titleText != null && titleText.text.Contains("TIWANAKU"), $"El título no es correcto: {(titleText != null ? titleText.text : "null")}");

            Assert(PlayerSettings.productName == ExpectedProductName,
                $"Nombre del producto esperado '{ExpectedProductName}', real '{PlayerSettings.productName}'");

            Coin[] coins = UnityEngine.Object.FindObjectsByType<Coin>(FindObjectsInactive.Exclude);
            Assert(coins.Length == ExpectedCoins, $"Chakanas esperadas {ExpectedCoins}, reales {coins.Length}");

            Enemy[] enemies = UnityEngine.Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude);
            Assert(enemies.Length == ExpectedEnemies, $"Guardianes esperados {ExpectedEnemies}, reales {enemies.Length}");

            Checkpoint[] checkpoints = UnityEngine.Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Exclude);
            Assert(checkpoints.Length == 3, $"Checkpoints esperados 3, reales {checkpoints.Length}");

            GameObject sunGate = GameObject.Find("PuertaDelSol");
            Assert(sunGate != null, "No existe la Puerta del Sol");
            Assert(sunGate.transform.childCount >= 20, $"La Puerta del Sol tiene pocas piezas: {sunGate.transform.childCount}");

            // Acertijo de las tres piedras (Fase 5)
            PuzzleManager puzzle = UnityEngine.Object.FindFirstObjectByType<PuzzleManager>();
            Assert(puzzle != null, "No existe el PuzzleManager del acertijo");
            Assert(puzzle.blocks != null && puzzle.blocks.Length == 3,
                $"El acertijo debería tener 3 piedras, tiene {(puzzle.blocks != null ? puzzle.blocks.Length : 0)}");
            Assert(puzzle.gate != null, "El acertijo no tiene puerta de piedra asignada");
            Assert(!puzzle.gate.IsOpen, "La puerta del acertijo empieza abierta");
            Assert(puzzle.panel != null, "El panel del acertijo no está asignado");
            Assert(!puzzle.panel.activeSelf, "El panel del acertijo debería estar oculto al inicio");
            Assert(GameObject.Find("Piedra_Acertijo_1") != null, "No existe la primera piedra del acertijo");
            Assert(GameObject.Find("Muro_Puerta_Izq") != null, "No existe el muro de la puerta del acertijo");

            Enemy patrolEnemy = enemies[0];
            enemyStartPosition = patrolEnemy.transform.position;

            Goal goal = UnityEngine.Object.FindFirstObjectByType<Goal>();
            Assert(goal != null, "No existe la meta (Goal)");
        }

        private static void RunGameplayChecks()
        {
            GameManager manager = GameManager.Instance;
            GameObject player = GameObject.FindWithTag("Player");
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            PlayerMovement movement = player.GetComponent<PlayerMovement>();

            Enemy[] enemies = UnityEngine.Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude);
            Vector3 enemyNow = enemies[0].transform.position;
            Assert((enemyNow - enemyStartPosition).sqrMagnitude > 0.01f,
                "El enemigo no se ha movido (patrulla inactiva)");

            // Bounce al pisar enemigo
            movement.Bounce(9f);
            Assert(movement.VerticalVelocity > 1f, "Bounce no aplicó impulso vertical");

            // Checkpoint: al activarlo, el respawn debe moverse a ese punto
            Checkpoint checkpoint = GameObject.Find("Checkpoint_2").GetComponent<Checkpoint>();
            Assert(checkpoint != null, "No se encontró Checkpoint_2");
            checkpoint.Activate(health);
            Assert(checkpoint.IsActivated, "El checkpoint no se ha activado");

            health.TakeDamage(1);
            Assert(health.CurrentLives == 2, $"Vidas tras 1 daño: {health.CurrentLives}");
            Assert(manager.CurrentLives == 2, $"Vidas en el GameManager tras 1 daño: {manager.CurrentLives}");
            Assert(Mathf.Abs(player.transform.position.z - 39f) < 0.5f,
                $"El respawn no usó el checkpoint (z={player.transform.position.z})");
            Assert(player.transform.position.y > 2f,
                $"El respawn no está en altura segura (y={player.transform.position.y})");

            // Derrotar enemigo
            Enemy stompedEnemy = enemies[enemies.Length - 2];
            stompedEnemy.Die();
            Assert(stompedEnemy.IsDead, "El enemigo no murió al pisarlo");

            // Acertijo: girar las piedras hasta la combinación correcta y comprobar
            // que la puerta de piedra se abre.
            PuzzleManager puzzle = UnityEngine.Object.FindFirstObjectByType<PuzzleManager>();
            Assert(puzzle != null, "No existe el PuzzleManager del acertijo");

            for (int i = 0; i < puzzle.blocks.Length; i++)
            {
                int guard = 0;
                while (puzzle.blocks[i].State != puzzle.solution[i] && guard < 8)
                {
                    puzzle.RotateBlock(i);
                    guard++;
                }
            }

            Assert(puzzle.IsSolved, "El acertijo no se resolvió con la combinación correcta");
            Assert(puzzle.gate != null && puzzle.gate.IsOpen, "La puerta de piedra no se abrió al resolver el acertijo");

            // Meta
            FieldInfo panelField = typeof(GameManager).GetField("levelCompletePanel", BindingFlags.NonPublic | BindingFlags.Instance);
            GameObject levelCompletePanel = panelField != null ? panelField.GetValue(manager) as GameObject : null;
            Assert(levelCompletePanel != null, "levelCompletePanel no está asignado en el GameManager");

            Goal goal = UnityEngine.Object.FindFirstObjectByType<Goal>();
            goal.Trigger();
            Assert(manager.IsLevelComplete, "La meta no activó IsLevelComplete");
            Assert(levelCompletePanel.activeSelf, "El panel de nivel completado no se ha mostrado");
            Assert(Mathf.Approximately(Time.timeScale, 0f), "Time.timeScale no se pausó al completar el nivel");

            Time.timeScale = 1f;
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }

        private static void Finish(bool success, string message)
        {
            completed = true;
            Debug.Log($"[SmokeTest] {(success ? "PASS" : "FAIL")}: {message}");
            EditorApplication.Exit(success ? 0 : 1);
        }
    }
}
