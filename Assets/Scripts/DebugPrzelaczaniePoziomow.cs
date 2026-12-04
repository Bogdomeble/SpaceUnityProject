#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugPrzelacznikPoziomow : MonoBehaviour
{
    static bool komunikatWypisany = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetujStatyki()
    {
        komunikatWypisany = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Zainicjuj()
    {
        if (FindFirstObjectByType<DebugPrzelacznikPoziomow>() == null)
        {
            GameObject go = new GameObject("[DEBUG_PrzelacznikScen]");
            DontDestroyOnLoad(go);
            go.AddComponent<DebugPrzelacznikPoziomow>();
        }

        if (!komunikatWypisany)
        {
            komunikatWypisany = true;
            Debug.Log("[Test Scen] Klawisze: F1=Platforma1 | F2=Platforma2 | F3=Platforma3 | F4=TheEnd | F5=Menu | F6=Instrukcja | R=Restart poziomu | K=Wlacz/Wylacz kolizje");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) Przejdz("Platforma1");
        if (Input.GetKeyDown(KeyCode.F2)) Przejdz("Platforma2");
        if (Input.GetKeyDown(KeyCode.F3)) Przejdz("Platforma3");
        if (Input.GetKeyDown(KeyCode.F4)) Przejdz("TheEnd");
        if (Input.GetKeyDown(KeyCode.F5)) Przejdz("Menu");
        if (Input.GetKeyDown(KeyCode.F6)) Przejdz("Instrukcja");

        if (Input.GetKeyDown(KeyCode.R))
        {
            Przejdz(SceneManager.GetActiveScene().name);
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            Gracz.PrzelaczGlobalneKolizje();
            Debug.Log("[Test Scen] Kolizje: " + (Gracz.trybBezKolizjiGlobalny ? "WYLACZONE" : "WLACZONE"));
        }
    }

    void Przejdz(string nazwaSceny)
    {
        GeneratorPodloza.ResetujStanGry();
        SceneManager.LoadScene(nazwaSceny);
    }
}
#endif