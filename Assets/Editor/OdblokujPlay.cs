using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class OdblokujPlay
{
    static OdblokujPlay()
    {
        EditorSceneManager.playModeStartScene = null;
    }

    [MenuItem("Tools/Odblokuj Guzik Play")]
    public static void OdblokujRecznie()
    {
        EditorSceneManager.playModeStartScene = null;
        Debug.Log("Odblokowano guzik Play! Teraz zawsze uruchomi aktualnie otwarta scene.");
    }
}