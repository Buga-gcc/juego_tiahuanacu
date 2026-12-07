using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Coloca los avatares 3D (Carlos y Belen) como cuerpos visibles del Player;
/// CharacterSelector muestra solo el elegido.
/// La cápsula del Player deja de dibujarse, pero conserva su CharacterController y scripts.
/// </summary>
[InitializeOnLoad]
public static class TiwanakuAvatarSetup
{
    // Medidas de cada modelo (lado derecho, en metros; el izquierdo es el espejo)
    private sealed class Character
    {
        public string ObjectName, Folder, MaterialName;
        public Vector2 Shoulder, Elbow, Wrist, HandTip; // (x, y)
        public float ArmMinX;   // a partir de este |x| un vértice pertenece al brazo
        public float ArmLower;  // grados para bajar los brazos desde la pose A

        public string ModelPath => Folder + "/avatar.obj";
        public string AlbedoPath => Folder + "/avatar_albedo.png";
        public string NormalPath => Folder + "/avatar_normal.png";
        public string MaterialPath => Folder + "/" + MaterialName + ".mat";
    }

    // El orden coincide con CharacterSelector.Names
    private static readonly Character[] Characters =
    {
        new Character
        {
            ObjectName = "Avatar", Folder = "Assets/Art/Avatar", MaterialName = "M_Avatar",
            Shoulder = new Vector2(0.20f, 1.44f), Elbow = new Vector2(0.40f, 1.22f),
            Wrist = new Vector2(0.55f, 1.00f), HandTip = new Vector2(0.63f, 0.85f),
            ArmMinX = 0.24f, ArmLower = 31f,
        },
        new Character
        {
            ObjectName = "Avatar_Belen", Folder = "Assets/Art/Avatar/Belen", MaterialName = "M_Avatar_Belen",
            Shoulder = new Vector2(0.18f, 1.42f), Elbow = new Vector2(0.32f, 1.21f),
            Wrist = new Vector2(0.45f, 0.99f), HandTip = new Vector2(0.52f, 0.83f),
            ArmMinX = 0.225f, ArmLower = 25f,
        },
    };
    private static readonly string[] Scenes = { "Assets/Scenes/MainScene.unity", "Assets/Scenes/Level2.unity" };
    private static readonly string[] OldDecor = { "PonchoBand", "PonchoTrim", "ChakanaEmblem" };

    // Si existe este archivo, el avatar se aplica solo al abrir/recompilar el editor (una vez).
    private const string PendingFlag = "Temp/apply_avatar.flag";

    static TiwanakuAvatarSetup()
    {
        if (File.Exists(PendingFlag)) EditorApplication.delayCall += RunPending;
    }

    private static void RunPending()
    {
        if (!File.Exists(PendingFlag)) return;
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
        {
            EditorApplication.delayCall += RunPending;
            return;
        }
        string previewDir = File.ReadAllText(PendingFlag).Trim();
        try { ApplyToAllScenes(); }
        catch (System.InvalidOperationException)
        {
            EditorApplication.delayCall += RunPending; // justo entrando/saliendo de Play: reintentar
            return;
        }
        File.Delete(PendingFlag);
        if (!string.IsNullOrEmpty(previewDir)) CapturePreview(previewDir);
    }

    // Foto de control: pose de paso y pose de salto, vistas de frente y de lado (no modifica la escena guardada)
    private static void CapturePreview(string dir)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        var anim = player != null ? player.GetComponentInChildren<CoinAdventure3D.AvatarProceduralAnimator>() : null;
        if (anim == null) return;
        Directory.CreateDirectory(dir);

