using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GeneratorPodloza : MonoBehaviour
{
    public Camera kameraGlowne;
    public Transform punktStartowy;                 // Punkt, od ktorego rozpocznie sie generowanie naszego podloza
    public KafelekPlatformy prefabKafelka;
    public float predkoscRuchu = 40;
    public int liczbaWstepnychKafelkow = 15;       // Ile kafelkow ma byc wygenerowanych na starcie naszej gry
    public int kafelkiBezPrzeszkod = 3;            // Ile pierwszych kafelkow ma byc bez przeszkod

    List<KafelekPlatformy> wygenerowaneKafelki = new List<KafelekPlatformy>();
    int indeksKafelkaDoAktywacji = -1;

    [HideInInspector]                             //Zmienna musi byc publiczna, ale nie chcemy zeby podczas projektowania gry przypadkiem zmienic ja w Inspectorze UNITY
    public bool graSkonczona = false;
    static bool graRozpoczeta = false;
    static float sumaWynikow = 0;
    float wynik = 0;
    float bonusowePunkty = 0;
    public static GeneratorPodloza instancja;

    public static void ResetujStanGry()
    {
        sumaWynikow = 0;
        graRozpoczeta = false;
    }

    public bool CzyGraAktywna()
    {
        return !graSkonczona && graRozpoczeta;
    }

    public void DodajPunkty(int ilosc)
    {
        if (!graSkonczona)
        {
            bonusowePunkty += ilosc;
        }
    }

    [Header("Automatyczna zmiana")]
    public int progWynikuDoZmianySceny = 1000;          
    public string nazwaKolejnejSceny;                   
    bool scenaJuzZmieniona = false;
    bool przejscieDoKoncaRozpoczete = false;

    Texture2D tloHud;
    GUIStyle stylWyniku;
    GUIStyle stylPodpowiedzi;
    GUIStyle stylTytulu;
    GUIStyle stylOpisu;

    void Start()
    {
        instancja = this;

        Vector3 pozycjaGenerowania = punktStartowy.position;
        int tymczasoweKafelkiBezPrzeszkod = kafelkiBezPrzeszkod;

        for (int i = 0; i < liczbaWstepnychKafelkow; i++)
        {
            pozycjaGenerowania -= prefabKafelka.punktStartowy.localPosition;
            KafelekPlatformy kafelek = Instantiate(prefabKafelka, pozycjaGenerowania, Quaternion.identity);

            if (tymczasoweKafelkiBezPrzeszkod > 0)
            {
                kafelek.DezaktywujWszystkiePrzeszkody();
                tymczasoweKafelkiBezPrzeszkod--;
            }
            else
            {
                kafelek.AktywujLosowaPrzeszkode();
            }

            pozycjaGenerowania = kafelek.punktKoncowy.position;
            kafelek.transform.SetParent(transform);
            wygenerowaneKafelki.Add(kafelek);
        }
    }

    void Update()
    {
        if (!graSkonczona && graRozpoczeta)
        {
            transform.Translate(
                -wygenerowaneKafelki[0].transform.forward *                //wektor kierunku pierwszego kafelka
                Time.deltaTime * (predkoscRuchu + (wynik / 500)),        //czas od ostatniej klatki (umozliwia plynny ruch niezaleznie od FPS)
                Space.World                                                 //predkosc, ktora rosnie wraz z wynikiem = wiekszy wynik, tym szybciej obiekt sie porusza
            );

            wynik += Time.deltaTime * predkoscRuchu;

            if (!scenaJuzZmieniona && progWynikuDoZmianySceny > 0 && wynik >= progWynikuDoZmianySceny)
            {
                scenaJuzZmieniona = true;          // zabezpieczenie przed wywolywaniem sceny w kazdej klatce
                if (!string.IsNullOrEmpty(nazwaKolejnejSceny))
                {
                    sumaWynikow += wynik + bonusowePunkty;
                    bonusowePunkty = 0;
                    PlayerPrefs.SetInt("Wynik gry", (int)sumaWynikow);
                    PlayerPrefs.Save();
                    if (nazwaKolejnejSceny == "TheEnd")
                    {
                        Leaderboard.DodajProbe((int)sumaWynikow);
                        ResetujStanGry();
                    }
                    FadeSceny.PrzejdzDoSceny(nazwaKolejnejSceny);
                }
            }


        }

        if (kameraGlowne.WorldToViewportPoint(wygenerowaneKafelki[0].punktKoncowy.position).z < 0)
        {
            KafelekPlatformy kafelek = wygenerowaneKafelki[0];
            wygenerowaneKafelki.RemoveAt(0);

            kafelek.transform.position =
                wygenerowaneKafelki[wygenerowaneKafelki.Count - 1].punktKoncowy.position
                - kafelek.punktStartowy.localPosition;

            kafelek.AktywujLosowaPrzeszkode();
            wygenerowaneKafelki.Add(kafelek);
        }

        if (graSkonczona || !graRozpoczeta)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (graSkonczona && !przejscieDoKoncaRozpoczete)
                {
                    przejscieDoKoncaRozpoczete = true;
                    int wynikKoncowy = (int)(sumaWynikow + wynik + bonusowePunkty);
                    PlayerPrefs.SetInt("Wynik gry", wynikKoncowy);       //zapis wyniku do schowka, dla klucza "Wynik gry"
                    PlayerPrefs.Save();                                //wymuszony zapis na dysku, przerzut miedzy sesjami w Unity
                    Leaderboard.DodajProbe(wynikKoncowy);
                    ResetujStanGry();
                    FadeSceny.PrzejdzDoSceny("TheEnd");

                }
                else
                {
                    graRozpoczeta = true;
                }
            }
        }
    }

    void PrzygotujStyleHud()
    {
        if (tloHud == null)
        {
            tloHud = new Texture2D(1, 1);
            tloHud.SetPixel(0, 0, new Color(0.05f, 0.07f, 0.14f, 0.82f));
            tloHud.Apply();
        }

        if (stylWyniku == null)
        {
            stylWyniku = new GUIStyle(GUI.skin.label)
            {
                fontSize = 34,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            stylWyniku.normal.textColor = new Color(0.35f, 1f, 0.55f);
        }

        if (stylPodpowiedzi == null)
        {
            stylPodpowiedzi = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                alignment = TextAnchor.MiddleRight
            };
            stylPodpowiedzi.normal.textColor = new Color(0.9f, 0.94f, 1f);
        }

        if (stylTytulu == null)
        {
            stylTytulu = new GUIStyle(GUI.skin.label)
            {
                fontSize = 44,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }

        if (stylOpisu == null)
        {
            stylOpisu = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                alignment = TextAnchor.MiddleCenter
            };
            stylOpisu.normal.textColor = Color.white;
        }
    }

    void OnGUI()
    {
        PrzygotujStyleHud();

        float skala = Mathf.Clamp(Screen.height / 1080f, 0.6f, 2f);
        Matrix4x4 staraMacierz = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(skala, skala, 1f));

        float wirtualnaSzerokosc = Screen.width / skala;
        float wirtualnaWysokosc = 1080f;
        int wyswietlanyWynik = (int)(sumaWynikow + wynik + bonusowePunkty);

        GUI.DrawTexture(new Rect(24f, 24f, 340f, 68f), tloHud);
        GUI.Label(new Rect(44f, 24f, 300f, 68f), "WYNIK: " + wyswietlanyWynik, stylWyniku);

        GUI.DrawTexture(new Rect(wirtualnaSzerokosc - 544f, 24f, 520f, 56f), tloHud);
        GUI.Label(new Rect(wirtualnaSzerokosc - 524f, 24f, 480f, 56f),
            "Strzal: LPM / F / Shift   |   Lot: Spacja", stylPodpowiedzi);

        if (graSkonczona)
        {
            float szer = 600f;
            float wys = 230f;
            float x = (wirtualnaSzerokosc - szer) * 0.5f;
            float y = (wirtualnaWysokosc - wys) * 0.5f;

            GUI.DrawTexture(new Rect(x, y, szer, wys), tloHud);
            stylTytulu.normal.textColor = new Color(1f, 0.32f, 0.32f);
            GUI.Label(new Rect(x + 20f, y + 25f, szer - 40f, 60f), "KONIEC GRY", stylTytulu);
            GUI.Label(new Rect(x + 20f, y + 95f, szer - 40f, 105f),
                "Twoj wynik: " + wyswietlanyWynik + "\nNacisnij SPACJE, aby kontynuowac", stylOpisu);
        }
        else if (!graRozpoczeta)
        {
            float szer = 600f;
            float wys = 190f;
            float x = (wirtualnaSzerokosc - szer) * 0.5f;
            float y = (wirtualnaWysokosc - wys) * 0.5f;

            GUI.DrawTexture(new Rect(x, y, szer, wys), tloHud);
            stylTytulu.normal.textColor = new Color(1f, 0.85f, 0.3f);
            GUI.Label(new Rect(x + 20f, y + 25f, szer - 40f, 60f), "SPACJA - START", stylTytulu);
            GUI.Label(new Rect(x + 20f, y + 95f, szer - 40f, 70f),
                "Unikaj przeszkod, zbieraj monety i strzelaj w cele", stylOpisu);
        }

        GUI.matrix = staraMacierz;
    }
}
