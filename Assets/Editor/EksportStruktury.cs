using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class EksportStruktury
{
    [MenuItem("Tools/Eksportuj Strukture do Schowka")]
    public static void Eksportuj()
    {
        StringBuilder sb = new StringBuilder();

        // 1. Sceny w Build Settings / Build Profiles
        sb.AppendLine("=== BUILD SCENES ===");
        EditorBuildSettingsScene[] sceny = EditorBuildSettings.scenes;
        for (int i = 0; i < sceny.Length; i++)
        {
            sb.AppendLine($"[{i}] {(sceny[i].enabled ? "ON " : "OFF")} {sceny[i].path}");
        }
        sb.AppendLine();

        // 2. Aktywna scena
        Scene aktywnaScena = SceneManager.GetActiveScene();
        sb.AppendLine($"=== AKTYWNA SCENA: {aktywnaScena.name} ({aktywnaScena.path}) ===");
        GameObject[] rooty = aktywnaScena.GetRootGameObjects();
        for (int i = 0; i < rooty.Length; i++)
        {
            WypiszObiekt(rooty[i], 0, sb);
        }
        sb.AppendLine();

        // 3. Prefaby z wlasnymi skryptami lub aktualnie zaznaczone w Project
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

        string wynik = sb.ToString();
        EditorGUIUtility.systemCopyBuffer = wynik;

        string sciezkaPliku = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            "struktura_unity.txt"
        );
        File.WriteAllText(sciezkaPliku, wynik, Encoding.UTF8);

        Debug.Log($"Gotowe! Struktura skopiowana do schowka (Ctrl+V) i zapisana w: {sciezkaPliku}");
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