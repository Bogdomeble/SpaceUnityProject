using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AutoNaprawaProjektu
{
    [MenuItem("Tools/Auto-Naprawa/Napraw Sceny i Prefaby (1 klik)")]
    public static void NaprawWszystko()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        string pierwotnaScena = SceneManager.GetActiveScene().path;
        int liczbaZmian = 0;

        liczbaZmian += NaprawKafelek1();
        liczbaZmian += NaprawKafelek2();
        liczbaZmian += NaprawKafelek3();

        liczbaZmian += NaprawScene("Platforma1", "POZIOM 1", 36f, 60f);
        liczbaZmian += NaprawScene("Platforma2", "POZIOM 2", 44f, 70f);
        liczbaZmian += NaprawScene("Platforma3", "POZIOM 3", 52f, 80f);

        AssetDatabase.SaveAssets();

        if (!string.IsNullOrEmpty(pierwotnaScena) && File.Exists(pierwotnaScena))
        {
            EditorSceneManager.OpenScene(pierwotnaScena, OpenSceneMode.Single);
        }

        EditorUtility.DisplayDialog(
            "Auto-Naprawa zakonczona",
            $"Zakonczono pomyslnie! Wykonano poprawek: {liczbaZmian}.\nSzczegoly znajdziesz w oknie Console.",
            "OK"
        );
    }

    static string ZnajdzPrefabPoNazwie(string nazwa)
    {
        string[] guidy = AssetDatabase.FindAssets($"{nazwa} t:Prefab", new[] { "Assets" });
        foreach (string guid in guidy)
        {
            string sciezka = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(sciezka) == nazwa)
            {
                return sciezka;
            }
        }
        return null;
    }

    static string ZnajdzScenePoNazwie(string nazwa)
    {
        string[] guidy = AssetDatabase.FindAssets($"{nazwa} t:Scene", new[] { "Assets" });
        foreach (string guid in guidy)
        {
            string sciezka = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(sciezka) == nazwa)
            {
                return sciezka;
            }
        }
        return null;
    }

    static int NaprawKafelek1()
    {
        string sciezka = ZnajdzPrefabPoNazwie("NaszKafelek1");
        if (sciezka == null) return 0;

        int zmiany = 0;
        GameObject root = PrefabUtility.LoadPrefabContents(sciezka);

        Transform podloga = root.transform.Find("Cube");
        if (podloga != null && podloga.CompareTag("Finish"))
        {
            podloga.tag = "Untagged";
            zmiany++;
            Debug.Log("[AutoNaprawa] NaszKafelek1: usunieto tag 'Finish' z podlogi Cube.");
        }

        if (zmiany > 0)
        {
            PrefabUtility.SaveAsPrefabAsset(root, sciezka);
        }
        PrefabUtility.UnloadPrefabContents(root);
        return zmiany;
    }

    static int NaprawKafelek2()
    {
        string sciezka = ZnajdzPrefabPoNazwie("NaszKafelek2");
        if (sciezka == null) return 0;

        int zmiany = 0;
        GameObject root = PrefabUtility.LoadPrefabContents(sciezka);

        // Usuwamy zduplikowany zagniezdzony kafelek w srodku
        for (int i = root.transform.childCount - 1; i >= 0; i--)
        {
            Transform dziecko = root.transform.GetChild(i);
            if (dziecko.GetComponent<KafelekPlatformy>() != null)
            {
                Object.DestroyImmediate(dziecko.gameObject);
                zmiany++;
                Debug.Log("[AutoNaprawa] NaszKafelek2: usunieto zagniezdzony duplikat KafelekPlatformy.");
            }
        }

        // Ustawiamy tag Finish na gorze SP_Mountain02 pod Przeszkoda3
        Transform gora = root.transform.Find("Przeszkoda3/SP_Mountain02");
        if (gora != null && !gora.CompareTag("Finish"))
        {
            gora.tag = "Finish";
            zmiany++;
            Debug.Log("[AutoNaprawa] NaszKafelek2: dodano tag 'Finish' do Przeszkoda3/SP_Mountain02.");
        }

        // Wzmacniamy CelZniszczalny na poziom 2
        ZniszczalnaPrzeszkoda cel = root.GetComponentInChildren<ZniszczalnaPrzeszkoda>(true);
        if (cel != null)
        {
            cel.maxHp = 2;
            cel.punktyZaZniszczenie = 100;
            cel.zasiegRuchuY = 0.8f;
            zmiany++;
            Debug.Log("[AutoNaprawa] NaszKafelek2: zaktualizowano CelZniszczalny (HP=2, ruch Y=0.8).");
        }

        if (zmiany > 0)
        {
            PrefabUtility.SaveAsPrefabAsset(root, sciezka);
        }
        PrefabUtility.UnloadPrefabContents(root);
        return zmiany;
    }

    static int NaprawKafelek3()
    {
        string sciezka = ZnajdzPrefabPoNazwie("NaszKafelek3");
        if (sciezka == null) return 0;

        int zmiany = 0;
        GameObject root = PrefabUtility.LoadPrefabContents(sciezka);

        ZniszczalnaPrzeszkoda cel = root.GetComponentInChildren<ZniszczalnaPrzeszkoda>(true);
        if (cel != null)
        {
            cel.maxHp = 3;
            cel.punktyZaZniszczenie = 150;
            cel.predkoscRuchu = 3.2f;
            cel.zasiegRuchuY = 1.2f;
            zmiany++;
            Debug.Log("[AutoNaprawa] NaszKafelek3: zaktualizowano CelZniszczalny (HP=3, ruch Y=1.2).");
        }

        if (zmiany > 0)
        {
            PrefabUtility.SaveAsPrefabAsset(root, sciezka);
        }
        PrefabUtility.UnloadPrefabContents(root);
        return zmiany;
    }

    static int NaprawScene(string nazwaSceny, string nazwaPoziomu, float predkosc, float maksPredkosc)
    {
        string sciezka = ZnajdzScenePoNazwie(nazwaSceny);
        if (sciezka == null)
        {
            Debug.LogWarning($"[AutoNaprawa] Nie znaleziono sceny: {nazwaSceny}");
            return 0;
        }

        int zmiany = 0;
        Scene scena = EditorSceneManager.OpenScene(sciezka, OpenSceneMode.Single);

        GeneratorPodloza generator = Object.FindFirstObjectByType<GeneratorPodloza>();
        if (generator != null)
        {
            generator.transform.position = Vector3.zero;
            generator.nazwaPoziomu = nazwaPoziomu;
            generator.predkoscRuchu = predkosc;
            generator.maksPredkoscRuchu = maksPredkosc;
            EditorUtility.SetDirty(generator);
            zmiany++;
            Debug.Log($"[AutoNaprawa] {nazwaSceny}: ustawiono GeneratorPodloza ({nazwaPoziomu}, predkosc {predkosc}).");
        }

        Gracz gracz = Object.FindFirstObjectByType<Gracz>();
        if (gracz != null)
        {
            Rigidbody rb = gracz.GetComponent<Rigidbody>();
            if (rb != null && rb.useGravity)
            {
                rb.useGravity = false;
                EditorUtility.SetDirty(rb);
                zmiany++;
            }

            if (gracz.modelStatku == null)
            {
                foreach (Transform dziecko in gracz.transform)
                {
                    if (dziecko.name.StartsWith("StarSparrow") || dziecko.GetComponent<MeshRenderer>() != null)
                    {
                        gracz.modelStatku = dziecko;
                        zmiany++;
                        Debug.Log($"[AutoNaprawa] {nazwaSceny}: podpieto modelStatku -> {dziecko.name}");
                        break;
                    }
                }
            }

            if (gracz.punktStrzalu == null)
            {
                Transform istniejacy = gracz.transform.Find("PunktStrzalu");
                if (istniejacy == null)
                {
                    GameObject ps = new GameObject("PunktStrzalu");
                    ps.transform.SetParent(gracz.transform, false);
                    ps.transform.localPosition = new Vector3(0f, 0f, 1.5f);
                    istniejacy = ps.transform;
                }
                gracz.punktStrzalu = istniejacy;
                zmiany++;
                Debug.Log($"[AutoNaprawa] {nazwaSceny}: utworzono i podpieto PunktStrzalu.");
            }

            if (gracz.zrodloAudio == null)
            {
                AudioSource audio = gracz.GetComponent<AudioSource>();
                if (audio == null)
                {
                    audio = gracz.gameObject.AddComponent<AudioSource>();
                }
                audio.playOnAwake = false;
                gracz.zrodloAudio = audio;
                zmiany++;
            }

            EditorUtility.SetDirty(gracz);
        }

        EditorSceneManager.MarkSceneDirty(scena);
        EditorSceneManager.SaveScene(scena);
        return zmiany;
    }
}