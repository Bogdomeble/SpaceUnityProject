using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class PorzadkowanieFolderow
{
    struct PlanPrzeniesienia
    {
        public string zrodlo;
        public string cel;
        public string folderDocelowy;
    }

    static readonly Dictionary<string, string> RozszerzeniaNaFoldery = new Dictionary<string, string>
    {
        { ".cs", "Assets/Scripts" },
        { ".prefab", "Assets/Prefabs" },
        { ".unity", "Assets/Scenes" },
        { ".mat", "Assets/Materials" },
        { ".wav", "Assets/Audio" },
        { ".mp3", "Assets/Audio" },
        { ".ogg", "Assets/Audio" },
        { ".aiff", "Assets/Audio" },
        { ".png", "Assets/Textures" },
        { ".jpg", "Assets/Textures" },
        { ".jpeg", "Assets/Textures" },
        { ".tga", "Assets/Textures" },
        { ".psd", "Assets/Textures" },
        { ".anim", "Assets/Animations" },
        { ".controller", "Assets/Animations" },
        { ".overrideController", "Assets/Animations" },
        { ".fbx", "Assets/Models" },
        { ".obj", "Assets/Models" },
        { ".blend", "Assets/Models" }
    };

    [MenuItem("Tools/Porzadkowanie/Podglad planu porzadkowania")]
    public static void Podglad()
    {
        List<PlanPrzeniesienia> plan = ZbudujPlan();
        if (plan.Count == 0)
        {
            EditorUtility.DisplayDialog("Porzadkowanie", "Brak luznych plikow do przeniesienia w Assets/ i Assets/Scenes/.", "OK");
            return;
        }

        foreach (PlanPrzeniesienia p in plan)
        {
            Debug.Log($"[Podglad] {p.zrodlo}  --->  {p.cel}");
        }

        EditorUtility.DisplayDialog(
            "Podglad gotowy",
            $"Znaleziono {plan.Count} plikow do uporzadkowania. Pelna liste zobaczysz w oknie Console.",
            "OK"
        );
    }

    [MenuItem("Tools/Porzadkowanie/Uporzadkuj luzne pliki (bezpiecznie)")]
    public static void Uporzadkuj()
    {
        List<PlanPrzeniesienia> plan = ZbudujPlan();
        if (plan.Count == 0)
        {
            EditorUtility.DisplayDialog("Porzadkowanie", "Wszystko jest juz na swoim miejscu!", "OK");
            return;
        }

        string podsumowanie = "";
        int limit = Mathf.Min(12, plan.Count);
        for (int i = 0; i < limit; i++)
        {
            podsumowanie += $"• {Path.GetFileName(plan[i].zrodlo)} -> {plan[i].folderDocelowy}/\n";
        }
        if (plan.Count > limit)
        {
            podsumowanie += $"... oraz {plan.Count - limit} innych plikow.";
        }

        bool zgoda = EditorUtility.DisplayDialog(
            "Potwierdz porzadkowanie",
            $"Przeniose {plan.Count} plikow przez AssetDatabase.MoveAsset (zachowujac powiazania):\n\n{podsumowanie}",
            "Przenies",
            "Anuluj"
        );

        if (!zgoda) return;

        int przeniesione = 0;
        foreach (PlanPrzeniesienia p in plan)
        {
            UpewnijFolder(p.folderDocelowy);

            string bladWalidacji = AssetDatabase.ValidateMoveAsset(p.zrodlo, p.cel);
            if (!string.IsNullOrEmpty(bladWalidacji))
            {
                Debug.LogWarning($"[Porzadkowanie] Pominieto {p.zrodlo}: {bladWalidacji}");
                continue;
            }

            string blad = AssetDatabase.MoveAsset(p.zrodlo, p.cel);
            if (string.IsNullOrEmpty(blad))
            {
                przeniesione++;
                Debug.Log($"[Porzadkowanie] Przeniesiono: {p.zrodlo} -> {p.cel}");
            }
            else
            {
                Debug.LogError($"[Porzadkowanie] Blad dla {p.zrodlo}: {blad}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Gotowe", $"Przeniesiono pomyslnie {przeniesione} z {plan.Count} plikow.", "OK");
    }

    static List<PlanPrzeniesienia> ZbudujPlan()
    {
        List<PlanPrzeniesienia> plan = new List<PlanPrzeniesienia>();
        SkanujKatalog("Assets", plan);
        SkanujKatalog("Assets/Scenes", plan);
        return plan;
    }

    static void SkanujKatalog(string folderUnity, List<PlanPrzeniesienia> plan)
    {
        string pelnaSciezka = folderUnity == "Assets"
            ? Application.dataPath
            : Path.Combine(Application.dataPath, folderUnity.Substring("Assets/".Length));

        if (!Directory.Exists(pelnaSciezka)) return;

        string[] pliki = Directory.GetFiles(pelnaSciezka, "*", SearchOption.TopDirectoryOnly);
        foreach (string plik in pliki)
        {
            string ext = Path.GetExtension(plik).ToLowerInvariant();
            if (ext == ".meta" || string.IsNullOrEmpty(ext)) continue;

            if (!RozszerzeniaNaFoldery.TryGetValue(ext, out string folderDocelowy)) continue;

            string nazwaPliku = Path.GetFileName(plik);
            string zrodloUnity = $"{folderUnity}/{nazwaPliku}";

            if (folderUnity == folderDocelowy) continue;

            plan.Add(new PlanPrzeniesienia
            {
                zrodlo = zrodloUnity,
                cel = $"{folderDocelowy}/{nazwaPliku}",
                folderDocelowy = folderDocelowy
            });
        }
    }

    static void UpewnijFolder(string sciezkaFolderu)
    {
        if (AssetDatabase.IsValidFolder(sciezkaFolderu)) return;

        string[] czesci = sciezkaFolderu.Split('/');
        string biezacy = czesci[0];
        for (int i = 1; i < czesci.Length; i++)
        {
            string nastepny = $"{biezacy}/{czesci[i]}";
            if (!AssetDatabase.IsValidFolder(nastepny))
            {
                AssetDatabase.CreateFolder(biezacy, czesci[i]);
            }
            biezacy = nastepny;
        }
    }
}