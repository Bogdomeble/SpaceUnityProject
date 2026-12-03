using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EksportStruktury
{
    [MenuItem("Tools/Eksportuj Caly Projekt do Schowka")]
    public static void EksportujCalyProjekt()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        string pierwotnaScena = SceneManager.GetActiveScene().path;
        StringBuilder sb = new StringBuilder();

        // 1. Lista scen w Build Settings
        WypiszBuildScenes(sb);

        // 2. Zbior wszystkich scen (Build Settings + ewentualne inne w Assets/Scenes)
        List<string> sciezkiScen = new List<string>();
        HashSet<string> dodaneSciezki = new HashSet<string>();

        foreach (EditorBuildSettingsScene bs in EditorBuildSettings.scenes)
        {
            if (!string.IsNullOrEmpty(bs.path) && File.Exists(bs.path) && dodaneSciezki.Add(bs.path))
            {
                sciezkiScen.Add(bs.path);
            }
        }

        if (AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            string[] guidyScen = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" });
            foreach (string guid in guidyScen)
            {
                string sciezka = AssetDatabase.GUIDToAssetPath(guid);
                if (File.Exists(sciezka) && dodaneSciezki.Add(sciezka))
                {
                    sciezkiScen.Add(sciezka);
                }
            }
        }

        // 3. Przejscie po wszystkich scenach bez przeklikiwania recznego
        for (int i = 0; i < sciezkiScen.Count; i++)
        {
            Scene scena = EditorSceneManager.OpenScene(sciezkiScen[i], OpenSceneMode.Single);
            sb.AppendLine($"=== SCENA: {scena.name} ({scena.path}) ===");
            GameObject[] rooty = scena.GetRootGameObjects();
            for (int r = 0; r < rooty.Length; r++)
            {
                WypiszObiekt(rooty[r], 0, sb);
            }
            sb.AppendLine();
        }

        // 4. Prefaby wypisane tylko RAZ na koncu
        WypiszPrefaby(sb);

        // 5. Powrot do pierwotnej sceny
        if (!string.IsNullOrEmpty(pierwotnaScena) && File.Exists(pierwotnaScena))
        {
            EditorSceneManager.OpenScene(pierwotnaScena, OpenSceneMode.Single);
        }

        ZapiszISkopiuj(sb.ToString());
    }

    [MenuItem("Tools/Eksportuj Tylko Aktywna Scene do Schowka")]
    public static void EksportujAktywnaScene()
    {
        StringBuilder sb = new StringBuilder();
        WypiszBuildScenes(sb);

        Scene aktywnaScena = SceneManager.GetActiveScene();
        sb.AppendLine($"=== AKTYWNA SCENA: {aktywnaScena.name} ({aktywnaScena.path}) ===");
        GameObject[] rooty = aktywnaScena.GetRootGameObjects();
        for (int i = 0; i < rooty.Length; i++)
        {
            WypiszObiekt(rooty[i], 0, sb);
        }
        sb.AppendLine();

        WypiszPrefaby(sb);
        ZapiszISkopiuj(sb.ToString());
    }

    static void WypiszBuildScenes(StringBuilder sb)
    {
        sb.AppendLine("=== BUILD SCENES ===");
        EditorBuildSettingsScene[] sceny = EditorBuildSettings.scenes;
        for (int i = 0; i < sceny.Length; i++)
        {
            sb.AppendLine($"[{i}] {(sceny[i].enabled ? "ON " : "OFF")} {sceny[i].path}");
        }
        sb.AppendLine();
    }

    static void WypiszPrefaby(StringBuilder sb)
    {
        sb.AppendLine("=== PREFABY Z WLASNYMI SKRYPTAMI / ZAZNACZONE ===");
        HashSet<string> zaznaczoneSciezki = new HashSet<string>();
        foreach (Object obj in Selection.objects)
        {
            string s = AssetDatabase.GetAssetPath(obj);
            if (!string.IsNullOrEmpty(s))
            {
                zaznaczoneSciezki.Add(s);
            }
        }

        string[] guidyPrefabow = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        foreach (string guid in guidyPrefabow)
        {
            string sciezka = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(sciezka);
            if (prefab == null) continue;

            if (zaznaczoneSciezki.Contains(sciezka) || MaWlasnySkrypt(prefab))
            {
                sb.AppendLine($"--- PREFAB: {sciezka} ---");
                WypiszObiekt(prefab, 0, sb);
                sb.AppendLine();
            }
        }
    }

    static void ZapiszISkopiuj(string wynik)
    {
        EditorGUIUtility.systemCopyBuffer = wynik;

        string sciezkaPliku = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            "struktura_unity.txt"
        );
        File.WriteAllText(sciezkaPliku, wynik, Encoding.UTF8);

        Debug.Log($"Gotowe! Calosc skopiowana do schowka (Ctrl+V) i zapisana w: {sciezkaPliku}");
    }

    static bool MaWlasnySkrypt(GameObject root)
    {
        MonoBehaviour[] skrypty = root.GetComponentsInChildren<MonoBehaviour>(true);
        for (int i = 0; i < skrypty.Length; i++)
        {
            if (skrypty[i] == null || string.IsNullOrEmpty(skrypty[i].GetType().Namespace))
            {
                return true;
            }
        }
        return false;
    }

    static void WypiszObiekt(GameObject go, int glebokosc, StringBuilder sb)
    {
        string wciecie = new string(' ', glebokosc * 2);
        string aktywny = go.activeSelf ? "" : " [NIEAKTYWNY]";
        string tag = go.tag != "Untagged" ? $" [Tag:{go.tag}]" : "";
        string layer = go.layer != 0 ? $" [Layer:{LayerMask.LayerToName(go.layer)}]" : "";
        string skala = go.transform.localScale != Vector3.one
            ? $" [Scale:{go.transform.localScale}]"
            : "";

        sb.AppendLine($"{wciecie}- {go.name}{aktywny}{tag}{layer}{skala}");

        Component[] komponenty = go.GetComponents<Component>();
        foreach (Component comp in komponenty)
        {
            if (comp == null)
            {
                sb.AppendLine($"{wciecie}    * [MISSING SCRIPT!]");
                continue;
            }

            if (comp is Transform)
            {
                if (glebokosc == 0 || go.name.ToLower().Contains("punkt"))
                {
                    sb.AppendLine($"{wciecie}    * Transform (localPos:{comp.transform.localPosition})");
                }
                continue;
            }

            if (comp is Collider col)
            {
                string trigger = col.isTrigger ? "Trigger" : "Solid";
                string en = col.enabled ? "" : " DISABLED";
                sb.AppendLine($"{wciecie}    * {comp.GetType().Name} ({trigger}{en})");
                continue;
            }

            if (comp is Rigidbody rb)
            {
                sb.AppendLine($"{wciecie}    * Rigidbody (Gravity:{rb.useGravity}, Kinematic:{rb.isKinematic})");
                continue;
            }

            bool czyWlasny = comp is MonoBehaviour && string.IsNullOrEmpty(comp.GetType().Namespace);
            if (!czyWlasny)
            {
                sb.AppendLine($"{wciecie}    * {comp.GetType().Name}");
                continue;
            }

            sb.AppendLine($"{wciecie}    * {comp.GetType().Name}:");
            WypiszPolaSkryptu(comp, wciecie + "        ", sb);
        }

        foreach (Transform dziecko in go.transform)
        {
            WypiszObiekt(dziecko.gameObject, glebokosc + 1, sb);
        }
    }

    static void WypiszPolaSkryptu(Component comp, string wciecie, StringBuilder sb)
    {
        SerializedObject so = new SerializedObject(comp);
        SerializedProperty prop = so.GetIterator();
        bool wejdzWDzieci = true;

        while (prop.NextVisible(wejdzWDzieci))
        {
            wejdzWDzieci = false;
            if (prop.name == "m_Script") continue;

            sb.AppendLine($"{wciecie}{prop.name} = {FormatujWartosc(prop)}");
        }
    }

    static string FormatujWartosc(SerializedProperty prop)
    {
        if (prop.isArray && prop.propertyType != SerializedPropertyType.String)
        {
            int len = prop.arraySize;
            if (len == 0) return "[]";

            List<string> elementy = new List<string>();
            for (int i = 0; i < len; i++)
            {
                elementy.Add(FormatujWartosc(prop.GetArrayElementAtIndex(i)));
            }
            return $"[{len}: {string.Join(", ", elementy)}]";
        }

        switch (prop.propertyType)
        {
            case SerializedPropertyType.ObjectReference:
                if (prop.objectReferenceValue != null)
                    return $"{prop.objectReferenceValue.name} ({prop.objectReferenceValue.GetType().Name})";
                return prop.objectReferenceEntityIdValue != EntityId.None ? "MISSING!" : "None";
            case SerializedPropertyType.Integer:
                return prop.intValue.ToString();
            case SerializedPropertyType.Float:
                return prop.floatValue.ToString("0.##");
            case SerializedPropertyType.Boolean:
                return prop.boolValue.ToString();
            case SerializedPropertyType.String:
                return $"\"{prop.stringValue}\"";
            case SerializedPropertyType.Enum:
                if (prop.enumDisplayNames != null &&
                    prop.enumValueIndex >= 0 &&
                    prop.enumValueIndex < prop.enumDisplayNames.Length)
                    return prop.enumDisplayNames[prop.enumValueIndex];
                return prop.enumValueIndex.ToString();
            case SerializedPropertyType.Vector2:
                return prop.vector2Value.ToString();
            case SerializedPropertyType.Vector3:
                return prop.vector3Value.ToString();
            case SerializedPropertyType.Color:
                return prop.colorValue.ToString();
            default:
                return prop.propertyType.ToString();
        }
    }
}