        var camGo = new GameObject("PreviewCam") { hideFlags = HideFlags.HideAndDontSave };
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.8f, 0.85f, 0.9f);
        cam.fieldOfView = 30f;
        var rt = new RenderTexture(400, 600, 24);
        cam.targetTexture = rt;
        Transform pt = player.transform;
        Vector3 c = pt.position + Vector3.up * 0.1f;

        void Pose(float tR, float kR, float tL, float kL, float aR, float aL, float raise, float elbow)
        {
            anim.upperLegR.localRotation = Quaternion.Euler(tR, 0, 0); anim.lowerLegR.localRotation = Quaternion.Euler(kR, 0, 0);
            anim.upperLegL.localRotation = Quaternion.Euler(tL, 0, 0); anim.lowerLegL.localRotation = Quaternion.Euler(kL, 0, 0);
            anim.upperArmR.localRotation = Quaternion.AngleAxis(aR, Vector3.right) * Quaternion.AngleAxis(raise, Vector3.forward);
            anim.upperArmL.localRotation = Quaternion.AngleAxis(aL, Vector3.right) * Quaternion.AngleAxis(-raise, Vector3.forward);
            anim.lowerArmR.localRotation = Quaternion.Euler(-elbow, 0, 0); anim.lowerArmL.localRotation = Quaternion.Euler(-elbow, 0, 0);
        }
        void Shot(string name, Vector3 dirFromPlayer)
        {
            camGo.transform.position = c + dirFromPlayer.normalized * 6.5f;
            camGo.transform.LookAt(c);
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        // Pose de carrera (brazos bajados 30° desde la pose A y balanceados), igual que el animador
        Pose(-38, 8, 38, 45, 45, -45, -30, 70);
        Shot("paso_frente", pt.forward + Vector3.up * 0.15f);
        Shot("paso_lado", pt.right + Vector3.up * 0.15f);
        Pose(0, 0, 0, 0, 0, 0, 0, 0);

        cam.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGo);
        Debug.Log($"[Avatar] Vistas previas guardadas en {dir}");
    }

    [MenuItem("El misterio de Tiwanaku/Colocar avatar en el Player")]
    public static void ApplyToAllScenes()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string previous = EditorSceneManager.GetActiveScene().path;

        foreach (string scenePath in Scenes)
        {
            if (!File.Exists(scenePath)) continue;
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning($"[Avatar] No hay Player en {scenePath}");
                continue;
            }
            AttachTo(player);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[Avatar] Avatar colocado en {scenePath}");
        }

        if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
    }

    /// <summary>Pone los avatares como hijos del Player (reemplaza los anteriores). Usable al reconstruir escenas.</summary>
    public static bool AttachTo(GameObject player)
    {
        var avatars = new GameObject[Characters.Length];
        for (int i = 0; i < Characters.Length; i++)
        {
            avatars[i] = Attach(player, Characters[i]);
            if (avatars[i] == null) return false;
        }

        var selector = player.GetComponent<CoinAdventure3D.CharacterSelector>();
        if (selector == null) selector = player.AddComponent<CoinAdventure3D.CharacterSelector>();
        selector.avatars = avatars;
        EditorUtility.SetDirty(selector);
        for (int i = 1; i < avatars.Length; i++) avatars[i].SetActive(false);
        return true;
    }

    private static GameObject Attach(GameObject player, Character character)
    {
        GameObject model = PrepareAssets(character);
        if (model == null) return null;

        Transform old = player.transform.Find(character.ObjectName);
        if (old != null) Object.DestroyImmediate(old.gameObject);

        // Ocultar la cápsula y la decoración provisional (siguen existiendo, solo sin dibujarse)
        var capsuleRenderer = player.GetComponent<MeshRenderer>();
        if (capsuleRenderer != null) capsuleRenderer.enabled = false;
        foreach (string decor in OldDecor)
        {
            Transform decorT = player.transform.Find(decor);
            if (decorT != null) decorT.gameObject.SetActive(false);
        }

        Mesh skinned = BuildSkinnedMesh(model, character, out Bone[] bones);
        if (skinned == null) return null;

        var avatar = new GameObject(character.ObjectName);
        avatar.transform.SetParent(player.transform, false);

        // Escalar a la altura del CharacterController y apoyar los pies en su base
        var controller = player.GetComponent<CharacterController>();
        float height = controller != null ? controller.height : 2f;
        Vector3 center = controller != null ? controller.center : Vector3.zero;
        Bounds b = skinned.bounds;
        float scale = height / Mathf.Max(b.size.y, 0.01f);
        avatar.transform.localScale = Vector3.one * scale;
        avatar.transform.localPosition = new Vector3(
            center.x - b.center.x * scale,
            center.y - height * 0.5f - b.min.y * scale,
            center.z - b.center.z * scale);

        // Esqueleto (todas las rotaciones en identidad = pose original del modelo)
        var t = new Transform[bones.Length];
        for (int i = 0; i < bones.Length; i++)
        {
            t[i] = new GameObject(bones[i].Name).transform;
            Transform parent = bones[i].Parent >= 0 ? t[bones[i].Parent] : avatar.transform;
            t[i].SetParent(parent, false);
            Vector3 parentPos = bones[i].Parent >= 0 ? bones[bones[i].Parent].Start : Vector3.zero;
            t[i].localPosition = bones[i].Start - parentPos;
        }

        var body = new GameObject("Body");
        body.transform.SetParent(avatar.transform, false);
        var smr = body.AddComponent<SkinnedMeshRenderer>();
        var bindposes = new Matrix4x4[t.Length];
        for (int i = 0; i < t.Length; i++) bindposes[i] = t[i].worldToLocalMatrix * body.transform.localToWorldMatrix;
        skinned.bindposes = bindposes;
        EditorUtility.SetDirty(skinned);
        AssetDatabase.SaveAssets();

        smr.sharedMesh = skinned;
        smr.bones = t;
        smr.rootBone = t[0];
        smr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(character.MaterialPath);
        smr.shadowCastingMode = ShadowCastingMode.On;
        smr.updateWhenOffscreen = true;

        var anim = avatar.AddComponent<CoinAdventure3D.AvatarProceduralAnimator>();
        anim.armLower = character.ArmLower;
        Transform B(string n) => System.Array.Find(t, x => x.name == n);
        anim.hips = B("Hips"); anim.spine = B("Spine"); anim.chest = B("Chest"); anim.neck = B("Neck"); anim.head = B("Head");
        anim.upperLegL = B("UpperLeg_L"); anim.lowerLegL = B("LowerLeg_L"); anim.footL = B("Foot_L");
        anim.upperLegR = B("UpperLeg_R"); anim.lowerLegR = B("LowerLeg_R"); anim.footR = B("Foot_R");
        anim.upperArmL = B("UpperArm_L"); anim.lowerArmL = B("LowerArm_L");
        anim.upperArmR = B("UpperArm_R"); anim.lowerArmR = B("LowerArm_R");
        return avatar;
    }

    // ------------------------------------------------------------------
    // Auto-rig: esqueleto humanoide medido sobre cada modelo (pose A, pies en y=0, mira hacia +Z)
    // ------------------------------------------------------------------

    private struct Bone
    {
        public string Name; public int Parent; public Vector3 Start, End;
        public Bone(string name, int parent, Vector3 start, Vector3 end) { Name = name; Parent = parent; Start = start; End = end; }
    }

    private enum Region { Body, LegR, LegL, ArmR, ArmL }

    private static Bone[] Skeleton(Character c)
    {
        var list = new System.Collections.Generic.List<Bone>
        {
            new Bone("Hips", -1, new Vector3(0f, 0.92f, -0.01f), new Vector3(0f, 1.10f, -0.03f)),
            new Bone("Spine", 0, new Vector3(0f, 1.10f, -0.03f), new Vector3(0f, 1.30f, -0.04f)),
            new Bone("Chest", 1, new Vector3(0f, 1.30f, -0.04f), new Vector3(0f, 1.52f, -0.05f)),
            new Bone("Neck", 2, new Vector3(0f, 1.52f, -0.05f), new Vector3(0f, 1.66f, -0.03f)),
            new Bone("Head", 3, new Vector3(0f, 1.66f, -0.03f), new Vector3(0f, 1.90f, -0.02f)),
        };
        foreach (float s in new[] { 1f, -1f })
        {
            string side = s > 0 ? "_R" : "_L";
            int ul = list.Count;
            list.Add(new Bone("UpperLeg" + side, 0, new Vector3(s * 0.12f, 0.90f, -0.01f), new Vector3(s * 0.16f, 0.50f, -0.03f)));
            list.Add(new Bone("LowerLeg" + side, ul, new Vector3(s * 0.16f, 0.50f, -0.03f), new Vector3(s * 0.17f, 0.10f, -0.03f)));
            list.Add(new Bone("Foot" + side, ul + 1, new Vector3(s * 0.17f, 0.10f, -0.03f), new Vector3(s * 0.18f, 0.03f, 0.16f)));
            int ua = list.Count;
            list.Add(new Bone("UpperArm" + side, 2, new Vector3(s * c.Shoulder.x, c.Shoulder.y, -0.06f), new Vector3(s * c.Elbow.x, c.Elbow.y, -0.04f)));
            list.Add(new Bone("LowerArm" + side, ua, new Vector3(s * c.Elbow.x, c.Elbow.y, -0.04f), new Vector3(s * c.Wrist.x, c.Wrist.y, 0f)));
            list.Add(new Bone("Hand" + side, ua + 1, new Vector3(s * c.Wrist.x, c.Wrist.y, 0f), new Vector3(s * c.HandTip.x, c.HandTip.y, 0.03f)));
        }
        return list.ToArray();
    }

    private static Mesh BuildSkinnedMesh(GameObject model, Character character, out Bone[] bones)
    {
        bones = Skeleton(character);
        var mf = model.GetComponentInChildren<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) { Debug.LogError("[Avatar] El modelo no tiene malla"); return null; }

        Mesh mesh = Object.Instantiate(mf.sharedMesh);
        mesh.name = "avatar_skinned";
        // Llevar la malla a coordenadas del modelo (pies en y=0), por si el importador movió/escaló el nodo
        Matrix4x4 toModel = model.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix;
        Vector3[] v = mesh.vertices;
        Vector3[] n = mesh.normals;
        float minY = float.MaxValue;
        for (int i = 0; i < v.Length; i++) { v[i] = toModel.MultiplyPoint3x4(v[i]); minY = Mathf.Min(minY, v[i].y); }
        for (int i = 0; i < v.Length; i++) v[i].y -= minY;
        for (int i = 0; i < n.Length; i++) n[i] = toModel.MultiplyVector(n[i]).normalized;
        mesh.vertices = v;
        mesh.normals = n;
        mesh.RecalculateBounds();

        var weights = new BoneWeight[v.Length];
        var candidates = new System.Collections.Generic.List<int>();
        for (int i = 0; i < v.Length; i++)
        {
            candidates.Clear();
            Vector3 p = v[i];
            bool right = p.x >= 0f;
            string side = right ? "_R" : "_L";
            float ax = Mathf.Abs(p.x);
            if (p.y > 0.78f && p.y < 1.52f && ax > character.ArmMinX)
            {
                AddBones(candidates, bones, "UpperArm" + side, "LowerArm" + side, "Hand" + side, "Chest");
            }
            else if (p.y < 0.80f)
            {
                AddBones(candidates, bones, "UpperLeg" + side, "LowerLeg" + side, "Foot" + side);
            }
            else if (p.y < 0.88f)
            {
                AddBones(candidates, bones, "UpperLeg" + side, "Hips");
            }
            else
            {
                AddBones(candidates, bones, "Hips", "Spine", "Chest", "Neck", "Head");
                if (p.y > 1.38f) AddBones(candidates, bones, "UpperArm" + side);
            }
            weights[i] = Weigh(p, candidates, bones);
        }
        mesh.boneWeights = weights;

        // Si la malla ya existe se actualiza en su sitio, para no romper las referencias de las escenas
        string path = character.Folder + "/avatar_skinned.asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing == null)
        {
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }
        EditorUtility.CopySerialized(mesh, existing);
        Object.DestroyImmediate(mesh);
        return existing;
    }

    private static void AddBones(System.Collections.Generic.List<int> list, Bone[] bones, params string[] names)
    {
        foreach (string name in names)
        {
            int idx = System.Array.FindIndex(bones, b => b.Name == name);
            if (idx >= 0) list.Add(idx);
        }
    }

    // Peso por distancia al segmento de cada hueso: en las articulaciones se reparte entre los dos huesos
    private static BoneWeight Weigh(Vector3 p, System.Collections.Generic.List<int> candidates, Bone[] bones)
    {
        var scored = new System.Collections.Generic.List<(int idx, float w)>();
        foreach (int idx in candidates)
        {
            float d = DistanceToSegment(p, bones[idx].Start, bones[idx].End);
            scored.Add((idx, 1f / Mathf.Pow(d + 0.02f, 6f)));
        }
        scored.Sort((a, b) => b.w.CompareTo(a.w));
        while (scored.Count < 4) scored.Add((0, 0f));
        float total = scored[0].w + scored[1].w + scored[2].w + scored[3].w;
        return new BoneWeight
        {
            boneIndex0 = scored[0].idx, weight0 = scored[0].w / total,
            boneIndex1 = scored[1].idx, weight1 = scored[1].w / total,
            boneIndex2 = scored[2].idx, weight2 = scored[2].w / total,
            boneIndex3 = scored[3].idx, weight3 = scored[3].w / total,
        };
    }

    private static float DistanceToSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector3.Distance(p, a + ab * t);
    }

    private static GameObject PrepareAssets(Character character)
    {
        string ModelPath = character.ModelPath, AlbedoPath = character.AlbedoPath,
            NormalPath = character.NormalPath, MaterialPath = character.MaterialPath;
        if (AssetImporter.GetAtPath(ModelPath) is ModelImporter mi &&
            (mi.materialImportMode != ModelImporterMaterialImportMode.None || !mi.isReadable))
        {
            mi.materialImportMode = ModelImporterMaterialImportMode.None;
            mi.isReadable = true; // se leen los vértices para calcular los pesos del esqueleto
            mi.SaveAndReimport();
        }
        ConfigureTexture(AlbedoPath, false);
        ConfigureTexture(NormalPath, true);

        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            material = new Material(shader) { name = character.MaterialName };
            AssetDatabase.CreateAsset(material, MaterialPath);
        }
        var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>(AlbedoPath);
        var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(NormalPath);
        material.SetTexture("_BaseMap", albedo);
        material.SetTexture("_MainTex", albedo);
        material.SetColor("_BaseColor", Color.white);
        material.SetTexture("_BumpMap", normal);
        material.EnableKeyword("_NORMALMAP");
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Smoothness", 0.25f);
        material.SetFloat("_Cull", (float)CullMode.Off); // el modelo original es de doble cara
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssets();

        var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (model == null) Debug.LogError($"[Avatar] No se encontró {ModelPath}");
        return model;
    }

    private static void ConfigureTexture(string path, bool isNormal)
    {
        if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) return;
        var type = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        if (ti.textureType == type && ti.maxTextureSize == 2048) return;
        ti.textureType = type;
        ti.maxTextureSize = 2048;
        ti.SaveAndReimport();
    }
}
