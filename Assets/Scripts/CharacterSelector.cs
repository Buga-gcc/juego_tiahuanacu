using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: guarda el personaje seleccionado y activa únicamente su modelo visual.
     * Qué modificar: cambiar el índice Selected elige otro avatar; cambiar la lista de avatares
     * altera las opciones disponibles. El movimiento sigue perteneciendo al mismo Player raíz.
     */
    /// <summary>
    /// Muestra en el Player solo el avatar elegido. La elección se guarda en PlayerPrefs
    /// para que se mantenga al cambiar de nivel, reiniciar o volver a abrir el juego.
    /// </summary>
    public sealed class CharacterSelector : MonoBehaviour
    {
        private const string PrefKey = "Tiwanaku.Character";

        public static readonly string[] Names = { "Carlos", "Belen" };

        [Tooltip("Un avatar por personaje, en el mismo orden que Names.")]
        public GameObject[] avatars;

        public static int Selected => Mathf.Clamp(PlayerPrefs.GetInt(PrefKey, 0), 0, Names.Length - 1);

        private void Awake()
        {
            Apply();
        }

        public static void Choose(int index)
        {
            PlayerPrefs.SetInt(PrefKey, index);
            PlayerPrefs.Save();
            foreach (CharacterSelector selector in FindObjectsByType<CharacterSelector>())
            {
                selector.Apply();
            }
        }

        private void Apply()
        {
            if (avatars == null) return;
            for (int i = 0; i < avatars.Length; i++)
            {
                if (avatars[i] != null) avatars[i].SetActive(i == Selected);
            }
        }
    }
}
