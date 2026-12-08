using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace CoinAdventure3D.Editor
{
    /// <summary>
    /// Generador automático de la escena principal de "El misterio de Tiwanaku".
    /// Construye un nivel de plataformas ambientado en Tiwanaku (terrazas de piedra,
    /// escalinata ceremonial, canal de agua, monolitos, guardianes y Puerta del Sol),
    /// además del jugador y la interfaz.
    /// Conserva las mecánicas originales de movimiento, cámara, vidas y puntuación.
    /// </summary>
    [InitializeOnLoad]
    public static class InitialSceneSetup
    {
        private const string SceneFolder = "Assets/Scenes";
        private const string ScenePath = "Assets/Scenes/MainScene.unity";
        private const string MaterialsFolder = "Assets/Materials";
        private const string TiwanakuMaterialsFolder = "Assets/Materials/Tiwanaku";
        private const string ArtFolder = "Assets/Art";
        private const string TiwanakuArtFolder = "Assets/Art/Tiwanaku";
        private const string MeshesFolder = "Assets/Art/Tiwanaku/Meshes";

        private const string GameTitle = "El misterio de Tiwanaku";

        private const string GroundMatPath = "Assets/Materials/M_Ground.mat";
        private const string DirtMatPath = "Assets/Materials/M_Dirt.mat";
        private const string BrickMatPath = "Assets/Materials/M_Brick.mat";
        private const string BlockMatPath = "Assets/Materials/M_Block.mat";
        private const string PipeMatPath = "Assets/Materials/M_Pipe.mat";
        private const string StoneMatPath = "Assets/Materials/M_Stone.mat";
        private const string WaterMatPath = "Assets/Materials/M_Water.mat";
        private const string CloudMatPath = "Assets/Materials/M_Cloud.mat";
        private const string HillMatPath = "Assets/Materials/M_Hill.mat";
        private const string WoodMatPath = "Assets/Materials/M_Wood.mat";
        private const string EnemyMatPath = "Assets/Materials/M_Enemy.mat";
        private const string DarkMatPath = "Assets/Materials/M_Dark.mat";
        private const string PlayerMatPath = "Assets/Materials/M_Player.mat";
        private const string CoinMatPath = "Assets/Materials/M_Coin.mat";
        private const string ObstacleMatPath = "Assets/Materials/M_Obstacle.mat";

        private const string AndesiteMatPath = "Assets/Materials/Tiwanaku/M_Andesita.mat";
        private const string SandstoneMatPath = "Assets/Materials/Tiwanaku/M_Arenisca.mat";
        private const string GoldMatPath = "Assets/Materials/Tiwanaku/M_Oro.mat";
        private const string TurquoiseMatPath = "Assets/Materials/Tiwanaku/M_Turquesa.mat";
        private const string TerracottaMatPath = "Assets/Materials/Tiwanaku/M_Terracota.mat";
        private const string IchuMatPath = "Assets/Materials/Tiwanaku/M_Ichu.mat";
        private const string SnowMatPath = "Assets/Materials/Tiwanaku/M_Nieve.mat";
        private const string SunMatPath = "Assets/Materials/Tiwanaku/M_Sol.mat";
        private const string DangerMatPath = "Assets/Materials/Tiwanaku/M_Peligro.mat";
        private const string PlayerTiwanakuMatPath = "Assets/Materials/Tiwanaku/M_Player_Tiwanaku.mat";

        // Paleta ampliada de la Fase 2 (escenario del altiplano)
        private const string AndesiteLightMatPath = "Assets/Materials/Tiwanaku/M_Andesita_Clara.mat";
        private const string AndesiteDarkMatPath = "Assets/Materials/Tiwanaku/M_Andesita_Oscura.mat";
        private const string SandstoneLightMatPath = "Assets/Materials/Tiwanaku/M_Arenisca_Clara.mat";
        private const string EarthMatPath = "Assets/Materials/Tiwanaku/M_Tierra.mat";
        private const string ReedMatPath = "Assets/Materials/Tiwanaku/M_Junco.mat";
        private const string MossMatPath = "Assets/Materials/Tiwanaku/M_Musgo.mat";
        private const string FarRockMatPath = "Assets/Materials/Tiwanaku/M_Roca_Lejana.mat";
        private const string EmberMatPath = "Assets/Materials/Tiwanaku/M_Brasa.mat";
        private const string SolvedGlowMatPath = "Assets/Materials/Tiwanaku/M_Sello_Resuelto.mat";
        private const string SkyMatPath = "Assets/Materials/Tiwanaku/M_Cielo_Altiplano.mat";
        private const string LevelVolumePath = "Assets/Settings/Tiwanaku_VolumeProfile.asset";

        // Mallas reutilizables generadas por el propio editor (low-poly)
        private const string MountainMeshAPath = "Assets/Art/Tiwanaku/Meshes/SM_Montana_A.asset";
        private const string MountainMeshBPath = "Assets/Art/Tiwanaku/Meshes/SM_Montana_B.asset";
        private const string RockMeshAPath = "Assets/Art/Tiwanaku/Meshes/SM_Roca_A.asset";
        private const string RockMeshBPath = "Assets/Art/Tiwanaku/Meshes/SM_Roca_B.asset";
        private const string CloudRockMeshPath = "Assets/Art/Tiwanaku/Meshes/SM_Nube.asset";
        private const string TuftMeshPath = "Assets/Art/Tiwanaku/Meshes/SM_Ichu.asset";
        private const string ReedMeshPath = "Assets/Art/Tiwanaku/Meshes/SM_Totora.asset";

        private const float PlayerStartHeight = 0f;
        private static readonly Vector3 PlayerStartPosition = new Vector3(0f, PlayerStartHeight + 1f, 0f);

        /// <summary>
        /// Conjunto de materiales usados por el nivel.
        /// </summary>
        private sealed class LevelMaterials
        {
            public Material Ground;
            public Material Dirt;
            public Material Brick;
            public Material Block;
            public Material Pipe;
            public Material Stone;
            public Material Water;
            public Material Cloud;
            public Material Hill;
            public Material Wood;
            public Material Enemy;
            public Material Dark;
            public Material Player;
            public Material Coin;
            public Material Obstacle;

            // Paleta de Tiwanaku (Fase 1)
            public Material Andesite;
            public Material Sandstone;
            public Material Gold;
            public Material Turquoise;
            public Material Terracotta;
            public Material Ichu;
            public Material Snow;
            public Material Sun;
            public Material Danger;
            public Material PlayerTiwanaku;

            // Paleta ampliada de la Fase 2
            public Material AndesiteLight;
            public Material AndesiteDark;
            public Material SandstoneLight;
            public Material Earth;
            public Material Reed;
            public Material Moss;
            public Material FarRock;
            public Material Ember;
            public Material SolvedGlow;
        }

        static InitialSceneSetup()
        {
            EditorApplication.delayCall += OnEditorLoaded;
        }

        private static void OnEditorLoaded()
        {
            if (!File.Exists(ScenePath))
            {
                Debug.Log("[El misterio de Tiwanaku] Creando MainScene automáticamente...");
                BuildMainScene(false);
            }
        }

        [MenuItem("El misterio de Tiwanaku/Reconstruir Escena Completa (MainScene)")]
        public static void BuildMainSceneMenu()
        {
            if (File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog(
                    "Reconstruir MainScene",
                    "Se volverá a generar 'Assets/Scenes/MainScene.unity' y se perderán los cambios manuales de la escena actual.\n\n¿Continuar?",
                    "Reconstruir",
                    "Cancelar"))
            {
                return;
            }

            BuildMainScene(true);
        }

        /// <summary>
        /// Punto de entrada sin diálogos para regenerar la escena desde línea de comandos
        /// (Unity -batchmode -executeMethod CoinAdventure3D.Editor.InitialSceneSetup.RebuildSceneBatch).
        /// </summary>
        public static void RebuildSceneBatch()
        {
            BuildMainScene(true);
        }

        public static void BuildMainScene(bool overwrite)
        {
            if (!overwrite && File.Exists(ScenePath))
            {
                Debug.Log($"[El misterio de Tiwanaku] La escena ya existe en '{ScenePath}'. Use el menú para reconstruirla si lo desea.");
                return;
            }

            EnsureFolders();
            ApplyGameIdentity();

            // 1. Localizar Shader Lit de URP
            Shader urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLitShader == null)
            {
                urpLitShader = Shader.Find("Standard");
            }

            LevelMaterials materials = CreateMaterials(urpLitShader);
            AssetDatabase.SaveAssets();

            // 2. Crear nueva escena vacía
            var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 3. Luces y cámara
            GameObject lightingRoot = new GameObject("--- LIGHTING ---");
            BuildLighting(lightingRoot.transform);

            GameObject cameraRoot = new GameObject("--- CAMERAS ---");
            CameraFollow cameraFollow = BuildCamera(cameraRoot.transform);

            // 4. Mundo / nivel
            GameObject environmentRoot = new GameObject("--- ENVIRONMENT ---");
            BuildWorld(environmentRoot.transform, materials);

            // 5. Jugador
            GameObject charactersRoot = new GameObject("--- CHARACTERS ---");
            PlayerHealth playerHealth = BuildPlayer(charactersRoot.transform, cameraFollow, materials);
            cameraFollow.SetTarget(playerHealth.transform);

            // 6. Trampas, guardianes y puntos de control
            GameObject obstaclesRoot = new GameObject("--- TRAMPAS ---");
            BuildObstacles(obstaclesRoot.transform, materials);

            GameObject enemiesRoot = new GameObject("--- GUARDIANES ---");
            BuildEnemies(enemiesRoot.transform, materials);

            GameObject checkpointsRoot = new GameObject("--- HITOS ---");
            BuildCheckpoints(checkpointsRoot.transform, materials);

            // 7. Chakanas (coleccionables)
            GameObject coinsRoot = new GameObject("--- CHAKANAS ---");
            int totalCoins = BuildCoins(coinsRoot.transform, materials);

            // 8. Puerta del Sol (meta)
            GameObject goalRoot = new GameObject("--- PUERTA DEL SOL ---");
            BuildSunGate(goalRoot.transform, materials);

            // 9. Acertijo de las tres piedras (Fase 5)
            GameObject puzzlesRoot = new GameObject("--- ACERTIJOS ---");
            PuzzleManager puzzleManager = BuildPuzzle(puzzlesRoot.transform, materials);

            // 10. GameManager
            GameObject coreRoot = new GameObject("--- CORE ---");
            GameObject gmGo = new GameObject("GameManager");
            gmGo.transform.SetParent(coreRoot.transform);
            GameManager gameManager = gmGo.AddComponent<GameManager>();

            // 11. Interfaz
            GameObject uiRoot = new GameObject("--- UI ---");
            BuildUI(uiRoot.transform, totalCoins, out Text coinText, out Text livesText,
                out GameObject gameOverPanel, out Button restartButton,
                out GameObject victoryMessage, out GameObject levelCompletePanel,
                out Button levelCompleteButton, out Text levelCompleteCoinsText);

            gameManager.SetScoreText(coinText);
            gameManager.SetLivesText(livesText);
            gameManager.SetGameOverPanel(gameOverPanel, restartButton);
            gameManager.SetVictoryMessage(victoryMessage);
            gameManager.SetLevelCompletePanel(levelCompletePanel, levelCompleteButton, levelCompleteCoinsText);

            // Interfaz propia del acertijo (canvas independiente para no tocar el HUD)
            BuildPuzzleUI(uiRoot.transform, puzzleManager);

            // 12. Guardar escena
            bool saveResult = EditorSceneManager.SaveScene(newScene, ScenePath);
            if (saveResult)
            {
                Debug.Log($"[El misterio de Tiwanaku] ¡Escena '{ScenePath}' configurada y guardada con éxito!");
            }
            else
            {
                Debug.LogError($"[El misterio de Tiwanaku] No se pudo guardar la escena en '{ScenePath}'");
            }

            RegisterSceneInBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(ScenePath);
        }

        // ---------------------------------------------------------------------
        // Configuración general
        // ---------------------------------------------------------------------

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(SceneFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            if (!AssetDatabase.IsValidFolder(MaterialsFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Materials");
            }

            if (!AssetDatabase.IsValidFolder(TiwanakuMaterialsFolder))
            {
                AssetDatabase.CreateFolder(MaterialsFolder, "Tiwanaku");
            }

            EnsureAssetFolder(ArtFolder);
            EnsureAssetFolder(TiwanakuArtFolder);
            EnsureAssetFolder(MeshesFolder);
        }

        /// <summary>
        /// Crea una carpeta de assets de forma recursiva (por ejemplo "Assets/Art/Tiwanaku/Meshes").
        /// </summary>
        private static void EnsureAssetFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            string folderName = Path.GetFileName(folder);
            if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(folderName))
            {
                return;
            }

            EnsureAssetFolder(parent);
            AssetDatabase.CreateFolder(parent, folderName);
        }

        /// <summary>
        /// Aplica el nombre visible del juego en Player Settings.
        /// Se hace desde el generador para que Unity no lo sobrescriba al cerrar el editor.
        /// </summary>
        private static void ApplyGameIdentity()
        {
            PlayerSettings.productName = GameTitle;
            PlayerSettings.companyName = "Tiwanaku";
            Debug.Log($"[El misterio de Tiwanaku] Nombre del producto aplicado: {PlayerSettings.productName}");
        }

        private static LevelMaterials CreateMaterials(Shader shader)
        {
            return new LevelMaterials
            {
                Ground = GetOrCreateMaterial(GroundMatPath, shader, "M_Ground", new Color(0.30f, 0.65f, 0.30f), 0f, 0.10f),
                Dirt = GetOrCreateMaterial(DirtMatPath, shader, "M_Dirt", new Color(0.45f, 0.31f, 0.18f), 0f, 0.05f),
                Brick = GetOrCreateMaterial(BrickMatPath, shader, "M_Brick", new Color(0.72f, 0.28f, 0.18f), 0f, 0.15f),
                Block = GetOrCreateMaterial(BlockMatPath, shader, "M_Block", new Color(0.95f, 0.76f, 0.16f), 0.30f, 0.60f),
                Pipe = GetOrCreateMaterial(PipeMatPath, shader, "M_Pipe", new Color(0.13f, 0.66f, 0.28f), 0.10f, 0.55f),
                Stone = GetOrCreateMaterial(StoneMatPath, shader, "M_Stone", new Color(0.55f, 0.57f, 0.60f), 0f, 0.20f),
                Water = GetOrCreateMaterial(WaterMatPath, shader, "M_Water", new Color(0.12f, 0.42f, 0.85f), 0f, 0.85f),
                Cloud = GetOrCreateMaterial(CloudMatPath, shader, "M_Cloud", new Color(0.96f, 0.97f, 1f), 0f, 0f),
                Hill = GetOrCreateMaterial(HillMatPath, shader, "M_Hill", new Color(0.20f, 0.46f, 0.26f), 0f, 0.05f),
                Wood = GetOrCreateMaterial(WoodMatPath, shader, "M_Wood", new Color(0.35f, 0.22f, 0.12f), 0f, 0.10f),
                Enemy = GetOrCreateMaterial(EnemyMatPath, shader, "M_Enemy", new Color(0.58f, 0.32f, 0.14f), 0f, 0.25f),
                Dark = GetOrCreateMaterial(DarkMatPath, shader, "M_Dark", new Color(0.07f, 0.07f, 0.09f), 0f, 0.15f),
                Player = GetOrCreateMaterial(PlayerMatPath, shader, "M_Player", new Color(0.14f, 0.52f, 0.95f), 0f, 0.60f),
                Coin = GetOrCreateMaterial(CoinMatPath, shader, "M_Coin", new Color(1.0f, 0.82f, 0.1f), 0.85f, 0.85f),
                Obstacle = GetOrCreateMaterial(ObstacleMatPath, shader, "M_Obstacle", new Color(0.85f, 0.12f, 0.12f), 0.20f, 0.40f),

                // Paleta andina de Tiwanaku
                Andesite = GetOrCreateMaterial(AndesiteMatPath, shader, "M_Andesita", new Color(0.42f, 0.41f, 0.38f), 0f, 0.18f),
                Sandstone = GetOrCreateMaterial(SandstoneMatPath, shader, "M_Arenisca", new Color(0.70f, 0.63f, 0.48f), 0f, 0.22f),
                Gold = GetOrCreateMaterial(GoldMatPath, shader, "M_Oro", new Color(0.95f, 0.74f, 0.24f), 0.75f, 0.85f),
                Turquoise = GetOrCreateMaterial(TurquoiseMatPath, shader, "M_Turquesa", new Color(0.12f, 0.56f, 0.55f), 0.15f, 0.55f),
                Terracotta = GetOrCreateMaterial(TerracottaMatPath, shader, "M_Terracota", new Color(0.62f, 0.29f, 0.20f), 0f, 0.25f),
                Ichu = GetOrCreateMaterial(IchuMatPath, shader, "M_Ichu", new Color(0.55f, 0.53f, 0.28f), 0f, 0.10f),
                Snow = GetOrCreateMaterial(SnowMatPath, shader, "M_Nieve", new Color(0.93f, 0.95f, 0.98f), 0f, 0.15f),
                Sun = GetOrCreateMaterial(SunMatPath, shader, "M_Sol", new Color(1.0f, 0.87f, 0.42f), 0.85f, 0.90f),
                Danger = GetOrCreateMaterial(DangerMatPath, shader, "M_Peligro", new Color(0.55f, 0.15f, 0.12f), 0.10f, 0.35f),
                PlayerTiwanaku = GetOrCreateMaterial(PlayerTiwanakuMatPath, shader, "M_Player_Tiwanaku", new Color(0.72f, 0.26f, 0.17f), 0f, 0.55f),

                // Paleta ampliada de la Fase 2 (piedra envejecida y altiplano)
                AndesiteLight = GetOrCreateMaterial(AndesiteLightMatPath, shader, "M_Andesita_Clara", new Color(0.58f, 0.56f, 0.51f), 0f, 0.16f),
                AndesiteDark = GetOrCreateMaterial(AndesiteDarkMatPath, shader, "M_Andesita_Oscura", new Color(0.30f, 0.30f, 0.29f), 0f, 0.20f),
                SandstoneLight = GetOrCreateMaterial(SandstoneLightMatPath, shader, "M_Arenisca_Clara", new Color(0.80f, 0.74f, 0.58f), 0f, 0.20f),
                Earth = GetOrCreateMaterial(EarthMatPath, shader, "M_Tierra", new Color(0.46f, 0.40f, 0.30f), 0f, 0.08f),
                Reed = GetOrCreateMaterial(ReedMatPath, shader, "M_Junco", new Color(0.36f, 0.42f, 0.22f), 0f, 0.12f),
                Moss = GetOrCreateMaterial(MossMatPath, shader, "M_Musgo", new Color(0.26f, 0.35f, 0.20f), 0f, 0.10f),
                FarRock = GetOrCreateMaterial(FarRockMatPath, shader, "M_Roca_Lejana", new Color(0.36f, 0.38f, 0.43f), 0f, 0.12f),
                Ember = GetOrCreateEmissiveMaterial(EmberMatPath, shader, "M_Brasa",
                    new Color(0.90f, 0.45f, 0.15f), new Color(1.0f, 0.56f, 0.20f), 3.0f),
                SolvedGlow = GetOrCreateEmissiveMaterial(SolvedGlowMatPath, shader, "M_Sello_Resuelto",
                    new Color(1.0f, 0.84f, 0.36f), new Color(1.0f, 0.80f, 0.30f), 2.4f)
            };
        }

        private static void RegisterSceneInBuildSettings()
        {
            var currentScenes = EditorBuildSettings.scenes;
            foreach (var s in currentScenes)
            {
                if (s.path == ScenePath) return;
            }

            var newBuildScenes = new EditorBuildSettingsScene[currentScenes.Length + 1];
            newBuildScenes[0] = new EditorBuildSettingsScene(ScenePath, true);
            for (int i = 0; i < currentScenes.Length; i++)
            {
                newBuildScenes[i + 1] = currentScenes[i];
            }
            EditorBuildSettings.scenes = newBuildScenes;
        }

        // ---------------------------------------------------------------------
        // Luces y cámara
        // ---------------------------------------------------------------------

        private static void BuildLighting(Transform parent)
        {
            GameObject dirLightGo = new GameObject("Directional Light");
            dirLightGo.transform.SetParent(parent);
            Light dirLight = dirLightGo.AddComponent<Light>();
            dirLight.type = LightType.Directional;
            dirLight.color = new Color(1.0f, 0.90f, 0.74f);
            dirLight.intensity = 1.55f;
            dirLight.shadows = LightShadows.Soft;

            // Bias alto: evita el "shadow acne" (franjas azuladas que parpadean
            // sobre las superficies grandes y planas al mover la cámara).
            dirLight.shadowBias = 0.12f;
            dirLight.shadowNormalBias = 1.0f;
            dirLight.shadowNearPlane = 0.2f;

            // Sol bajo de altiplano: sombras largas y luz cálida de tarde.
            dirLightGo.transform.rotation = Quaternion.Euler(38f, -32f, 0f);

            if (dirLightGo.GetComponent<UniversalAdditionalLightData>() == null)
            {
                dirLightGo.AddComponent<UniversalAdditionalLightData>();
            }

            // Luz de relleno fría: suaviza las caras en sombra (estilo cinematográfico).
            GameObject fillLightGo = new GameObject("Fill Light");
            fillLightGo.transform.SetParent(parent);
            Light fillLight = fillLightGo.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = new Color(0.55f, 0.66f, 0.88f);
            fillLight.intensity = 0.28f;
            fillLight.shadows = LightShadows.None;
            fillLightGo.transform.rotation = Quaternion.Euler(16f, 148f, 0f);

            if (fillLightGo.GetComponent<UniversalAdditionalLightData>() == null)
            {
                fillLightGo.AddComponent<UniversalAdditionalLightData>();
            }

            ApplyAtmosphere(dirLight);

            GameObject volumeGo = new GameObject("Global Volume");
            volumeGo.transform.SetParent(parent);
            Volume volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = GetOrCreateLevelVolume();
        }

        /// <summary>
        /// Configura cielo, niebla y luz ambiental del altiplano.
        /// </summary>
        private static void ApplyAtmosphere(Light sun)
        {
            RenderSettings.sun = sun;

            // Ambiente triple: cielo azul frío arriba, tierra cálida abajo.
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.40f, 0.47f, 0.60f);
            RenderSettings.ambientEquatorColor = new Color(0.56f, 0.52f, 0.43f);
            RenderSettings.ambientGroundColor = new Color(0.26f, 0.22f, 0.17f);
            RenderSettings.ambientIntensity = 1.0f;

            // Niebla atmosférica: da profundidad a la cordillera y al llano.
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0032f;
            RenderSettings.fogColor = new Color(0.62f, 0.68f, 0.76f);

            RenderSettings.skybox = GetOrCreateSkyMaterial();
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        }

        /// <summary>
        /// Cielo procedural del altiplano (degradado azul, horizonte cálido y sol visible).
        /// </summary>
        private static Material GetOrCreateSkyMaterial()
        {
            Material skyMaterial = AssetDatabase.LoadAssetAtPath<Material>(SkyMatPath);
            if (skyMaterial != null)
            {
                return skyMaterial;
            }

            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader == null)
            {
                return null;
            }

            skyMaterial = new Material(skyShader) { name = "M_Cielo_Altiplano" };

            if (skyMaterial.HasProperty("_SkyTint"))
            {
                skyMaterial.SetColor("_SkyTint", new Color(0.42f, 0.54f, 0.72f));
            }

            if (skyMaterial.HasProperty("_GroundColor"))
            {
                skyMaterial.SetColor("_GroundColor", new Color(0.38f, 0.33f, 0.26f));
            }

            if (skyMaterial.HasProperty("_AtmosphereThickness"))
            {
                skyMaterial.SetFloat("_AtmosphereThickness", 1.1f);
            }

            if (skyMaterial.HasProperty("_Exposure"))
            {
                skyMaterial.SetFloat("_Exposure", 1.25f);
            }

            if (skyMaterial.HasProperty("_SunDisk"))
            {
                skyMaterial.SetFloat("_SunDisk", 2f);
            }

            if (skyMaterial.HasProperty("_SunSize"))
            {
                skyMaterial.SetFloat("_SunSize", 0.045f);
            }

            AssetDatabase.CreateAsset(skyMaterial, SkyMatPath);
            return skyMaterial;
        }

        /// <summary>
        /// Perfil de post-procesado cinematográfico propio del nivel (no modifica el perfil por defecto).
        /// </summary>
        private static VolumeProfile GetOrCreateLevelVolume()
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(LevelVolumePath);
            if (profile != null)
            {
                return profile;
            }

            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "Tiwanaku_VolumeProfile";
            AssetDatabase.CreateAsset(profile, LevelVolumePath);

            Tonemapping tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.Override(TonemappingMode.ACES);

            ColorAdjustments colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.postExposure.Override(0.05f);
            colorAdjustments.contrast.Override(10f);
            colorAdjustments.saturation.Override(-4f);

            WhiteBalance whiteBalance = profile.Add<WhiteBalance>(true);
            whiteBalance.temperature.Override(8f);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.18f);
            bloom.scatter.Override(0.6f);

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.2f);
            vignette.smoothness.Override(0.45f);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static CameraFollow BuildCamera(Transform parent)
        {
            GameObject cameraGo = new GameObject("Main Camera");
            cameraGo.transform.SetParent(parent);
            cameraGo.tag = "MainCamera";

            Camera cam = cameraGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 1000f;

            if (cameraGo.GetComponent<UniversalAdditionalCameraData>() == null)
            {
                cameraGo.AddComponent<UniversalAdditionalCameraData>();
            }
            cameraGo.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            cameraGo.AddComponent<AudioListener>();
            cameraGo.transform.position = new Vector3(0f, 4.5f, -8.5f);
            cameraGo.transform.rotation = Quaternion.Euler(22f, 0f, 0f);

            return cameraGo.AddComponent<CameraFollow>();
        }

        private static PlayerHealth BuildPlayer(Transform parent, CameraFollow cameraFollow, LevelMaterials mats)
        {
            GameObject playerGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerGo.name = "Player";
            playerGo.transform.SetParent(parent);
            playerGo.transform.position = PlayerStartPosition;
            playerGo.transform.localScale = Vector3.one;
            playerGo.tag = "Player";

            Collider defaultCollider = playerGo.GetComponent<CapsuleCollider>();
            if (defaultCollider != null)
            {
                Object.DestroyImmediate(defaultCollider);
            }

            CharacterController charController = playerGo.AddComponent<CharacterController>();
            charController.height = 2.0f;
            charController.radius = 0.5f;
            charController.center = Vector3.zero;
            charController.stepOffset = 0.4f;

            PlayerMovement movement = playerGo.AddComponent<PlayerMovement>();
            movement.SetCameraTransform(cameraFollow.transform);

            PlayerHealth health = playerGo.AddComponent<PlayerHealth>();
            health.SetRespawnPosition(PlayerStartPosition);

            MeshRenderer playerRenderer = playerGo.GetComponent<MeshRenderer>();
            if (playerRenderer != null && mats.PlayerTiwanaku != null)
            {
                playerRenderer.sharedMaterial = mats.PlayerTiwanaku;
            }

            // Detalles provisionales de identidad andina (sin collider ni cambios de control)
            CreateLocalDecor(playerGo.transform, "PonchoBand", PrimitiveType.Cylinder,
                new Vector3(0f, -0.18f, 0f), new Vector3(1.08f, 0.12f, 1.08f), mats.Turquoise);
            CreateLocalDecor(playerGo.transform, "PonchoTrim", PrimitiveType.Cylinder,
                new Vector3(0f, -0.38f, 0f), new Vector3(1.04f, 0.08f, 1.04f), mats.Gold);
            CreateLocalDecor(playerGo.transform, "ChakanaEmblem", PrimitiveType.Cube,
                new Vector3(0f, 0.2f, 0.48f), new Vector3(0.18f, 0.18f, 0.05f), mats.Gold);

            // Avatar 3D (si existe en Assets/Art/Avatar): reemplaza visualmente la cápsula
            TiwanakuAvatarSetup.AttachTo(playerGo);

            return health;
        }

        // ---------------------------------------------------------------------
        // Construcción del nivel
        // ---------------------------------------------------------------------

        private static void BuildWorld(Transform parent, LevelMaterials mats)
        {
            Transform terrainRoot = CreateChildRoot(parent, "01_Terreno");
            Transform structureRoot = CreateChildRoot(parent, "02_Estructuras");
            Transform natureRoot = CreateChildRoot(parent, "03_Naturaleza");
            Transform horizonRoot = CreateChildRoot(parent, "04_Horizonte");

            // ---------------- Terreno caminable ----------------

            // Explanada de ichu junto al lago (z -6 .. 16)
            CreateGround(terrainRoot, "StartEsplanade", new Vector2(0f, 5f), new Vector2(26f, 22f), 0f, mats);

            // Escalinata ceremonial de acceso a Kalasasaya (z 16 .. 19)
            for (int i = 0; i < 3; i++)
            {
                CreateTerrace(terrainRoot, $"Stair_{i + 1}", new Vector2(0f, 16.5f + i), new Vector2(8f, 1f),
                    0.3f * (i + 1), mats);
            }

            // Terraza de Kalasasaya (z 19 .. 30)
            CreateTerrace(terrainRoot, "Kalasasaya", new Vector2(0f, 24.5f), new Vector2(16f, 11f), 1.2f, mats);

            // Canal de agua (z 30 .. 38) con balsa de piedra móvil
            GameObject canal = CreateBlock(terrainRoot, "Canal", new Vector3(0f, -1.4f, 34f),
                new Vector3(18f, 0.2f, 8.4f), mats.Water);
            // El agua es solo decorativa: si el jugador cae, reaparece en el último hito
            // en lugar de quedarse atrapado sobre una superficie sólida.
            Object.DestroyImmediate(canal.GetComponent<Collider>());
            BuildMovingPlatform(terrainRoot, mats, new Vector3(0f, 1.2f, 30.8f), new Vector3(0f, 1.2f, 37.2f));

            // Terraza del templo semisubterráneo (z 38 .. 48)
            CreateTerrace(terrainRoot, "TempleTerrace", new Vector2(0f, 43f), new Vector2(16f, 10f), 1.2f, mats);

            // Piedras de paso (z 48 .. 56)
            CreateStonePlatform(terrainRoot, "Stone_1", new Vector2(-2f, 50.75f), new Vector2(2.4f, 2f), 1.2f, mats);
            CreateStonePlatform(terrainRoot, "Stone_2", new Vector2(2f, 53.25f), new Vector2(2.4f, 2f), 1.2f, mats);
            CreateStonePlatform(terrainRoot, "Stone_3", new Vector2(0f, 55f), new Vector2(2.4f, 2f), 1.2f, mats);

            // Quebrada seca bajo las piedras de paso (solo visual, sin collider)
            CreateDecorBlock(terrainRoot, "Quebrada",
                new Vector3(0f, -1.53f, 52f), new Vector3(16f, 0.16f, 9f), mats.AndesiteDark, castShadows: false);

            // Avenida procesional (z 56 .. 72)
            CreateTerrace(terrainRoot, "ProcessionalAvenue", new Vector2(0f, 64f), new Vector2(20f, 16f), 1.2f, mats);

            // Plaza de la Puerta del Sol (z 72 .. 88)
            CreateTerrace(terrainRoot, "SunGatePlaza", new Vector2(0f, 80f), new Vector2(30f, 16f), 1.2f, mats);

            // Llanura del altiplano y caminos de piedra
            BuildAltiplano(terrainRoot, mats);
            BuildStonePaths(terrainRoot, mats);

            // ---------------- Estructuras ----------------

            // Altares de piedra con chakanas (zona inicial)
            for (int i = -1; i <= 1; i++)
            {
                GameObject altar = CreateBlock(structureRoot, $"StoneAltar_{i + 2}",
                    new Vector3(i * 2.6f, 0.9f, 10f), new Vector3(1.2f, 1.2f, 1.2f), mats.Sandstone);
                MarkStatic(altar);
            }

            // Columnas de piedra (sustituyen a las tuberías)
            CreateStoneColumn(structureRoot, "Column_1", new Vector3(3f, 1.2f, 42f), 1.6f, 0.8f, mats);
            CreateStoneColumn(structureRoot, "Column_2", new Vector3(-4f, 1.2f, 46f), 1.6f, 0.8f, mats);

            BuildKalasasayaComplex(structureRoot, mats);
            BuildTempleComplex(structureRoot, mats);
            BuildProcessionalAvenueStructures(structureRoot, mats);
            BuildSunGatePlazaStructures(structureRoot, mats);

            // ---------------- Naturaleza y horizonte ----------------

            BuildTiwanakuDecoration(natureRoot, mats);
            BuildVegetation(natureRoot, mats);
            BuildRocks(natureRoot, mats);
            BuildHorizon(horizonRoot, mats);
        }

        private static Transform CreateChildRoot(Transform parent, string name)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            return root.transform;
        }

        /// <summary>
        /// Marca un objeto estático para que Unity pueda agrupar su malla por lotes (batching)
        /// y reducir el número de draw calls en equipos moderados.
        /// </summary>
        private static void MarkStatic(GameObject go)
        {
            GameObjectUtility.SetStaticEditorFlags(go,
                StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
        }

        private static void BuildMovingPlatform(Transform parent, LevelMaterials mats, Vector3 pointA, Vector3 pointB)
        {
            GameObject platformRoot = new GameObject("MovingPlatform");
            platformRoot.transform.SetParent(parent);
            platformRoot.transform.position = pointA;

            // Zona de pasajeros (trigger) en la raíz
            BoxCollider riderZone = platformRoot.AddComponent<BoxCollider>();
            riderZone.isTrigger = true;
            riderZone.center = new Vector3(0f, 1.25f, 0f);
            riderZone.size = new Vector3(2.8f, 2.5f, 2.8f);

            MovingPlatform platform = platformRoot.AddComponent<MovingPlatform>();
            platform.Configure(pointA, pointB, 2.5f);

            // Balsa de piedra (malla sólida)
            GameObject slab = CreateBlock(platformRoot.transform, "Slab",
                platformRoot.transform.position + new Vector3(0f, -0.25f, 0f), new Vector3(3f, 0.5f, 3f), mats.Andesite);
            slab.transform.SetParent(platformRoot.transform);
            slab.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            slab.transform.localScale = new Vector3(3f, 0.5f, 3f);

            // Superficie arenisca para que la balsa se lea como piedra tallada
            CreateLocalBlock(platformRoot.transform, "SlabTop",
                new Vector3(0f, 0f, 0f), new Vector3(3f, 0.12f, 3f), mats.Sandstone);
        }

        private static void BuildTiwanakuDecoration(Transform parent, LevelMaterials mats)
        {
            // Monolitos junto al recorrido (piedra tallada con relieve de chakana)
            CreateMonolith(parent, "Monolith_1", new Vector3(-8f, 0f, 6f), 4f, 0f, mats);
            CreateMonolith(parent, "Monolith_2", new Vector3(9f, 0f, 12f), 3.4f, 12f, mats);
            CreateMonolith(parent, "Monolith_3", new Vector3(-8.5f, 1.2f, 24f), 4.2f, -8f, mats);
            CreateMonolith(parent, "Monolith_4", new Vector3(8.5f, 1.2f, 28f), 3.8f, 18f, mats);
            CreateMonolith(parent, "Monolith_5", new Vector3(-9f, 1.2f, 60f), 5f, 6f, mats);
            CreateMonolith(parent, "Monolith_6", new Vector3(9f, 1.2f, 66f), 4.4f, -15f, mats);

            // Chullpas (torres funerarias de inspiración andina) en los laterales
            CreateChullpa(parent, "Chullpa_1", new Vector3(-14f, 1.2f, 45f), 6f, mats);
            CreateChullpa(parent, "Chullpa_2", new Vector3(14f, 1.2f, 52f), 5f, mats);
            CreateChullpa(parent, "Chullpa_3", new Vector3(-14f, 1.2f, 76f), 5.5f, mats);
            CreateChullpa(parent, "Chullpa_4", new Vector3(14f, 1.2f, 84f), 6.2f, mats);

            // Nubes de altura con mallas facetadas (low-poly)
            Mesh cloudMesh = GetOrCreateRockMesh(CloudRockMeshPath, 91);
            Vector3[] cloudPositions =
            {
                new Vector3(-24f, 34f, 18f), new Vector3(28f, 40f, 44f),
                new Vector3(-32f, 37f, 78f), new Vector3(20f, 44f, 110f),
                new Vector3(-18f, 48f, 150f), new Vector3(36f, 42f, 6f),
                new Vector3(0f, 52f, 190f)
            };

            for (int i = 0; i < cloudPositions.Length; i++)
            {
                CreateMeshObject(parent, $"Cloud_{i + 1}", cloudMesh, new[] { mats.Cloud },
                    cloudPositions[i], new Vector3(0f, i * 37f, 0f),
                    new Vector3(9f + i, 2.4f, 5.5f + i * 0.5f), castShadows: false, markStatic: true);
            }
        }

        private static void CreateMonolith(Transform parent, string name, Vector3 basePosition, float height,
            float yaw, LevelMaterials mats)
        {
            // Raíz inclinada: da sensación de piedra milenaria asentada
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.position = basePosition;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 2.5f);
            MarkStatic(root);

            // Cuerpo principal
            CreateLocalDecor(root.transform, "Body", PrimitiveType.Cube,
                new Vector3(0f, height * 0.5f, 0f), new Vector3(1.7f, height, 1.1f), mats.Andesite);

            // Base hundida
            CreateLocalDecor(root.transform, "Base", PrimitiveType.Cube,
                new Vector3(0f, 0.15f, 0f), new Vector3(2.2f, 0.3f, 1.6f), mats.AndesiteDark);

            // Rostro tallado (ojos y boca) mirando al camino
            CreateLocalDecor(root.transform, "EyeLeft", PrimitiveType.Cube,
                new Vector3(-0.35f, height * 0.72f, -0.58f), new Vector3(0.26f, 0.26f, 0.08f), mats.Dark);
            CreateLocalDecor(root.transform, "EyeRight", PrimitiveType.Cube,
                new Vector3(0.35f, height * 0.72f, -0.58f), new Vector3(0.26f, 0.26f, 0.08f), mats.Dark);

            // Nariz y boca
            CreateLocalDecor(root.transform, "Nose", PrimitiveType.Cube,
                new Vector3(0f, height * 0.64f, -0.6f), new Vector3(0.18f, 0.32f, 0.1f), mats.AndesiteLight);
            CreateLocalDecor(root.transform, "Mouth", PrimitiveType.Cube,
                new Vector3(0f, height * 0.5f, -0.58f), new Vector3(0.55f, 0.12f, 0.08f), mats.Dark);

            // Chakana tallada en el pecho
            CreateLocalDecor(root.transform, "ReliefVertical", PrimitiveType.Cube,
                new Vector3(0f, height * 0.3f, -0.58f), new Vector3(0.16f, 0.55f, 0.06f), mats.Turquoise);
            CreateLocalDecor(root.transform, "ReliefHorizontal", PrimitiveType.Cube,
                new Vector3(0f, height * 0.3f, -0.59f), new Vector3(0.55f, 0.16f, 0.06f), mats.Turquoise);

            // Musgo y desgaste en un lateral
            CreateLocalDecor(root.transform, "Moss", PrimitiveType.Cube,
                new Vector3(0.62f, height * 0.28f, -0.35f), new Vector3(0.18f, height * 0.35f, 0.5f), mats.Moss);
        }

        private static void CreateChullpa(Transform parent, string name, Vector3 basePosition, float height,
            LevelMaterials mats)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.position = basePosition;
            MarkStatic(root);

            CreateLocalDecor(root.transform, "Tower", PrimitiveType.Cylinder,
                new Vector3(0f, height * 0.5f, 0f), new Vector3(2.4f, height * 0.5f, 2.4f), mats.Andesite);

            // Bandas de piedra (hiladas)
            for (int i = 1; i <= 3; i++)
            {
                CreateLocalDecor(root.transform, $"Band_{i}", PrimitiveType.Cylinder,
                    new Vector3(0f, height * (i / 4f), 0f), new Vector3(2.5f, 0.07f, 2.5f), mats.AndesiteDark);
            }

            CreateLocalDecor(root.transform, "Top", PrimitiveType.Cylinder,
                new Vector3(0f, height + 0.2f, 0f), new Vector3(2.8f, 0.2f, 2.8f), mats.Sandstone);

            // Puerta ritual
            CreateLocalDecor(root.transform, "Door", PrimitiveType.Cube,
                new Vector3(0f, 1.1f, -1.21f), new Vector3(0.7f, 1.6f, 0.1f), mats.Dark);
        }

        // ---------------------------------------------------------------------
        // Escenario del altiplano (Fase 2)
        // ---------------------------------------------------------------------

        /// <summary>
        /// Llanura decorativa del altiplano. No lleva collider para no alterar
        /// las caídas, los saltos entre piedras ni el respawn.
        /// </summary>
        private static void BuildAltiplano(Transform parent, LevelMaterials mats)
        {
            CreateDecorBlock(parent, "Altiplano_Llano",
                new Vector3(0f, -1.75f, 60f), new Vector3(340f, 0.4f, 380f), mats.Earth, castShadows: false);

            var rnd = new System.Random(2026);

            // Manchas de ichu a gran escala
            for (int i = 0; i < 40; i++)
            {
                float x = (float)(rnd.NextDouble() * 300.0 - 150.0);
                float z = (float)(rnd.NextDouble() * 340.0 - 80.0);
                if (Mathf.Abs(x) < 22f && z > -14f && z < 94f)
                {
                    continue;
                }

                float size = 8f + (float)rnd.NextDouble() * 12f;
                GameObject patch = CreateDecor(parent, $"Mancha_Ichu_{i + 1}", PrimitiveType.Cylinder,
                    new Vector3(x, -1.56f, z), new Vector3(size, 0.04f, size), mats.Ichu);
                patch.transform.rotation = Quaternion.Euler(0f, (float)(rnd.NextDouble() * 360.0), 0f);
            }
        }

        /// <summary>
        /// Caminos de lajas de piedra superpuestos al terreno caminable.
        /// </summary>
        private static void BuildStonePaths(Transform parent, LevelMaterials mats)
        {
            CreatePathSection(parent, "Camino_Explanada", -5.5f, 15.6f, 0f, 3.6f, mats, 11);
            CreatePathSection(parent, "Camino_Kalasasaya", 19.3f, 29.7f, 1.2f, 3.6f, mats, 13);
            CreatePathSection(parent, "Camino_Templo", 38.3f, 47.7f, 1.2f, 3.6f, mats, 12);
            CreatePathSection(parent, "Camino_Avenida", 56.3f, 71.7f, 1.2f, 4.4f, mats, 14);
            CreatePathSection(parent, "Camino_Plaza", 72.3f, 87.9f, 1.2f, 5.4f, mats, 15);
        }

        private static void CreatePathSection(Transform parent, string name, float fromZ, float toZ,
            float surfaceY, float width, LevelMaterials mats, int slabCount)
        {
            var rnd = new System.Random(name.Length * 131 + slabCount * 17);
            float step = (toZ - fromZ) / slabCount;

            for (int i = 0; i < slabCount; i++)
            {
                float z = fromZ + step * (i + 0.5f);
                float slabWidth = width * (0.84f + (float)rnd.NextDouble() * 0.16f);
                float jitterX = (float)(rnd.NextDouble() * 0.24 - 0.12);
                float angle = (float)(rnd.NextDouble() * 4.0 - 2.0);

                GameObject slab = CreateDecorBlock(parent, $"{name}_{i + 1}",
                    new Vector3(jitterX, surfaceY - 0.02f, z),
                    new Vector3(slabWidth, 0.08f, step - 0.22f), PickPathMaterial(rnd, mats), castShadows: false);
                slab.transform.rotation = Quaternion.Euler(0f, angle, 0f);
            }
        }

        private static Material PickPathMaterial(System.Random rnd, LevelMaterials mats)
        {
            double value = rnd.NextDouble();
            if (value < 0.55) return mats.Sandstone;
            if (value < 0.78) return mats.SandstoneLight;
            if (value < 0.92) return mats.AndesiteLight;
            return mats.Moss;
        }

        /// <summary>
        /// Complejo inspirado en Kalasasaya: columnas perimetrales, dinteles,
        /// muros en ruinas y altar central. La ruta central queda despejada.
        /// </summary>
        private static void BuildKalasasayaComplex(Transform parent, LevelMaterials mats)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 7.0f;

                for (int i = 0; i < 5; i++)
                {
                    float z = 20.6f + i * 2.0f;
                    CreateOrthostat(parent, $"Ortostato_{side}_{i + 1}", new Vector3(x, 1.2f, z), 2.7f, mats);
                }

                for (int i = 0; i < 4; i++)
                {
                    float z = 21.6f + i * 2.0f;
                    GameObject lintel = CreateBlock(parent, $"Dintel_{side}_{i + 1}",
                        new Vector3(x, 1.2f + 2.7f + 0.16f, z),
                        new Vector3(0.95f, 0.32f, 2.15f), mats.Sandstone);
                    MarkStatic(lintel);
                }

                CreateRuinedWall(parent, $"Muro_Kalasasaya_{side}", new Vector3(side * 7.8f, 1.2f, 24.5f),
                    10.2f, 0.9f, mats, true, 31 + side);
            }

            // Altar central de piedra
            GameObject altar = CreateBlock(parent, "Altar_Kalasasaya",
                new Vector3(0f, 1.4f, 24.5f), new Vector3(3.4f, 0.4f, 2.2f), mats.SandstoneLight);
            MarkStatic(altar);

            GameObject altarTop = CreateBlock(parent, "Altar_Kalasasaya_Top",
                new Vector3(0f, 1.68f, 24.5f), new Vector3(2.4f, 0.16f, 1.4f), mats.AndesiteDark);
            MarkStatic(altarTop);

            // Bloques caídos junto al altar (piedra desprendida)
            var rnd = new System.Random(404);
            for (int i = 0; i < 4; i++)
            {
                Vector3 position = new Vector3((float)(rnd.NextDouble() * 2.4 - 1.2), 1.32f, 26.6f + i * 0.45f);
                GameObject fallen = CreateBlock(parent, $"Bloque_Caido_{i + 1}", position,
                    new Vector3(1.0f, 0.24f, 0.7f), PickStoneMaterial(rnd, mats));
                fallen.transform.rotation = Quaternion.Euler(0f, (float)(rnd.NextDouble() * 20.0 - 10.0), 0f);
                MarkStatic(fallen);
            }
        }

        private static void CreateOrthostat(Transform parent, string name, Vector3 basePosition, float height,
            LevelMaterials mats)
        {
            GameObject pillar = CreateBlock(parent, name,
                new Vector3(basePosition.x, basePosition.y + height * 0.5f, basePosition.z),
                new Vector3(0.7f, height, 0.7f), mats.Andesite);
            pillar.transform.rotation = Quaternion.Euler(0f, (basePosition.z * 7f) % 5f - 2.5f, 0f);
            MarkStatic(pillar);

            GameObject capital = CreateBlock(parent, name + "_Capitel",
                new Vector3(basePosition.x, basePosition.y + height + 0.09f, basePosition.z),
                new Vector3(0.95f, 0.18f, 0.95f), mats.SandstoneLight);
            MarkStatic(capital);
        }

        /// <summary>
        /// Muro modular en ruinas con bloques de distintas alturas y piedras envejecidas.
        /// </summary>
        private static void CreateRuinedWall(Transform parent, string name, Vector3 start, float length,
            float height, LevelMaterials mats, bool alongZ, int seed)
        {
            var rnd = new System.Random(seed);
            int blocks = Mathf.Max(2, Mathf.RoundToInt(length / 1.15f));
            float blockLength = length / blocks;

            for (int i = 0; i < blocks; i++)
            {
                float offset = -length * 0.5f + blockLength * (i + 0.5f);
                float blockHeight = height * (0.55f + (float)rnd.NextDouble() * 0.7f);
                float y = start.y + blockHeight * 0.5f;
                Vector3 position = alongZ
                    ? new Vector3(start.x, y, start.z + offset)
                    : new Vector3(start.x + offset, y, start.z);
                Vector3 size = alongZ
                    ? new Vector3(0.7f, blockHeight, blockLength - 0.08f)
                    : new Vector3(blockLength - 0.08f, blockHeight, 0.7f);

                GameObject block = CreateBlock(parent, $"{name}_{i + 1}", position, size, PickStoneMaterial(rnd, mats));
                block.transform.rotation = Quaternion.Euler(0f, (float)(rnd.NextDouble() * 6.0 - 3.0), 0f);
                MarkStatic(block);

                // Segunda hilada parcial para reforzar la lectura de muro en ruinas
                if (rnd.NextDouble() < 0.45)
                {
                    float upperHeight = blockHeight * 0.5f;
                    GameObject upper = CreateBlock(parent, $"{name}_{i + 1}_Alta",
                        position + new Vector3(0f, blockHeight * 0.5f + upperHeight * 0.5f, 0f),
                        new Vector3(size.x * 0.85f, upperHeight, size.z * 0.85f), PickStoneMaterial(rnd, mats));
                    upper.transform.rotation = Quaternion.Euler(0f, (float)(rnd.NextDouble() * 8.0 - 4.0), 0f);
                    MarkStatic(upper);
                }
            }
        }

        private static Material PickStoneMaterial(System.Random rnd, LevelMaterials mats)
        {
            double value = rnd.NextDouble();
            if (value < 0.34) return mats.Andesite;
            if (value < 0.58) return mats.AndesiteLight;
            if (value < 0.78) return mats.AndesiteDark;
            if (value < 0.92) return mats.SandstoneLight;
            return mats.Moss;
        }

        /// <summary>
        /// Muros y elementos del templo semisubterráneo.
        /// </summary>
        private static void BuildTempleComplex(Transform parent, LevelMaterials mats)
        {
            CreateRuinedWall(parent, "Muro_Templo_Izq", new Vector3(-7.6f, 1.2f, 43f), 9.8f, 1.1f, mats, true, 71);
            CreateRuinedWall(parent, "Muro_Templo_Der", new Vector3(7.6f, 1.2f, 43f), 9.8f, 1.1f, mats, true, 73);

            // Hornacinas talladas en los muros
            for (int i = 0; i < 3; i++)
            {
                float z = 40.2f + i * 2.8f;
                CreateDecor(parent, $"Hornacina_Izq_{i + 1}", PrimitiveType.Cube,
                    new Vector3(-7.2f, 1.95f, z), new Vector3(0.16f, 0.7f, 0.5f), mats.Dark);
                CreateDecor(parent, $"Hornacina_Der_{i + 1}", PrimitiveType.Cube,
                    new Vector3(7.2f, 1.95f, z), new Vector3(0.16f, 0.7f, 0.5f), mats.Dark);
            }

            // Escalonamiento de acceso al patio
            for (int i = 0; i < 2; i++)
            {
                GameObject step = CreateBlock(parent, $"Escalon_Templo_{i + 1}",
                    new Vector3(0f, 1.3f + i * 0.2f, 38.7f - i * 0.55f),
                    new Vector3(4.0f, 0.2f, 0.55f), mats.SandstoneLight);
                MarkStatic(step);
            }

            // Piedra solar con relieve (fuera de la ruta central)
            GameObject solarStone = CreateBlock(parent, "Piedra_Solar",
                new Vector3(-3.4f, 1.55f, 45.5f), new Vector3(1.8f, 0.7f, 1.8f), mats.Andesite);
            MarkStatic(solarStone);

            GameObject solarDisc = CreateDecor(parent, "Piedra_Solar_Disco", PrimitiveType.Cylinder,
                new Vector3(-3.4f, 1.95f, 45.5f), new Vector3(1.1f, 0.06f, 1.1f), mats.Gold);
            solarDisc.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        /// <summary>
        /// Estelas y muros de la avenida procesional.
        /// </summary>
        private static void BuildProcessionalAvenueStructures(Transform parent, LevelMaterials mats)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 4; i++)
                {
                    float z = 57.5f + i * 3.6f;
                    CreateStele(parent, $"Estela_{side}_{i + 1}", new Vector3(side * 8.3f, 1.2f, z),
                        2.4f, side * 90f, mats);
                }

                CreateRuinedWall(parent, $"Muro_Avenida_{side}", new Vector3(side * 9.7f, 1.2f, 64f),
                    15.0f, 0.8f, mats, true, 91 + side);

                GameObject altar = CreateBlock(parent, $"Altar_Avenida_{side}",
                    new Vector3(side * 7.0f, 1.55f, 68.5f), new Vector3(1.6f, 0.7f, 1.6f), mats.Sandstone);
                MarkStatic(altar);
            }
        }

        /// <summary>
        /// Muros, estelas y braseros de la plaza de la Puerta del Sol.
        /// </summary>
        private static void BuildSunGatePlazaStructures(Transform parent, LevelMaterials mats)
        {
            CreateRuinedWall(parent, "Muro_Plaza_Izq", new Vector3(-14.2f, 1.2f, 80f), 15f, 1.0f, mats, true, 111);
            CreateRuinedWall(parent, "Muro_Plaza_Der", new Vector3(14.2f, 1.2f, 80f), 15f, 1.0f, mats, true, 112);
            CreateRuinedWall(parent, "Muro_Plaza_Fondo", new Vector3(0f, 1.2f, 87.2f), 27f, 0.9f, mats, false, 113);

            CreateStele(parent, "Estela_Plaza_1", new Vector3(-9.5f, 1.2f, 74.5f), 2.8f, 90f, mats);
            CreateStele(parent, "Estela_Plaza_2", new Vector3(9.5f, 1.2f, 74.5f), 2.8f, -90f, mats);
            CreateStele(parent, "Estela_Plaza_3", new Vector3(-9.5f, 1.2f, 86f), 3.0f, 90f, mats);
            CreateStele(parent, "Estela_Plaza_4", new Vector3(9.5f, 1.2f, 86f), 3.0f, -90f, mats);

            CreateBrazier(parent, "Brasero_Izq", new Vector3(-5.6f, 1.2f, 77.2f), mats);
            CreateBrazier(parent, "Brasero_Der", new Vector3(5.6f, 1.2f, 77.2f), mats);

            GameObject offering = CreateBlock(parent, "Piedra_Ofrenda",
                new Vector3(0f, 1.45f, 84.5f), new Vector3(2.2f, 0.5f, 1.4f), mats.Andesite);
            MarkStatic(offering);
        }

        private static void CreateStele(Transform parent, string name, Vector3 basePosition, float height,
            float yaw, LevelMaterials mats)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.position = basePosition;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            MarkStatic(root);

            GameObject body = CreateLocalBlock(root.transform, "Cuerpo",
                new Vector3(0f, height * 0.5f, 0f), new Vector3(0.9f, height, 0.55f), mats.Andesite);
            MarkStatic(body);

            GameObject baseBlock = CreateLocalBlock(root.transform, "Base",
                new Vector3(0f, 0.12f, 0f), new Vector3(1.3f, 0.24f, 0.9f), mats.AndesiteDark);
            MarkStatic(baseBlock);

            GameObject relief = CreateLocalDecor(root.transform, "Relieve_Solar", PrimitiveType.Cylinder,
                new Vector3(0f, height * 0.68f, -0.31f), new Vector3(0.42f, 0.04f, 0.42f), mats.Gold);
            relief.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }

        private static void CreateBrazier(Transform parent, string name, Vector3 basePosition, LevelMaterials mats)
        {
            GameObject baseBlock = CreateBlock(parent, name + "_Base",
                basePosition + new Vector3(0f, 0.45f, 0f), new Vector3(0.9f, 0.9f, 0.9f), mats.Andesite);
            MarkStatic(baseBlock);

            GameObject bowl = CreateBlock(parent, name + "_Copa",
                basePosition + new Vector3(0f, 1.0f, 0f), new Vector3(1.3f, 0.3f, 1.3f), mats.Sandstone);
            MarkStatic(bowl);

            CreateDecor(parent, name + "_Brasa", PrimitiveType.Sphere,
                basePosition + new Vector3(0f, 1.38f, 0f), new Vector3(0.7f, 0.55f, 0.7f), mats.Ember);

            GameObject lightGo = new GameObject(name + "_Light");
            lightGo.transform.SetParent(parent);
            lightGo.transform.position = basePosition + new Vector3(0f, 1.8f, 0f);
            Light brazierLight = lightGo.AddComponent<Light>();
            brazierLight.type = LightType.Point;
            brazierLight.color = new Color(1.0f, 0.6f, 0.26f);
            brazierLight.intensity = 2.2f;
            brazierLight.range = 7f;
            brazierLight.shadows = LightShadows.None;
        }

        /// <summary>
        /// Vegetación escasa del altiplano: matas de ichu y totoras junto al canal.
        /// </summary>
        private static void BuildVegetation(Transform parent, LevelMaterials mats)
        {
            Mesh tuftMesh = GetOrCreateTuftMesh(TuftMeshPath, 61, 7);
            var rnd = new System.Random(1507);

            float[] zoneHalfWidth = { 12f, 7.2f, 7.2f, 9.3f, 13.8f };
            float[] zoneZMin = { -5f, 19.2f, 38.2f, 56.2f, 72.5f };
            float[] zoneZMax = { 15f, 29.8f, 47.8f, 71.8f, 87f };
            float[] zoneFloorY = { 0f, 1.2f, 1.2f, 1.2f, 1.2f };

            for (int i = 0; i < 48; i++)
            {
                int zone = i % zoneHalfWidth.Length;
                float side = rnd.NextDouble() < 0.5 ? -1f : 1f;
                float lateral = 3.2f + (float)rnd.NextDouble() * Mathf.Max(0.1f, zoneHalfWidth[zone] - 3.2f);
                float x = side * lateral;
                float z = zoneZMin[zone] + (float)rnd.NextDouble() * (zoneZMax[zone] - zoneZMin[zone]);
                float scale = 0.55f + (float)rnd.NextDouble() * 0.75f;

                CreateMeshObject(parent, $"Ichu_{i + 1}", tuftMesh, new[] { mats.Ichu },
                    new Vector3(x, zoneFloorY[zone], z),
                    new Vector3(0f, (float)rnd.NextDouble() * 360f, 0f),
                    new Vector3(scale, scale * (0.8f + (float)rnd.NextDouble() * 0.5f), scale),
                    castShadows: false, markStatic: true);
            }

            Mesh reedMesh = GetOrCreateTuftMesh(ReedMeshPath, 83, 9);
            for (int i = 0; i < 16; i++)
            {
                float side = rnd.NextDouble() < 0.5 ? -1f : 1f;
                float x = side * (8.4f + (float)rnd.NextDouble() * 1.2f);
                float z = 30.3f + (float)rnd.NextDouble() * 7.2f;
                float scale = 0.7f + (float)rnd.NextDouble() * 0.5f;

                CreateMeshObject(parent, $"Totora_{i + 1}", reedMesh, new[] { mats.Reed },
                    new Vector3(x, -1.25f, z),
                    new Vector3(0f, (float)rnd.NextDouble() * 360f, 0f),
                    new Vector3(scale * 0.7f, scale * 2.2f, scale * 0.7f),
                    castShadows: false, markStatic: true);
            }

            // Matas dispersas por la llanura, lejos del recorrido
            for (int i = 0; i < 40; i++)
            {
                float x = (float)(rnd.NextDouble() * 240.0 - 120.0);
                float z = (float)(rnd.NextDouble() * 300.0 - 60.0);
                if (Mathf.Abs(x) < 22f && z > -14f && z < 94f)
                {
                    continue;
                }

                float scale = 0.9f + (float)rnd.NextDouble() * 1.2f;
                CreateMeshObject(parent, $"Ichu_Llano_{i + 1}", tuftMesh, new[] { mats.Ichu },
                    new Vector3(x, -1.55f, z),
                    new Vector3(0f, (float)rnd.NextDouble() * 360f, 0f),
                    new Vector3(scale, scale, scale), castShadows: false, markStatic: true);
            }
        }

        /// <summary>
        /// Rocas facetadas (low-poly) repartidas por el nivel y la llanura.
        /// </summary>
        private static void BuildRocks(Transform parent, LevelMaterials mats)
        {
            Mesh rockA = GetOrCreateRockMesh(RockMeshAPath, 17);
            Mesh rockB = GetOrCreateRockMesh(RockMeshBPath, 53);
            var rnd = new System.Random(2211);

            float[] zoneMinZ = { -4f, 19.5f, 38.6f, 56.5f, 73f };
            float[] zoneMaxZ = { 15f, 29.5f, 47.5f, 71.5f, 86.5f };
            float[] zoneFloorY = { 0f, 1.2f, 1.2f, 1.2f, 1.2f };
            float[] zoneMinX = { 5.0f, 4.6f, 5.0f, 5.6f, 5.0f };
            float[] zoneMaxX = { 12f, 6.9f, 6.9f, 8.8f, 13f };

            for (int i = 0; i < 30; i++)
            {
                int zone = i % zoneMinZ.Length;
                float side = rnd.NextDouble() < 0.5 ? -1f : 1f;
                float x = side * (zoneMinX[zone] + (float)rnd.NextDouble() * (zoneMaxX[zone] - zoneMinX[zone]));
                float z = zoneMinZ[zone] + (float)rnd.NextDouble() * (zoneMaxZ[zone] - zoneMinZ[zone]);
                float scale = 0.5f + (float)rnd.NextDouble() * 1.4f;

                CreateMeshObject(parent, $"Roca_{i + 1}", i % 2 == 0 ? rockA : rockB,
                    new[] { i % 5 == 0 ? mats.AndesiteDark : mats.AndesiteLight },
                    new Vector3(x, zoneFloorY[zone] - 0.1f, z),
                    new Vector3(0f, (float)rnd.NextDouble() * 360f, 0f),
                    new Vector3(scale * 1.2f, scale * 0.8f, scale),
                    castShadows: true, markStatic: true);
            }

            // Rocas grandes en la llanura
            for (int i = 0; i < 22; i++)
            {
                float x = (float)(rnd.NextDouble() * 240.0 - 120.0);
                float z = (float)(rnd.NextDouble() * 300.0 - 60.0);
                if (Mathf.Abs(x) < 18f && z > -10f && z < 90f)
                {
                    continue;
                }

                float scale = 1.5f + (float)rnd.NextDouble() * 3.5f;
                CreateMeshObject(parent, $"Roca_Llano_{i + 1}", i % 2 == 0 ? rockB : rockA,
                    new[] { mats.AndesiteDark },
                    new Vector3(x, -1.55f, z),
                    new Vector3(0f, (float)rnd.NextDouble() * 360f, 0f),
                    new Vector3(scale * 1.4f, scale * 0.7f, scale),
                    castShadows: false, markStatic: true);
            }
        }

        /// <summary>
        /// Cordillera low-poly alrededor del nivel, con cumbres nevadas y niebla.
        /// </summary>
        private static void BuildHorizon(Transform parent, LevelMaterials mats)
        {
            Mesh mountainA = GetOrCreateMountainMesh(MountainMeshAPath, 11, 9);
            Mesh mountainB = GetOrCreateMountainMesh(MountainMeshBPath, 29, 8);
            var rnd = new System.Random(3301);

            for (int i = 0; i < 16; i++)
            {
                float angle = Mathf.PI * 2f * i / 16f + (float)(rnd.NextDouble() * 0.2 - 0.1);
                float distance = 150f + (float)rnd.NextDouble() * 90f;
                float x = Mathf.Cos(angle) * distance;
                float z = Mathf.Sin(angle) * distance + 40f;
                float width = 90f + (float)rnd.NextDouble() * 70f;
                float height = 42f + (float)rnd.NextDouble() * 45f;

                CreateMeshObject(parent, $"Montana_{i + 1}", i % 2 == 0 ? mountainA : mountainB,
                    new[] { i % 3 == 0 ? mats.FarRock : mats.AndesiteDark, mats.Snow },
                    new Vector3(x, -6f, z), new Vector3(0f, (float)(rnd.NextDouble() * 360.0), 0f),
                    new Vector3(width, height, width), castShadows: false, markStatic: true);
            }

            // Serranías medias: transición entre el nivel y la cordillera
            for (int i = 0; i < 8; i++)
            {
                float angle = Mathf.PI * 2f * i / 8f + 0.4f;
                float distance = 120f + (float)rnd.NextDouble() * 40f;
                float x = Mathf.Cos(angle) * distance;
                float z = Mathf.Sin(angle) * distance + 40f;

                CreateMeshObject(parent, $"Serrania_{i + 1}", mountainA,
                    new[] { mats.Earth, mats.Ichu },
                    new Vector3(x, -2.2f, z), new Vector3(0f, (float)(rnd.NextDouble() * 360.0), 0f),
                    new Vector3(50f + (float)rnd.NextDouble() * 30f, 10f + (float)rnd.NextDouble() * 8f, 50f),
                    castShadows: false, markStatic: true);
            }
        }

        private static GameObject CreateMeshObject(Transform parent, string name, Mesh mesh, Material[] materials,
            Vector3 position, Vector3 eulerAngles, Vector3 scale, bool castShadows, bool markStatic)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(eulerAngles);
            go.transform.localScale = scale;

            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;

            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            if (!castShadows)
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }

            if (markStatic)
            {
                MarkStatic(go);
            }

            return go;
        }

        // ---------------------------------------------------------------------
        // Mallas low-poly reutilizables
        // ---------------------------------------------------------------------

        private static Mesh GetOrCreateMountainMesh(string path, int seed, int segments)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null)
            {
                return mesh;
            }

            mesh = BuildMountainMesh(seed, segments);
            mesh.name = Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>
        /// Montaña facetada con dos sub-mallas: roca (0) y nieve (1).
        /// </summary>
        private static Mesh BuildMountainMesh(int seed, int segments)
        {
            var rnd = new System.Random(seed);
            float[] ringHeights = { 0f, 0.24f, 0.48f, 0.70f, 0.88f, 1f };
            float[] ringRadii = { 1f, 0.82f, 0.60f, 0.38f, 0.18f, 0f };
            int rings = ringHeights.Length;

            Vector3[][] grid = new Vector3[rings][];
            for (int r = 0; r < rings; r++)
            {
                grid[r] = new Vector3[segments];
                for (int s = 0; s < segments; s++)
                {
                    float angle = Mathf.PI * 2f * s / segments + (float)(rnd.NextDouble() * 0.14 - 0.07);
                    float radius = ringRadii[r] * (0.80f + (float)rnd.NextDouble() * 0.40f);
                    float height = Mathf.Max(0f, ringHeights[r] + (float)(rnd.NextDouble() * 0.05 - 0.025));
                    grid[r][s] = new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);
                }
            }

            var vertices = new List<Vector3>();
            var rockTriangles = new List<int>();
            var snowTriangles = new List<int>();

            for (int r = 0; r < rings - 1; r++)
            {
                for (int s = 0; s < segments; s++)
                {
                    int next = (s + 1) % segments;
                    AddFlatTriangle(vertices, rockTriangles, snowTriangles,
                        grid[r][s], grid[r + 1][s], grid[r][next], 0.62f);
                    AddFlatTriangle(vertices, rockTriangles, snowTriangles,
                        grid[r][next], grid[r + 1][s], grid[r + 1][next], 0.62f);
                }
            }

            Mesh mesh = new Mesh { name = "SM_Montana" };
            mesh.SetVertices(vertices);
            mesh.subMeshCount = 2;
            mesh.SetTriangles(rockTriangles, 0);
            mesh.SetTriangles(snowTriangles, 1);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddFlatTriangle(List<Vector3> vertices, List<int> rockTriangles,
            List<int> snowTriangles, Vector3 a, Vector3 b, Vector3 c, float snowLine)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);

            float averageHeight = (a.y + b.y + c.y) / 3f;
            List<int> target = averageHeight >= snowLine ? snowTriangles : rockTriangles;
            target.Add(start);
            target.Add(start + 1);
            target.Add(start + 2);
        }

        private static Mesh GetOrCreateRockMesh(string path, int seed)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null)
            {
                return mesh;
            }

            mesh = BuildRockMesh(seed);
            mesh.name = Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>
        /// Roca irregular facetada (esfera de bajo poligonaje con jitter).
        /// </summary>
        private static Mesh BuildRockMesh(int seed)
        {
            const int segments = 7;
            const int rings = 4;
            var rnd = new System.Random(seed);

            Vector3[][] grid = new Vector3[rings + 1][];
            for (int r = 0; r <= rings; r++)
            {
                float phi = Mathf.PI * r / rings;
                float ringRadius = Mathf.Sin(phi);
                float ringY = Mathf.Cos(phi);
                grid[r] = new Vector3[segments];

                for (int s = 0; s < segments; s++)
                {
                    float angle = Mathf.PI * 2f * s / segments + (float)(rnd.NextDouble() * 0.16 - 0.08);
                    float jitter = 0.78f + (float)rnd.NextDouble() * 0.42f;
                    grid[r][s] = new Vector3(
                        Mathf.Cos(angle) * ringRadius * jitter,
                        ringY * (0.72f + (float)rnd.NextDouble() * 0.28f),
                        Mathf.Sin(angle) * ringRadius * jitter);
                }
            }

            var vertices = new List<Vector3>();
            var triangles = new List<int>();

            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s < segments; s++)
                {
                    int next = (s + 1) % segments;
                    AddTriangle(vertices, triangles, grid[r][s], grid[r][next], grid[r + 1][s]);
                    AddTriangle(vertices, triangles, grid[r][next], grid[r + 1][next], grid[r + 1][s]);
                }
            }

            Mesh mesh = new Mesh { name = "SM_Roca" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddTriangle(List<Vector3> vertices, List<int> triangles, Vector3 a, Vector3 b, Vector3 c)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
        }

        private static Mesh GetOrCreateTuftMesh(string path, int seed, int blades)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null)
            {
                return mesh;
            }

            mesh = BuildTuftMesh(seed, blades);
            mesh.name = Path.GetFileNameWithoutExtension(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>
        /// Mata de ichu: varias hojas triangulares de doble cara.
        /// </summary>
        private static Mesh BuildTuftMesh(int seed, int blades)
        {
            var rnd = new System.Random(seed);
            var vertices = new List<Vector3>();
            var triangles = new List<int>();

            for (int i = 0; i < blades; i++)
            {
                float angle = Mathf.PI * 2f * i / blades + (float)(rnd.NextDouble() * 0.6);
                Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 side = Vector3.Cross(Vector3.up, direction).normalized *
                               (0.05f + (float)rnd.NextDouble() * 0.03f);
                Vector3 tip = direction * (0.18f + (float)rnd.NextDouble() * 0.28f) +
                              Vector3.up * (0.65f + (float)rnd.NextDouble() * 0.45f);

                AddTriangle(vertices, triangles, -side, tip, side);
                AddTriangle(vertices, triangles, side, tip, -side);
            }

            Mesh mesh = new Mesh { name = "SM_Ichu" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>
        /// Bloque decorativo sin collider (para llanura y caminos).
        /// </summary>
        private static GameObject CreateDecorBlock(Transform parent, string name, Vector3 center, Vector3 size,
            Material material, bool castShadows = true)
        {
            GameObject go = CreateBlock(parent, name, center, size, material, castShadows);
            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Object.DestroyImmediate(collider);
            }

            MarkStatic(go);
            return go;
        }

        /// <summary>
        /// Material emisivo reutilizable (brasas y detalles luminosos).
        /// </summary>
        private static Material GetOrCreateEmissiveMaterial(string path, Shader shader, string materialName,
            Color color, Color emissionColor, float emissionIntensity)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            material = new Material(shader) { name = materialName };
            material.color = color;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emissionColor * emissionIntensity);
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void BuildObstacles(Transform parent, LevelMaterials mats)
        {
            CreateObstacle(parent, "Trap_1", new Vector3(2.5f, 1.2f, 21f), 1.2f, mats.Danger, false);
            CreateObstacle(parent, "Trap_2", new Vector3(-3f, 1.2f, 26f), 1.2f, mats.Danger, false);
            CreateObstacle(parent, "Trap_3", new Vector3(3f, 1.2f, 39.5f), 1.2f, mats.Danger, true);
            CreateObstacle(parent, "Trap_4", new Vector3(-3f, 1.2f, 44f), 1.2f, mats.Danger, false);
        }

        /// <summary>
        /// Construye la Puerta del Sol: dos pilares monolíticos, dintel con relieves,
        /// disco solar y la zona de meta del nivel.
        /// </summary>
        private static void BuildSunGate(Transform parent, LevelMaterials mats)
        {
            GameObject gateRoot = new GameObject("PuertaDelSol");
            gateRoot.transform.SetParent(parent);
            gateRoot.transform.position = new Vector3(0f, 1.2f, 80f);

            // Zona de meta entre los pilares
            BoxCollider trigger = gateRoot.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1.8f, 0f);
            trigger.size = new Vector3(4.2f, 3.6f, 2.4f);
            gateRoot.AddComponent<Goal>();

            Transform gate = gateRoot.transform;

            // Escalinata de acceso
            CreateLocalBlock(gate, "BaseStep_1", new Vector3(0f, 0.15f, -1.7f), new Vector3(7.4f, 0.3f, 1.2f), mats.Andesite);
            CreateLocalBlock(gate, "BaseStep_2", new Vector3(0f, 0.3f, -0.7f), new Vector3(7.8f, 0.3f, 1.4f), mats.Sandstone);

            // Pilares
            CreateLocalBlock(gate, "Pillar_Left", new Vector3(-2.7f, 3.4f, 0f), new Vector3(1.3f, 6.8f, 1.6f), mats.Andesite);
            CreateLocalBlock(gate, "Pillar_Right", new Vector3(2.7f, 3.4f, 0f), new Vector3(1.3f, 6.8f, 1.6f), mats.Andesite);

            // Dintel y relieves
            CreateLocalBlock(gate, "Lintel", new Vector3(0f, 7.1f, 0f), new Vector3(7.6f, 0.9f, 1.7f), mats.Sandstone);
            for (int i = -2; i <= 2; i++)
            {
                CreateLocalBlock(gate, $"Relief_{i + 3}", new Vector3(i * 1.15f, 7.1f, -0.9f),
                    new Vector3(0.55f, 0.45f, 0.12f), mats.Turquoise);
            }

            // Disco solar con rostro
            GameObject sunDisc = CreateLocalDecor(gate, "SunDisc", PrimitiveType.Cylinder,
                new Vector3(0f, 8.6f, 0f), new Vector3(2.6f, 0.14f, 2.6f), mats.Sun);
            sunDisc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            CreateLocalDecor(gate, "SunCenter", PrimitiveType.Cylinder,
                new Vector3(0f, 8.6f, -0.18f), new Vector3(1.1f, 0.05f, 1.1f), mats.Turquoise)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            CreateLocalDecor(gate, "SunEye_Left", PrimitiveType.Cube,
                new Vector3(-0.32f, 8.72f, -0.3f), new Vector3(0.2f, 0.2f, 0.08f), mats.Dark);
            CreateLocalDecor(gate, "SunEye_Right", PrimitiveType.Cube,
                new Vector3(0.32f, 8.72f, -0.3f), new Vector3(0.2f, 0.2f, 0.08f), mats.Dark);
            CreateLocalDecor(gate, "SunMouth", PrimitiveType.Cube,
                new Vector3(0f, 8.35f, -0.3f), new Vector3(0.5f, 0.12f, 0.08f), mats.Dark);

            // Rayos del sol
            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45f * Mathf.Deg2Rad;
                Vector3 rayPosition = new Vector3(Mathf.Cos(angle) * 1.75f, 8.6f + Mathf.Sin(angle) * 1.75f, -0.05f);
                GameObject ray = CreateLocalDecor(gate, $"SunRay_{i + 1}", PrimitiveType.Cube,
                    rayPosition, new Vector3(0.24f, 0.5f, 0.12f), mats.Gold);
                ray.transform.localRotation = Quaternion.Euler(0f, 0f, i * 45f);
            }

            // Estelas laterales que enmarcan la puerta
            CreateLocalDecor(gate, "Stele_Left", PrimitiveType.Cube,
                new Vector3(-5.6f, 2.2f, 0.8f), new Vector3(1.1f, 4.4f, 1.1f), mats.Terracotta);
            CreateLocalDecor(gate, "Stele_Right", PrimitiveType.Cube,
                new Vector3(5.6f, 2.2f, 0.8f), new Vector3(1.1f, 4.4f, 1.1f), mats.Terracotta);
        }

        /// <summary>
        /// Crea los guardianes de piedra que patrullan el nivel.
        /// </summary>
        private static void BuildEnemies(Transform parent, LevelMaterials mats)
        {
            // Explanada de ichu
            CreateEnemy(parent, "Guardian_1", new Vector3(-5f, 0f, 4f), 2f, 3f, 1, true, mats);
            CreateEnemy(parent, "Guardian_2", new Vector3(5f, 0f, 8f), 2f, 3f, -1, true, mats);

            // Terraza de Kalasasaya
            CreateEnemy(parent, "Guardian_3", new Vector3(-4f, 1.2f, 22f), 2.2f, 2.5f, 1, true, mats);
            CreateEnemy(parent, "Guardian_4", new Vector3(4f, 1.2f, 27f), 2.2f, 2f, -1, true, mats);

            // Terraza del templo
            CreateEnemy(parent, "Guardian_5", new Vector3(2f, 1.2f, 45f), 2.4f, 2f, -1, true, mats);

            // Avenida procesional: guardianes con espinas (no se pueden pisar)
            CreateEnemy(parent, "Guardian_Spiky_1", new Vector3(-4f, 1.2f, 60f), 1.8f, 2f, 1, false, mats);
            CreateEnemy(parent, "Guardian_Spiky_2", new Vector3(4f, 1.2f, 63f), 1.8f, 2f, -1, false, mats);
        }

        private static void CreateEnemy(Transform parent, string name, Vector3 basePosition, float speed,
            float patrolDistance, int direction, bool stompable, LevelMaterials mats)
        {
            GameObject enemyGo = new GameObject(name);
            enemyGo.transform.SetParent(parent);
            enemyGo.transform.position = basePosition;

            BoxCollider trigger = enemyGo.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.45f, 0f);
            trigger.size = new Vector3(1f, 0.9f, 1f);

            Enemy enemy = enemyGo.AddComponent<Enemy>();
            enemy.Configure(speed, patrolDistance, direction, stompable);
            if (!stompable)
            {
                enemyGo.AddComponent<RangedSentinel>();
            }
            else if (name == "Guardian_3" || name == "Guardian_5")
            {
                enemyGo.AddComponent<StoneGuardian>();
            }

            Material bodyMaterial = stompable ? mats.Andesite : mats.Danger;

            // Cuerpo de piedra
            CreateLocalDecor(enemyGo.transform, "Body", PrimitiveType.Sphere,
                new Vector3(0f, 0.45f, 0f), new Vector3(0.9f, 0.8f, 0.9f), bodyMaterial);

            // Ojos turquesa
            CreateLocalDecor(enemyGo.transform, "Eye_Left", PrimitiveType.Sphere,
                new Vector3(0.34f, 0.58f, 0.2f), new Vector3(0.18f, 0.18f, 0.12f), mats.Turquoise);
            CreateLocalDecor(enemyGo.transform, "Eye_Right", PrimitiveType.Sphere,
                new Vector3(0.34f, 0.58f, -0.2f), new Vector3(0.18f, 0.18f, 0.12f), mats.Turquoise);

            // Pies
            CreateLocalDecor(enemyGo.transform, "Foot_Left", PrimitiveType.Cube,
                new Vector3(-0.2f, 0.08f, 0f), new Vector3(0.3f, 0.16f, 0.42f), mats.Dark);
            CreateLocalDecor(enemyGo.transform, "Foot_Right", PrimitiveType.Cube,
                new Vector3(0.2f, 0.08f, 0f), new Vector3(0.3f, 0.16f, 0.42f), mats.Dark);

            if (!stompable)
            {
                // Espinas de pedernal del guardián blindado
                for (int i = -1; i <= 1; i++)
                {
                    GameObject spike = CreateLocalDecor(enemyGo.transform, $"Spike_{i + 2}", PrimitiveType.Cube,
                        new Vector3(0.3f * i, 0.95f, 0f), new Vector3(0.22f, 0.22f, 0.22f), mats.Dark);
                    spike.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                }
            }
        }

        private static void BuildCheckpoints(Transform parent, LevelMaterials mats)
        {
            CreateCheckpoint(parent, "Checkpoint_1", new Vector3(0f, 1.2f, 20.5f), mats);
            CreateCheckpoint(parent, "Checkpoint_2", new Vector3(0f, 1.2f, 39f), mats);
            CreateCheckpoint(parent, "Checkpoint_3", new Vector3(0f, 1.2f, 57f), mats);
        }

        private static void CreateCheckpoint(Transform parent, string name, Vector3 basePosition, LevelMaterials mats)
        {
            GameObject checkpointGo = new GameObject(name);
            checkpointGo.transform.SetParent(parent);
            checkpointGo.transform.position = basePosition;

            BoxCollider trigger = checkpointGo.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 1f, 0f);
            trigger.size = new Vector3(1.8f, 2f, 1.8f);

            Checkpoint checkpoint = checkpointGo.AddComponent<Checkpoint>();

            // Base de piedra
            CreateDecor(checkpointGo.transform, "Base", PrimitiveType.Cube,
                new Vector3(0f, 0.15f, 0f), new Vector3(1.1f, 0.3f, 1.1f), mats.Andesite, worldSpace: false);

            // Estela
            CreateDecor(checkpointGo.transform, "Stele", PrimitiveType.Cylinder,
                new Vector3(0f, 1.1f, 0f), new Vector3(0.16f, 1.1f, 0.16f), mats.Sandstone, worldSpace: false);

            // Disco solar (indicador que cambia de color al activarse)
            GameObject indicator = CreateDecor(checkpointGo.transform, "SunIndicator", PrimitiveType.Cylinder,
                new Vector3(0f, 2.3f, 0f), new Vector3(0.62f, 0.08f, 0.62f), mats.Gold, worldSpace: false);
            indicator.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            SerializedObject serializedCheckpoint = new SerializedObject(checkpoint);
            serializedCheckpoint.FindProperty("indicatorRenderer").objectReferenceValue = indicator.GetComponent<Renderer>();
            serializedCheckpoint.FindProperty("activeColor").colorValue = new Color(0.15f, 0.85f, 0.75f);
            serializedCheckpoint.ApplyModifiedPropertiesWithoutUndo();
        }

        private static int BuildCoins(Transform parent, LevelMaterials mats)
        {
            Vector3[] coinPositions =
            {
                // Explanada inicial
                new Vector3(0f, 1.2f, 3f),
                new Vector3(0f, 1.2f, 5f),
                new Vector3(0f, 1.2f, 7f),

                // Sobre los altares de piedra
                new Vector3(-2.6f, 2.7f, 10f),
                new Vector3(0f, 2.7f, 10f),
                new Vector3(2.6f, 2.7f, 10f),

                // Arco sobre la escalinata
                new Vector3(-2f, 1.8f, 16.5f),
                new Vector3(0f, 2.4f, 17.5f),
                new Vector3(2f, 1.8f, 18f),

                // Terraza de Kalasasaya
                new Vector3(-4f, 2.4f, 22f),
                new Vector3(0f, 2.4f, 24f),
                new Vector3(4f, 2.4f, 27f),

                // Sobre la balsa de piedra
                new Vector3(0f, 2.4f, 34f),

                // Terraza del templo
                new Vector3(-2.5f, 2.4f, 39.5f),
                new Vector3(2.5f, 2.4f, 43f),

                // Sobre las columnas de piedra
                new Vector3(3f, 4.0f, 42f),
                new Vector3(-4f, 4.0f, 46f),

                // Piedras de paso
                new Vector3(-2f, 2.4f, 50.5f),
                new Vector3(2f, 2.4f, 53.25f),
                new Vector3(0f, 2.4f, 55f),

                // Avenida procesional
                new Vector3(0f, 2.4f, 58f),
                new Vector3(0f, 2.4f, 62f),
                new Vector3(0f, 2.4f, 66f),
                new Vector3(0f, 2.4f, 70f)
            };

            for (int i = 0; i < coinPositions.Length; i++)
            {
                CreateChakana(parent, $"Chakana_{i + 1}", coinPositions[i], mats);
            }

            return coinPositions.Length;
        }

        /// <summary>
        /// Crea una chakana (cruz andina) dorada con el mismo comportamiento
        /// de recolección que las antiguas monedas.
        /// </summary>
        private static void CreateChakana(Transform parent, string name, Vector3 position, LevelMaterials mats)
        {
            GameObject chakanaGo = new GameObject(name);
            chakanaGo.transform.SetParent(parent);
            chakanaGo.transform.position = position;

            SphereCollider trigger = chakanaGo.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.65f;

            chakanaGo.AddComponent<Coin>();

            // Disco dorado
            GameObject disc = CreateLocalDecor(chakanaGo.transform, "Disc", PrimitiveType.Cylinder,
                Vector3.zero, new Vector3(0.8f, 0.08f, 0.8f), mats.Gold);
            disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            // Cruz andina escalonada en turquesa
            CreateLocalDecor(chakanaGo.transform, "CrossVertical", PrimitiveType.Cube,
                new Vector3(0f, 0f, -0.1f), new Vector3(0.12f, 0.62f, 0.06f), mats.Turquoise);
            CreateLocalDecor(chakanaGo.transform, "CrossHorizontal", PrimitiveType.Cube,
                new Vector3(0f, 0f, -0.11f), new Vector3(0.62f, 0.12f, 0.06f), mats.Turquoise);

            for (int i = 0; i < 4; i++)
            {
                float x = (i % 2 == 0) ? -0.22f : 0.22f;
                float y = (i < 2) ? 0.22f : -0.22f;
                CreateLocalDecor(chakanaGo.transform, $"CrossStep_{i + 1}", PrimitiveType.Cube,
                    new Vector3(x, y, -0.12f), new Vector3(0.18f, 0.18f, 0.06f), mats.Turquoise);
            }
        }

        // ---------------------------------------------------------------------
        // Interfaz
        // ---------------------------------------------------------------------

        // ---------------------------------------------------------------------
        // Acertijo de las tres piedras (Fase 5)
        // ---------------------------------------------------------------------

        /// <summary>
        /// Construye el mecanismo de las tres piedras giratorias y la puerta de piedra
        /// que bloquea el acceso a la plaza de la Puerta del Sol.
        /// Es una creación ficticia inspirada en patrones geométricos andinos:
        /// no representa un ritual ni un mecanismo histórico real.
        /// </summary>
        private static PuzzleManager BuildPuzzle(Transform parent, LevelMaterials mats)
        {
            // ---------------- Puerta de piedra (z 71.9) ----------------

            GameObject doorRoot = new GameObject("Puerta_Mecanismo");
            doorRoot.transform.SetParent(parent);
            doorRoot.transform.position = new Vector3(0f, 3.5f, 71.65f);

            // Losa móvil (conserva su collider hasta que el acertijo se resuelve)
            CreateLocalBlock(doorRoot.transform, "Losa", Vector3.zero,
                new Vector3(6.4f, 4.6f, 0.7f), mats.Sandstone);

            // Runas doradas en la cara que mira al jugador
            var runeRenderers = new List<Renderer>();

            GameObject sunDisc = CreateLocalDecor(doorRoot.transform, "Disco_Solar", PrimitiveType.Cylinder,
                new Vector3(0f, 0.75f, -0.39f), new Vector3(1.15f, 0.06f, 1.15f), mats.Gold);
            sunDisc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            runeRenderers.Add(sunDisc.GetComponent<Renderer>());

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject runeBar = CreateLocalDecor(doorRoot.transform, $"Runa_{side}", PrimitiveType.Cube,
                    new Vector3(side * 1.65f, 0.15f, -0.39f), new Vector3(0.42f, 2.3f, 0.07f), mats.Gold);
                runeRenderers.Add(runeBar.GetComponent<Renderer>());
            }

            // Muros laterales y dintel que enmarcan la puerta.
            // Los muros cubren todo el ancho de la plaza para que no se pueda
            // rodear la puerta saltando por el borde.
            CreateBlock(parent, "Muro_Puerta_Izq", new Vector3(-9.2f, 3.5f, 71.9f),
                new Vector3(12.0f, 4.6f, 1.0f), mats.AndesiteDark);
            CreateBlock(parent, "Muro_Puerta_Der", new Vector3(9.2f, 3.5f, 71.9f),
                new Vector3(12.0f, 4.6f, 1.0f), mats.AndesiteDark);
            CreateBlock(parent, "Dintel_Puerta", new Vector3(0f, 6.08f, 71.9f),
                new Vector3(13.6f, 0.56f, 1.15f), mats.SandstoneLight);

            for (int i = -1; i <= 1; i++)
            {
                GameObject crown = CreateBlock(parent, $"Remate_Puerta_{i + 2}",
                    new Vector3(i * 4.4f, 6.52f, 71.9f), new Vector3(3.6f, 0.35f, 1.05f), mats.Andesite);
                MarkStatic(crown);
            }

            PuzzleGate gate = doorRoot.AddComponent<PuzzleGate>();

            var runeLights = new Light[2];
            for (int i = 0; i < runeLights.Length; i++)
            {
                GameObject lightGo = new GameObject($"Luz_Runa_{i + 1}");
                lightGo.transform.SetParent(parent);
                lightGo.transform.position = new Vector3(i == 0 ? -1.7f : 1.7f, 4.2f, 70.2f);

                Light runeLight = lightGo.AddComponent<Light>();
                runeLight.type = LightType.Point;
                runeLight.color = new Color(1f, 0.64f, 0.32f);
                runeLight.range = 8f;
                runeLight.intensity = 0f;
                runeLight.shadows = LightShadows.None;
                runeLights[i] = runeLight;
            }

            gate.Configure(runeLights, runeRenderers.ToArray(), mats.Ember);

            // ---------------- Mecanismo de las tres piedras (z 63.4) ----------------

            float stoneZ = 63.4f;
            float[] stoneX = { -6.4f, -4.2f, -2.0f };
            Material[] sealMaterials = { mats.Turquoise, mats.Gold, mats.Terracotta, mats.Water };

            var blocks = new List<PuzzleBlock>();
            for (int b = 0; b < stoneX.Length; b++)
            {
                GameObject stoneRoot = new GameObject($"Piedra_Acertijo_{b + 1}");
                stoneRoot.transform.SetParent(parent);
                stoneRoot.transform.position = new Vector3(stoneX[b], 1.2f, stoneZ);

                // Base sólida (con collider) y tambor giratorio decorativo
                CreateLocalBlock(stoneRoot.transform, "Base", new Vector3(0f, 0.3f, 0f),
                    new Vector3(1.25f, 0.6f, 1.25f), mats.AndesiteDark);

                GameObject pivot = new GameObject("Giro");
                pivot.transform.SetParent(stoneRoot.transform, false);
                pivot.transform.localPosition = new Vector3(0f, 1.12f, 0f);

                CreateLocalDecor(pivot.transform, "Tambor", PrimitiveType.Cylinder,
                    Vector3.zero, new Vector3(0.95f, 0.52f, 0.95f), mats.Andesite);
                CreateLocalDecor(pivot.transform, "Tapa", PrimitiveType.Cylinder,
                    new Vector3(0f, 0.55f, 0f), new Vector3(0.98f, 0.06f, 0.98f), mats.SandstoneLight);

                // Cuatro sellos, uno por cara: chakana, sol, montaña y agua
                for (int s = 0; s < 4; s++)
                {
                    float yaw = s * 90f;
                    GameObject seal = CreateLocalDecor(pivot.transform, $"Sello_{s}", PrimitiveType.Cube,
                        Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, -0.47f),
                        new Vector3(0.42f, 0.34f, 0.06f), sealMaterials[s]);
                    seal.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                }

                // Aguja superior: señala la cara activa
                CreateLocalDecor(pivot.transform, "Aguja", PrimitiveType.Cube,
                    new Vector3(0f, 0.60f, -0.30f), new Vector3(0.16f, 0.10f, 0.5f), mats.Gold);

                PuzzleBlock block = stoneRoot.AddComponent<PuzzleBlock>();
                block.Configure(pivot.transform, 4);
                blocks.Add(block);
            }

            // Braseros que señalan el mecanismo
            CreateBrazier(parent, "Brasero_Acertijo_Izq", new Vector3(-7.9f, 1.2f, 62.1f), mats);
            CreateBrazier(parent, "Brasero_Acertijo_Der", new Vector3(1.0f, 1.2f, 62.1f), mats);

            // ---------------- Gestor del acertijo ----------------

            GameObject managerGo = new GameObject("Mecanismo_Acertijo");
            managerGo.transform.SetParent(parent);
            managerGo.transform.position = new Vector3(-4.2f, 1.2f, stoneZ);

            PuzzleManager puzzle = managerGo.AddComponent<PuzzleManager>();
            puzzle.blocks = blocks.ToArray();
            puzzle.gate = gate;
            puzzle.solution = new[] { 1, 2, 3 };
            puzzle.solvedStoneMaterial = mats.SolvedGlow;

            puzzle.celebrationLights = new Light[2];
            Vector3[] celebrationPositions =
            {
                new Vector3(-4.2f, 4.8f, stoneZ),
                new Vector3(0f, 5.4f, 70.6f)
            };

            for (int i = 0; i < celebrationPositions.Length; i++)
            {
                GameObject lightGo = new GameObject($"Luz_Acertijo_{i + 1}");
                lightGo.transform.SetParent(parent);
                lightGo.transform.position = celebrationPositions[i];

                Light celebrationLight = lightGo.AddComponent<Light>();
                celebrationLight.type = LightType.Point;
                celebrationLight.color = new Color(1f, 0.82f, 0.45f);
                celebrationLight.range = 14f;
                celebrationLight.intensity = 0f;
                celebrationLight.shadows = LightShadows.None;
                puzzle.celebrationLights[i] = celebrationLight;
            }

            return puzzle;
        }

        /// <summary>
        /// Crea la interfaz del acertijo (aviso de interacción, panel de sellos y banner
        /// de resolución) en un canvas propio, sin modificar el HUD existente.
        /// </summary>
        private static void BuildPuzzleUI(Transform parent, PuzzleManager puzzle)
        {
            GameObject canvasGo = new GameObject("PuzzleCanvas");
            canvasGo.transform.SetParent(parent);

            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // --- Aviso de interacción ---
            GameObject promptGo = CreatePanel(canvasGo.transform, "PuzzlePrompt",
                new Color(0.06f, 0.07f, 0.10f, 0.86f));
            RectTransform promptRect = promptGo.GetComponent<RectTransform>();
            promptRect.anchorMin = new Vector2(0.5f, 0f);
            promptRect.anchorMax = new Vector2(0.5f, 0f);
            promptRect.pivot = new Vector2(0.5f, 0f);
            promptRect.anchoredPosition = new Vector2(0f, 72f);
            promptRect.sizeDelta = new Vector2(820f, 78f);

            Text promptText = CreateText(promptGo.transform, "PromptText",
                "E  ·  EXAMINAR EL MECANISMO DE PIEDRA", 27, new Color(1f, 0.84f, 0.35f), TextAnchor.MiddleCenter);
            promptText.fontStyle = FontStyle.Bold;

            promptGo.SetActive(false);

            // --- Panel de los tres sellos ---
            GameObject panelGo = CreatePanel(canvasGo.transform, "PuzzlePanel",
                new Color(0.01f, 0.015f, 0.025f, 0.84f));
            RectTransform panelRect = panelGo.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            GameObject windowGo = CreatePanel(panelGo.transform, "StoneWindow",
                new Color(0.075f, 0.065f, 0.055f, 0.985f));
            RectTransform windowRect = windowGo.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.pivot = new Vector2(0.5f, 0.5f);
            windowRect.anchoredPosition = Vector2.zero;
            windowRect.sizeDelta = new Vector2(1500f, 820f);
            Outline windowOutline = windowGo.AddComponent<Outline>();
            windowOutline.effectColor = new Color(0.72f, 0.52f, 0.18f, 0.9f);
            windowOutline.effectDistance = new Vector2(4f, -4f);

            Text titleText = CreateAnchoredText(panelGo.transform, "Title",
                "MECANISMO DE LOS TRES CILINDROS", 44, new Color(1f, 0.84f, 0.35f),
                new Vector2(0f, 338f), new Vector2(1380f, 64f));

            Text clueText = CreateAnchoredText(panelGo.transform, "Clue",
                "«Primero el Sol, luego la Montaña, al final el Agua.»", 27,
                new Color(0.92f, 0.88f, 0.76f), new Vector2(0f, 248f), new Vector2(1340f, 82f));

            CreateAnchoredText(panelGo.transform, "Instructions",
                "OBJETIVO  ·  Gira cada cilindro hasta formar la secuencia indicada en la pista.", 22,
                new Color(0.60f, 0.90f, 0.85f), new Vector2(0f, 168f), new Vector2(1340f, 46f));

            var glyphTexts = new Text[3];
            var nameTexts = new Text[3];
            var buttons = new Button[3];

            for (int i = 0; i < 3; i++)
            {
                GameObject slotGo = CreatePanel(panelGo.transform, $"Piedra_{i + 1}",
                    new Color(0.10f, 0.11f, 0.15f, 0.96f));
                RectTransform slotRect = slotGo.GetComponent<RectTransform>();
                slotRect.anchorMin = new Vector2(0.5f, 0.5f);
                slotRect.anchorMax = new Vector2(0.5f, 0.5f);
                slotRect.pivot = new Vector2(0.5f, 0.5f);
                slotRect.anchoredPosition = new Vector2((i - 1) * 430f, -45f);
                slotRect.sizeDelta = new Vector2(370f, 330f);
                Outline slotOutline = slotGo.AddComponent<Outline>();
                slotOutline.effectColor = new Color(0.30f, 0.66f, 0.62f, 0.75f);
                slotOutline.effectDistance = new Vector2(2f, -2f);

                CreateAnchoredText(slotGo.transform, "SlotLabel", $"CILINDRO {i + 1}", 20,
                    new Color(1f, 0.84f, 0.35f), new Vector2(0f, 132f), new Vector2(330f, 30f));

                glyphTexts[i] = CreateAnchoredText(slotGo.transform, "Glyph", "◆", 86,
                    new Color(0.35f, 0.85f, 0.78f), new Vector2(0f, 58f), new Vector2(320f, 100f));

                nameTexts[i] = CreateAnchoredText(slotGo.transform, "Name", "Chakana", 28,
                    new Color(0.92f, 0.88f, 0.76f), new Vector2(0f, -25f), new Vector2(330f, 38f));

                buttons[i] = CreatePuzzleButton(slotGo.transform, "RotateButton", $"GIRAR  ·  TECLA {i + 1}",
                    new Vector2(0f, -112f), new Vector2(280f, 62f));
            }

            Text statusText = CreateAnchoredText(panelGo.transform, "Status",
                "PROGRESO  ·  0 DE 3 CILINDROS CORRECTOS", 27, new Color(1f, 0.84f, 0.35f),
                new Vector2(0f, -272f), new Vector2(1340f, 38f));

            CreateAnchoredText(panelGo.transform, "Hint",
                "USA 1, 2 Y 3 PARA GIRAR  ·  TAMBIÉN PUEDES HACER CLIC  ·  ESC O E PARA CERRAR", 20,
                new Color(0.84f, 0.84f, 0.90f, 0.92f), new Vector2(0f, -342f), new Vector2(1380f, 30f));

            panelGo.SetActive(false);

            // --- Banner de acertijo resuelto ---
            GameObject bannerGo = CreatePanel(canvasGo.transform, "PuzzleSolvedBanner",
                new Color(0.05f, 0.24f, 0.22f, 0.93f));
            RectTransform bannerRect = bannerGo.GetComponent<RectTransform>();
            bannerRect.anchorMin = new Vector2(0.5f, 0.5f);
            bannerRect.anchorMax = new Vector2(0.5f, 0.5f);
            bannerRect.pivot = new Vector2(0.5f, 0.5f);
            bannerRect.anchoredPosition = new Vector2(0f, 80f);
            bannerRect.sizeDelta = new Vector2(980f, 250f);

            Text bannerTitle = CreateAnchoredText(bannerGo.transform, "BannerTitle",
                "¡ACERTIJO RESUELTO!", 52, new Color(1f, 0.86f, 0.38f),
                new Vector2(0f, 42f), new Vector2(900f, 70f));

            Text bannerSubtitle = CreateAnchoredText(bannerGo.transform, "BannerSubtitle",
                "Los símbolos se alinearon. La puerta de piedra se ha abierto.", 28, new Color(0.90f, 0.92f, 0.88f),
                new Vector2(0f, -50f), new Vector2(900f, 46f));

            bannerGo.SetActive(false);

            // --- Conexión con el gestor ---
            puzzle.promptPanel = promptGo;
            puzzle.panel = panelGo;
            puzzle.titleText = titleText;
            puzzle.clueText = clueText;
            puzzle.slotGlyphTexts = glyphTexts;
            puzzle.slotNameTexts = nameTexts;
            puzzle.slotButtons = buttons;
            puzzle.statusText = statusText;
            puzzle.solvedBanner = bannerGo;
            puzzle.solvedBannerTitle = bannerTitle;
            puzzle.solvedBannerSubtitle = bannerSubtitle;
        }

        /// <summary>
        /// Botón dorado sencillo para el panel del acertijo.
        /// </summary>
        private static Button CreatePuzzleButton(Transform parent, string name, string label,
            Vector2 anchoredPosition, Vector2 size)
        {
            GameObject buttonGo = CreatePanel(parent, name, new Color(0.90f, 0.73f, 0.28f, 1f));
            RectTransform buttonRect = buttonGo.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRect.pivot = new Vector2(0.5f, 0.5f);
            buttonRect.anchoredPosition = anchoredPosition;
            buttonRect.sizeDelta = size;

            Image buttonImage = buttonGo.GetComponent<Image>();
            Button button = buttonGo.AddComponent<Button>();
            button.targetGraphic = buttonImage;

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.97f, 0.85f);
            colors.pressedColor = new Color(0.78f, 0.60f, 0.20f);
            colors.selectedColor = new Color(1f, 0.97f, 0.85f);
            button.colors = colors;

            CreateText(buttonGo.transform, "Label", label, 22,
                new Color(0.10f, 0.08f, 0.05f), TextAnchor.MiddleCenter);

            return button;
        }

        /// <summary>
        /// Texto anclado al centro de su contenedor con posición y tamaño explícitos.
        /// </summary>
        private static Text CreateAnchoredText(Transform parent, string name, string content,
            int fontSize, Color color, Vector2 anchoredPosition, Vector2 size)
        {
            Text text = CreateText(parent, name, content, fontSize, color, TextAnchor.MiddleCenter);
            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            return text;
        }

        private static void BuildUI(Transform parent, int totalCoins,
            out Text coinText, out Text livesText,
            out GameObject gameOverPanel, out Button restartButton,
            out GameObject victoryMessage, out GameObject levelCompletePanel,
            out Button levelCompleteButton, out Text levelCompleteCoinsText)
        {
            GameObject canvasGo = new GameObject("HUDCanvas");
            canvasGo.transform.SetParent(parent);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // --- Contador de chakanas (arriba a la izquierda) ---
            GameObject coinPanelGo = CreatePanel(canvasGo.transform, "CoinCounterPanel", new Color(0.05f, 0.05f, 0.08f, 0.75f));
            RectTransform coinPanelRect = coinPanelGo.GetComponent<RectTransform>();
            coinPanelRect.anchorMin = new Vector2(0f, 1f);
            coinPanelRect.anchorMax = new Vector2(0f, 1f);
            coinPanelRect.pivot = new Vector2(0f, 1f);
            coinPanelRect.anchoredPosition = new Vector2(30f, -30f);
            coinPanelRect.sizeDelta = new Vector2(340f, 94f);

            coinText = CreateText(coinPanelGo.transform, "CoinText", $"Chakanas: 0 / {totalCoins}",
                22, new Color(1.0f, 0.85f, 0.15f), TextAnchor.MiddleCenter);

            // --- Contador de vidas (arriba a la derecha) ---
            GameObject livesPanelGo = CreatePanel(canvasGo.transform, "LivesPanel", new Color(0.05f, 0.05f, 0.08f, 0.75f));
            RectTransform livesPanelRect = livesPanelGo.GetComponent<RectTransform>();
            livesPanelRect.anchorMin = new Vector2(1f, 1f);
            livesPanelRect.anchorMax = new Vector2(1f, 1f);
            livesPanelRect.pivot = new Vector2(1f, 1f);
            livesPanelRect.anchoredPosition = new Vector2(-30f, -30f);
            livesPanelRect.sizeDelta = new Vector2(280f, 65f);

            livesText = CreateText(livesPanelGo.transform, "LivesText", "Vidas: 3 \u2665",
                24, new Color(1.0f, 0.35f, 0.35f), TextAnchor.MiddleCenter);

            // --- Título del juego (arriba al centro) ---
            GameObject titlePanelGo = CreatePanel(canvasGo.transform, "TitlePanel", new Color(0.05f, 0.04f, 0.08f, 0.65f));
            RectTransform titlePanelRect = titlePanelGo.GetComponent<RectTransform>();
            titlePanelRect.anchorMin = new Vector2(0.5f, 1f);
            titlePanelRect.anchorMax = new Vector2(0.5f, 1f);
            titlePanelRect.pivot = new Vector2(0.5f, 1f);
            titlePanelRect.anchoredPosition = new Vector2(0f, -30f);
            titlePanelRect.sizeDelta = new Vector2(700f, 62f);

            CreateText(titlePanelGo.transform, "TitleText", "EL MISTERIO DE TIWANAKU",
                28, new Color(0.98f, 0.82f, 0.35f), TextAnchor.MiddleCenter);

            // --- Texto narrativo breve ---
            Text storyText = CreateText(canvasGo.transform, "StoryText",
                "Recupera las 24 chakanas y abre la Puerta del Sol antes del ocaso.",
                18, new Color(0.92f, 0.86f, 0.70f, 0.9f), TextAnchor.MiddleCenter);
            RectTransform storyRect = storyText.GetComponent<RectTransform>();
            storyRect.anchorMin = new Vector2(0.5f, 1f);
            storyRect.anchorMax = new Vector2(0.5f, 1f);
            storyRect.pivot = new Vector2(0.5f, 1f);
            storyRect.anchoredPosition = new Vector2(0f, -98f);
            storyRect.sizeDelta = new Vector2(820f, 28f);

            // --- Pista de controles (abajo) ---
            Text hintText = CreateText(canvasGo.transform, "HintText",
                "WASD / Flechas: moverte    ·    Espacio / A: saltar    ·    E: interactuar    ·    R: reiniciar",
                20, new Color(0.85f, 0.85f, 0.9f, 0.85f), TextAnchor.MiddleCenter);
            RectTransform hintRect = hintText.GetComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(0.5f, 0f);
            hintRect.offsetMin = new Vector2(0f, 20f);
            hintRect.offsetMax = new Vector2(0f, 60f);

            // --- Banner de todas las chakanas (oculto) ---
            victoryMessage = CreatePanel(canvasGo.transform, "VictoryMessage", new Color(0.05f, 0.28f, 0.30f, 0.88f));
            RectTransform victoryRect = victoryMessage.GetComponent<RectTransform>();
            victoryRect.anchorMin = new Vector2(0.5f, 1f);
            victoryRect.anchorMax = new Vector2(0.5f, 1f);
            victoryRect.pivot = new Vector2(0.5f, 1f);
            victoryRect.anchoredPosition = new Vector2(0f, -150f);
            victoryRect.sizeDelta = new Vector2(720f, 90f);

            CreateText(victoryMessage.transform, "VictoryText", "¡TODAS LAS CHAKANAS!",
                38, new Color(1.0f, 0.85f, 0.15f), TextAnchor.MiddleCenter);

            victoryMessage.SetActive(false);

            // --- Pantalla Game Over (oculta) ---
            gameOverPanel = BuildOverlayPanel(canvasGo.transform, "GameOverPanel",
                "EL SOL SE HA OCULTADO", "Los guardianes de Tiwanaku te han detenido.", "REINTENTAR (R)",
                new Color(0.95f, 0.45f, 0.30f), out restartButton, out _);

            // --- Pantalla Nivel Completado (oculta) ---
            levelCompletePanel = BuildOverlayPanel(canvasGo.transform, "LevelCompletePanel",
                "¡PUERTA DEL SOL ABIERTA!", "Has devuelto la luz a Tiwanaku.", "JUGAR DE NUEVO (R)",
                new Color(0.35f, 0.95f, 0.75f), out levelCompleteButton, out Transform levelCompleteWindow);

            levelCompleteCoinsText = CreateText(levelCompleteWindow, "CoinsSummary", $"Chakanas: 0 / {totalCoins}",
                24, new Color(0.9f, 0.92f, 0.95f), TextAnchor.MiddleCenter);
            RectTransform coinsSummaryRect = levelCompleteCoinsText.GetComponent<RectTransform>();
            coinsSummaryRect.anchorMin = new Vector2(0.5f, 0f);
            coinsSummaryRect.anchorMax = new Vector2(0.5f, 0f);
            coinsSummaryRect.pivot = new Vector2(0.5f, 0f);
            coinsSummaryRect.anchoredPosition = new Vector2(0f, 115f);
            coinsSummaryRect.sizeDelta = new Vector2(520f, 32f);

            // EventSystem compatible con New Input System
            GameObject eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.transform.SetParent(parent);
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();
        }

        /// <summary>
        /// Crea un panel a pantalla completa con título, subtítulo y botón de acción.
        /// </summary>
        private static GameObject BuildOverlayPanel(Transform parent, string name, string title,
            string subtitle, string buttonLabel, Color titleColor, out Button button, out Transform window)
        {
            GameObject overlayGo = CreatePanel(parent, name, new Color(0f, 0f, 0f, 0.8f));
            RectTransform overlayRect = overlayGo.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;

            GameObject windowGo = CreatePanel(overlayGo.transform, "Window", new Color(0.08f, 0.09f, 0.13f, 0.95f));
            window = windowGo.transform;
            RectTransform windowRect = windowGo.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.pivot = new Vector2(0.5f, 0.5f);
            windowRect.anchoredPosition = Vector2.zero;
            windowRect.sizeDelta = new Vector2(620f, 380f);

            Text titleText = CreateText(windowGo.transform, "Title", title, 40, titleColor, TextAnchor.MiddleCenter);
            RectTransform titleRect = titleText.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.offsetMin = new Vector2(20f, -130f);
            titleRect.offsetMax = new Vector2(-20f, -20f);

            Text subtitleText = CreateText(windowGo.transform, "Subtitle", subtitle, 24,
                new Color(0.85f, 0.87f, 0.92f), TextAnchor.MiddleCenter);
            RectTransform subtitleRect = subtitleText.GetComponent<RectTransform>();
            subtitleRect.anchorMin = new Vector2(0f, 1f);
            subtitleRect.anchorMax = new Vector2(1f, 1f);
            subtitleRect.pivot = new Vector2(0.5f, 1f);
            subtitleRect.offsetMin = new Vector2(20f, -200f);
            subtitleRect.offsetMax = new Vector2(-20f, -140f);

            GameObject buttonGo = CreatePanel(windowGo.transform, "ActionButton", new Color(1.0f, 0.82f, 0.1f, 1f));
            RectTransform buttonRect = buttonGo.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0f);
            buttonRect.anchorMax = new Vector2(0.5f, 0f);
            buttonRect.pivot = new Vector2(0.5f, 0f);
            buttonRect.anchoredPosition = new Vector2(0f, 40f);
            buttonRect.sizeDelta = new Vector2(340f, 70f);

            Image buttonImage = buttonGo.GetComponent<Image>();
            button = buttonGo.AddComponent<Button>();
            button.targetGraphic = buttonImage;

            CreateText(buttonGo.transform, "Label", buttonLabel, 24,
                new Color(0.08f, 0.08f, 0.1f), TextAnchor.MiddleCenter);

            overlayGo.SetActive(false);
            return overlayGo;
        }

        // ---------------------------------------------------------------------
        // Utilidades de construcción
        // ---------------------------------------------------------------------

        private static Material GetOrCreateMaterial(string path, Shader shader, string materialName,
            Color color, float metallic, float smoothness)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            material = new Material(shader) { name = materialName };
            material.color = color;

            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", metallic);
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void ApplyMaterial(GameObject go, Material material)
        {
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        /// <summary>
        /// Crea una isla de terreno con cuerpo de andesita y superficie de ichu (paja brava).
        /// </summary>
        private static void CreateGround(Transform parent, string name, Vector2 centerXZ, Vector2 sizeXZ,
            float topY, LevelMaterials mats, bool useStone = false)
        {
            if (useStone)
            {
                CreateBlock(parent, $"{name}_Body",
                    new Vector3(centerXZ.x, topY - 0.5f, centerXZ.y),
                    new Vector3(sizeXZ.x, 1f, sizeXZ.y), mats.Andesite, castShadows: false);
                return;
            }

            // Cuerpo de andesita. Su cara superior queda 0.02 m POR DEBAJO del ichu
            // para evitar caras coplanares (z-fighting) con la superficie caminable.
            // Se hunde 2 m para apoyarse visualmente en la llanura del altiplano.
            CreateBlock(parent, $"{name}_Body",
                new Vector3(centerXZ.x, topY - 0.14f - 1.0f, centerXZ.y),
                new Vector3(sizeXZ.x, 2f, sizeXZ.y), mats.Andesite, castShadows: false);

            // Capa de ichu en la superficie caminable (cara superior exactamente en topY)
            CreateBlock(parent, $"{name}_Ichu",
                new Vector3(centerXZ.x, topY - 0.08f, centerXZ.y),
                new Vector3(sizeXZ.x + 0.04f, 0.16f, sizeXZ.y + 0.04f), mats.Ichu, castShadows: false);
        }

        /// <summary>
        /// Crea una terraza ceremonial: cuerpo de andesita y losa superior de arenisca.
        /// </summary>
        private static void CreateTerrace(Transform parent, string name, Vector2 centerXZ, Vector2 sizeXZ,
            float topY, LevelMaterials mats)
        {
            // Cuerpo de andesita: su cara superior queda a topY - 0.12
            // y su base se hunde en la llanura del altiplano.
            CreateBlock(parent, $"{name}_Body",
                new Vector3(centerXZ.x, topY - 0.12f - 1.0f, centerXZ.y),
                new Vector3(sizeXZ.x, 2f, sizeXZ.y), mats.Andesite, castShadows: false);

            // Losa de arenisca de 0.14 m: sobresale 0.02 m por encima del cuerpo
            // para que no exista ninguna cara coplanar (evita el parpadeo del piso).
            CreateBlock(parent, $"{name}_Slab",
                new Vector3(centerXZ.x, topY - 0.07f, centerXZ.y),
                new Vector3(sizeXZ.x + 0.04f, 0.14f, sizeXZ.y + 0.04f), mats.Sandstone, castShadows: false);
        }

        /// <summary>
        /// Crea una plataforma de piedra de paso sobre el vacío.
        /// </summary>
        private static void CreateStonePlatform(Transform parent, string name, Vector2 centerXZ, Vector2 sizeXZ,
            float topY, LevelMaterials mats)
        {
            CreateBlock(parent, $"{name}_Body",
                new Vector3(centerXZ.x, topY - 0.10f - 0.5f, centerXZ.y),
                new Vector3(sizeXZ.x, 1f, sizeXZ.y), mats.Andesite, castShadows: false);

            CreateBlock(parent, $"{name}_Top",
                new Vector3(centerXZ.x, topY - 0.06f, centerXZ.y),
                new Vector3(sizeXZ.x + 0.08f, 0.12f, sizeXZ.y + 0.08f), mats.Sandstone, castShadows: false);
        }

        private static GameObject CreateBlock(Transform parent, string name, Vector3 center, Vector3 size, Material material,
            bool castShadows = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = center;
            go.transform.localScale = size;
            ApplyMaterial(go, material);

            // El terreno es plano y muy grande: si proyecta sombra sobre sí mismo
            // aparecen franjas (shadow acne) que parpadean al mover la cámara.
            if (!castShadows)
            {
                MeshRenderer blockRenderer = go.GetComponent<MeshRenderer>();
                if (blockRenderer != null)
                {
                    blockRenderer.shadowCastingMode = ShadowCastingMode.Off;
                }
            }

            return go;
        }

        /// <summary>
        /// Crea un cubo con posición y escala locales respecto al padre.
        /// </summary>
        private static GameObject CreateLocalBlock(Transform parent, string name, Vector3 localPosition,
            Vector3 localScale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            ApplyMaterial(go, material);
            return go;
        }

        /// <summary>
        /// Crea una pieza decorativa en coordenadas locales y sin collider.
        /// </summary>
        private static GameObject CreateLocalDecor(Transform parent, string name, PrimitiveType type,
            Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            ApplyMaterial(go, material);

            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Object.DestroyImmediate(collider);
            }

            return go;
        }

        private static void CreatePipe(Transform parent, string name, Vector3 baseCenter, float height,
            float radius, Material material)
        {
            GameObject bodyGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bodyGo.name = name;
            bodyGo.transform.SetParent(parent);
            bodyGo.transform.position = new Vector3(baseCenter.x, baseCenter.y + height * 0.5f, baseCenter.z);
            bodyGo.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
            ApplyMaterial(bodyGo, material);

            // Collider plano para poder saltar y quedar de pie sobre la tubería
            Collider primitiveCollider = bodyGo.GetComponent<Collider>();
            if (primitiveCollider != null)
            {
                Object.DestroyImmediate(primitiveCollider);
            }
            bodyGo.AddComponent<BoxCollider>();

            // Borde superior decorativo
            GameObject rimGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rimGo.name = name + "_Rim";
            rimGo.transform.SetParent(parent);
            rimGo.transform.position = new Vector3(baseCenter.x, baseCenter.y + height - 0.1f, baseCenter.z);
            rimGo.transform.localScale = new Vector3((radius + 0.12f) * 2f, 0.12f, (radius + 0.12f) * 2f);
            ApplyMaterial(rimGo, material);
            Object.DestroyImmediate(rimGo.GetComponent<Collider>());
        }

        /// <summary>
        /// Crea una columna de piedra con capitel cuadrado (sustituye a las tuberías).
        /// </summary>
        private static void CreateStoneColumn(Transform parent, string name, Vector3 baseCenter, float height,
            float radius, LevelMaterials mats)
        {
            GameObject bodyGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bodyGo.name = name;
            bodyGo.transform.SetParent(parent);
            bodyGo.transform.position = new Vector3(baseCenter.x, baseCenter.y + height * 0.5f, baseCenter.z);
            bodyGo.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);
            ApplyMaterial(bodyGo, mats.Andesite);

            // Collider plano para poder saltar y quedar de pie sobre la columna
            Collider primitiveCollider = bodyGo.GetComponent<Collider>();
            if (primitiveCollider != null)
            {
                Object.DestroyImmediate(primitiveCollider);
            }

            BoxCollider columnCollider = bodyGo.AddComponent<BoxCollider>();
            columnCollider.size = new Vector3(1f, 2f, 1f);

            // Capitel de arenisca
            CreateBlock(parent, name + "_Capital",
                new Vector3(baseCenter.x, baseCenter.y + height - 0.12f, baseCenter.z),
                new Vector3(radius * 2.4f, 0.24f, radius * 2.4f), mats.Sandstone);
        }

        private static void CreateTree(Transform parent, string name, Vector3 basePosition, float scale, LevelMaterials mats)
        {
            GameObject trunkGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunkGo.name = name + "_Trunk";
            trunkGo.transform.SetParent(parent);
            trunkGo.transform.position = basePosition + new Vector3(0f, scale, 0f);
            trunkGo.transform.localScale = new Vector3(0.4f * scale, scale, 0.4f * scale);
            ApplyMaterial(trunkGo, mats.Wood);
            Object.DestroyImmediate(trunkGo.GetComponent<Collider>());

            GameObject leavesGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leavesGo.name = name + "_Leaves";
            leavesGo.transform.SetParent(parent);
            leavesGo.transform.position = basePosition + new Vector3(0f, 2.7f * scale, 0f);
            leavesGo.transform.localScale = new Vector3(1.8f * scale, 1.5f * scale, 1.8f * scale);
            ApplyMaterial(leavesGo, mats.Hill);
            Object.DestroyImmediate(leavesGo.GetComponent<Collider>());
        }

        private static GameObject CreateDecor(Transform parent, string name, PrimitiveType type, Vector3 position,
            Vector3 scale, Material material, bool worldSpace = true)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = worldSpace ? position : parent.position + position;
            go.transform.localScale = scale;

            if (!worldSpace)
            {
                go.transform.localPosition = position;
                go.transform.localScale = scale;
            }

            ApplyMaterial(go, material);

            Collider collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Object.DestroyImmediate(collider);
            }

            return go;
        }

        private static void CreateObstacle(Transform parent, string name, Vector3 basePosition, float size,
            Material material, bool rotate)
        {
            GameObject obstacleGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacleGo.name = name;
            obstacleGo.transform.SetParent(parent);
            obstacleGo.transform.position = basePosition + new Vector3(0f, size * 0.5f, 0f);
            obstacleGo.transform.localScale = new Vector3(size, size, size);
            ApplyMaterial(obstacleGo, material);

            Obstacle obstacle = obstacleGo.AddComponent<Obstacle>();
            obstacle.Configure(1, rotate, 90f);
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            GameObject panelGo = new GameObject(name, typeof(RectTransform), typeof(Image));
            panelGo.transform.SetParent(parent, false);

            Image image = panelGo.GetComponent<Image>();
            image.color = color;

            return panelGo;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize,
            Color color, TextAnchor alignment)
        {
            GameObject textGo = new GameObject(name, typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(parent, false);

            RectTransform rect = textGo.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(15f, 0f);
            rect.offsetMax = new Vector2(-15f, 0f);

            Text text = textGo.GetComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Bold;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;

            // Sombra suave en el texto para máxima legibilidad
            Shadow shadow = textGo.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(2f, -2f);

            return text;
        }
    }
}
