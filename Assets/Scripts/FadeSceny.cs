using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeSceny : MonoBehaviour
{
    static FadeSceny instancja;
    Image obrazFade;
    bool trwaPrzejscie = false;

    public static FadeSceny Instancja
    {
        get
        {
            if (instancja == null)
            {
                UtworzInstancje();
            }
            return instancja;
        }
    }

    static void UtworzInstancje()
    {
        GameObject obiekt = new GameObject("FadeSceny");
        instancja = obiekt.AddComponent<FadeSceny>();
        DontDestroyOnLoad(obiekt);

        Canvas canvas = obiekt.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        obiekt.AddComponent<CanvasScaler>();

        GameObject tlo = new GameObject("PanelFade");
        tlo.transform.SetParent(obiekt.transform, false);

        RectTransform rect = tlo.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        instancja.obrazFade = tlo.AddComponent<Image>();
        instancja.obrazFade.color = new Color(0f, 0f, 0f, 0f);
        instancja.obrazFade.raycastTarget = false;
    }

    public static void PrzejdzDoSceny(string nazwaSceny, float czasFade = 0.45f)
    {
        Instancja.RozpocznijPrzejscie(() => SceneManager.LoadScene(nazwaSceny), czasFade);
    }

    public static void PrzejdzDoSceny(int indeksSceny, float czasFade = 0.45f)
    {
        Instancja.RozpocznijPrzejscie(() => SceneManager.LoadScene(indeksSceny), czasFade);
    }

    void RozpocznijPrzejscie(System.Action akcjaZaladowania, float czasFade)
    {
        if (trwaPrzejscie)
        {
            return;
        }
        StartCoroutine(KorutynaFade(akcjaZaladowania, czasFade));
    }

    IEnumerator KorutynaFade(System.Action akcjaZaladowania, float czasFade)
    {
        trwaPrzejscie = true;
        obrazFade.raycastTarget = true;

        float t = 0f;
        while (t < czasFade)
        {
            t += Time.unscaledDeltaTime;
            float alfa = Mathf.Clamp01(t / czasFade);
            obrazFade.color = new Color(0f, 0f, 0f, alfa);
            yield return null;
        }

        obrazFade.color = new Color(0f, 0f, 0f, 1f);
        akcjaZaladowania?.Invoke();
        yield return null;

        t = 0f;
        while (t < czasFade)
        {
            t += Time.unscaledDeltaTime;
            float alfa = 1f - Mathf.Clamp01(t / czasFade);
            obrazFade.color = new Color(0f, 0f, 0f, alfa);
            yield return null;
        }

        obrazFade.color = new Color(0f, 0f, 0f, 0f);
        obrazFade.raycastTarget = false;
        trwaPrzejscie = false;
    }
}
