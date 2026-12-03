using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Prueba automática del avatar en modo Play: lo hace correr en círculo, saltar y quedarse quieto,
/// y guarda fotos de perfil. Se activa creando Temp/avatar_playtest.flag con la carpeta de salida.
/// </summary>
[InitializeOnLoad]
public static class AvatarPlayTest
{
    private const string Flag = "Temp/avatar_playtest.flag";
    private const string Key = "AvatarPlayTest_dir";
    private static double start;
    private static GameObject player;
    private static CharacterController cc;
    private static Camera cam;
    private static RenderTexture rt;
    private static float angle, vy;
    private static double last, nextShot;
    private static int shot;
    private static bool jumped;

    static AvatarPlayTest()
    {
        EditorApplication.delayCall += Tick0;
    }

    private static void Tick0()
    {
        if (File.Exists(Flag))
        {
            // Salir de un Play previo y esperar a que se aplique el avatar antes de empezar
            if (EditorApplication.isPlaying) { EditorApplication.isPlaying = false; EditorApplication.delayCall += Tick0; return; }
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
                File.Exists("Temp/apply_avatar.flag")) { EditorApplication.delayCall += Tick0; return; }
            SessionState.SetString(Key, File.ReadAllText(Flag).Trim());
            File.Delete(Flag);
            EditorApplication.isPlaying = true;
            EditorApplication.delayCall += Tick0;
            return;
        }
        if (string.IsNullOrEmpty(SessionState.GetString(Key, ""))) return;
        if (!EditorApplication.isPlaying)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.delayCall += Tick0;
            return;
        }
        {
            start = 0;
            EditorApplication.update -= Update;
            EditorApplication.update += Update;
        }
    }

    private static void Update()
    {
        string dir = SessionState.GetString(Key, "");
        if (!EditorApplication.isPlaying || string.IsNullOrEmpty(dir)) return;
        double now = EditorApplication.timeSinceStartup;
        if (start == 0) { start = now; last = now; return; }
        double t = now - start;
        float dt = Mathf.Min((float)(now - last), 0.05f);
        last = now;
        if (t < 1.5) return;

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) { Finish("sin Player"); return; }
            var mv = player.GetComponent<CoinAdventure3D.PlayerMovement>();
            if (mv != null) mv.enabled = false;
            cc = player.GetComponent<CharacterController>();
            var go = new GameObject("TestCam");
            cam = go.AddComponent<Camera>();
            cam.fieldOfView = 35f;
            rt = new RenderTexture(360, 360, 24);
            cam.targetTexture = rt;
            Directory.CreateDirectory(dir);
            nextShot = t + 1.0;
            angle = 0f;
        }

        // Correr en círculo (radio 2,5 m a 6 m/s); salto a los 4 s; quieto desde los 6 s
        bool running = t < 6.0;
        float speed = running ? 6f : 0f;
        float radius = 2.5f;
        Vector3 center = player.transform.position - new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
        angle += speed / radius * dt;
        Vector3 tangent = new Vector3(-Mathf.Sin(angle), 0, Mathf.Cos(angle));
        if (!jumped && t > 4.0 && cc.isGrounded) { vy = 7f; jumped = true; }
        vy = cc.isGrounded && vy < 0 ? -2f : vy - 20f * dt;
        Vector3 target = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
        Vector3 move = (target - player.transform.position);
        move.y = vy * dt;
        cc.Move(running ? move : new Vector3(0, vy * dt, 0));
        if (running) player.transform.rotation = Quaternion.LookRotation(tangent);

        if (t >= nextShot && shot < 40)
        {
            // Cámara de perfil, desde fuera del círculo
            Vector3 outward = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            Vector3 p = player.transform.position;
            cam.transform.position = p + outward * 5f + Vector3.up * 0.6f;
            cam.transform.LookAt(p + Vector3.up * 0.1f);
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            RenderTexture.active = null;
            string label = t < 4.0 ? "correr" : t < 5.2 ? "salto" : t < 6.0 ? "aterriza" : "quieto";
            File.WriteAllBytes(Path.Combine(dir, $"{shot:00}_{label}.png"), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            shot++;
            nextShot = t + (t < 4.0 ? 0.1 : t < 5.4 ? 0.12 : 0.4);
        }
        if (t > 7.5 || shot >= 40) Finish("ok");
    }

    private static void Finish(string result)
    {
        Debug.Log($"[AvatarPlayTest] {result}, {shot} fotos");
        EditorApplication.update -= Update;
        SessionState.EraseString(Key);
        if (cam != null) Object.Destroy(cam.gameObject);
        player = null; shot = 0; jumped = false; vy = 0;
        EditorApplication.isPlaying = false;
    }
}
