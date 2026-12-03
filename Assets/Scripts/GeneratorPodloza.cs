using System.Collections.Generic;
using UnityEngine;

public class GeneratorPodloza : MonoBehaviour
{
    [Header("Podstawowe referencje")]
    public Camera kameraGlowne;
    public Transform punktStartowy;
    public KafelekPlatformy prefabKafelka;
    public KafelekPlatformy[] prefabyKafelkow;

    [Header("Parametry toru i trudnosci")]
    public float predkoscRuchu = 40f;
    public float maksPredkoscRuchu = 75f;
    public int liczbaWstepnychKafelkow = 15;
    public int kafelkiBezPrzeszkod = 3;
    [Tooltip("Co ile kafelkow generowac bezpieczny odcinek z monetami (0 = wylaczone)")]
    public int coIleBezpiecznyKafelek = 6;

    [Header("Spowolnienie i bonusy")]
    public float domyslnyCzasZwolnienia = 5f;
    [Range(0.1f, 1f)] public float mnoznikZwolnienia = 0.5f;
    public AudioSource muzykaPoziomu;

    [Header("Automatyczna zmiana sceny")]
    public int progWynikuDoZmianySceny = 1000;
    public string nazwaKolejnejSceny;
    public string nazwaPoziomu = "POZIOM 1";

    [Header("Efekty kamery")]
    public bool dynamiczneFOV = true;
    public float bazoweFOV = 60f;
    public float maksDodatkoweFOV = 12f;
    public bool wlaczWstrzasKamery = true;

    readonly List<KafelekPlatformy> wygenerowaneKafelki = new List<KafelekPlatformy>();
    readonly List<KafelekPlatformy> pulaNieaktywnych = new List<KafelekPlatformy>();

    [HideInInspector]
    public bool graSkonczona = false;
    static bool graRozpoczeta = false;
    static float sumaWynikow = 0f;

    float wynik = 0f;
    float bonusowePunkty = 0f;
    public static GeneratorPodloza instancja;

    bool scenaJuzZmieniona = false;
    bool przejscieDoKoncaRozpoczete = false;
    bool poprzednioGraSkonczona = false;
    float czasZakonczeniaGry = -1f;
    int licznikWygenerowanychKafelkow = 0;

    float czasBaneraPoziomu = 0f;
    bool banerPokazany = false;

    float pozostalyCzasZwolnienia = 0f;
    float aktualnyMnoznikPredkosci = 1f;
    float silaWinietyZwolnienia = 0f;

    float czasBlysku2X = 0f;
    string tekstPowiadomieniaBonusu = "";
    Color kolorPowiadomieniaBonusu = Color.white;
    TypIkonyBonusu ikonaPowiadomieniaBonusu = TypIkonyBonusu.Brak;
    float czasPowiadomieniaBonusu = 0f;

    Vector3 bazowaPozycjaKamery;
    bool pozycjaKameryZapisana = false;
    float pozostalyWstrzas = 0f;
    float silaWstrzasu = 0f;
    bool aktywnyWstrzas = false;

    Texture2D tloHud;
    Texture2D tloPaska;
    Texture2D wypelnieniePaska;
    Texture2D teksturaWiniety;
    GUIStyle stylWyniku;
    GUIStyle stylPodpowiedzi;
    GUIStyle stylTytulu;
    GUIStyle stylOpisu;
    GUIStyle stylPaska;
    GUIStyle stylBonusu;

    public static void ResetujStanGry()
    {
        sumaWynikow = 0f;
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

    public void AktywujZwolnienie(float czas = -1f)
    {
        float docelowyCzas = czas > 0f ? czas : domyslnyCzasZwolnienia;
        pozostalyCzasZwolnienia = Mathf.Max(pozostalyCzasZwolnienia, docelowyCzas);
    }

    public void PokazPowiadomienieBonusu(string tekst, Color kolor, bool zlotyBlyskEkranu = false, TypIkonyBonusu ikona = TypIkonyBonusu.Brak)
    {
        tekstPowiadomieniaBonusu = tekst;
        kolorPowiadomieniaBonusu = kolor;
        ikonaPowiadomieniaBonusu = ikona;
        czasPowiadomieniaBonusu = 2.2f;

        if (zlotyBlyskEkranu)
        {
            czasBlysku2X = 0.6f;
        }
    }

    public void WstrzasKamery(float sila = 0.2f, float czas = 0.2f)
    {
        if (!wlaczWstrzasKamery || kameraGlowne == null)
        {
            return;
        }

        silaWstrzasu = Mathf.Max(silaWstrzasu, sila);
        pozostalyWstrzas = Mathf.Max(pozostalyWstrzas, czas);
        aktywnyWstrzas = true;
    }

    void Start()
    {
        instancja = this;

        if (kameraGlowne != null)
        {
            bazowaPozycjaKamery = kameraGlowne.transform.localPosition;
            pozycjaKameryZapisana = true;
            if (dynamiczneFOV)
            {
                kameraGlowne.fieldOfView = bazoweFOV;
            }
        }

        if (muzykaPoziomu == null)
        {
            AudioSource[] zrodla = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            foreach (AudioSource src in zrodla)
            {
                if (src.GetComponent<Gracz>() == null)
                {
                    muzykaPoziomu = src;
                    break;
                }
            }
        }

        PrzygotujPuleKafelkow();
        WygenerujStartowyTor();

        if (graRozpoczeta)
        {
            czasBaneraPoziomu = 2.5f;
            banerPokazany = true;
        }
    }

    void OnDestroy()
    {
        if (muzykaPoziomu != null)
        {
            muzykaPoziomu.pitch = 1f;
        }
    }

    void PrzygotujPuleKafelkow()
    {
        List<KafelekPlatformy> warianty = new List<KafelekPlatformy>();

        if (prefabyKafelkow != null)
        {
            for (int i = 0; i < prefabyKafelkow.Length; i++)
            {
                if (prefabyKafelkow[i] != null)
                {
                    warianty.Add(prefabyKafelkow[i]);
                }
            }
        }

        if (warianty.Count == 0 && prefabKafelka != null)
        {
            warianty.Add(prefabKafelka);
        }

        if (warianty.Count == 0)
        {
            Debug.LogError("GeneratorPodloza: Brak przypisanych prefabow kafelkow!");
            return;
        }

        int rozmiarPuli = liczbaWstepnychKafelkow + Mathf.Max(2, warianty.Count * 2);

        for (int i = 0; i < rozmiarPuli; i++)
        {
            KafelekPlatformy wzor = warianty[i % warianty.Count];
            KafelekPlatformy kafelek = Instantiate(wzor, transform);
            kafelek.DezaktywujWszystkiePrzeszkody();
            kafelek.gameObject.SetActive(false);
            pulaNieaktywnych.Add(kafelek);
        }
    }

    void WygenerujStartowyTor()
    {
        if (pulaNieaktywnych.Count == 0 || punktStartowy == null)
        {
            return;
        }

        Vector3 pozycjaGenerowania = punktStartowy.position;
        int tymczasoweBezPrzeszkod = kafelkiBezPrzeszkod;

        for (int i = 0; i < liczbaWstepnychKafelkow; i++)
        {
            KafelekPlatformy kafelek = PobierzLosowyKafelekZPuli();
            if (kafelek == null)
            {
                break;
            }

            kafelek.transform.position = pozycjaGenerowania - kafelek.punktStartowy.localPosition;
            kafelek.transform.rotation = Quaternion.identity;
            kafelek.gameObject.SetActive(true);

            if (tymczasoweBezPrzeszkod > 0)
            {
                kafelek.AktywujLosowaPrzeszkode(0f, true, false);
                tymczasoweBezPrzeszkod--;
            }
            else
            {
                float trudnosc = (float)i / Mathf.Max(1, liczbaWstepnychKafelkow) * 0.25f;
                kafelek.AktywujLosowaPrzeszkode(trudnosc, false, true);
            }

            pozycjaGenerowania = kafelek.punktKoncowy.position;
            wygenerowaneKafelki.Add(kafelek);
            licznikWygenerowanychKafelkow++;
        }
    }

    KafelekPlatformy PobierzLosowyKafelekZPuli()
    {
        if (pulaNieaktywnych.Count == 0)
        {
            return null;
        }

        int losowyIndeks = Random.Range(0, pulaNieaktywnych.Count);
        KafelekPlatformy wybrany = pulaNieaktywnych[losowyIndeks];
        pulaNieaktywnych.RemoveAt(losowyIndeks);
        return wybrany;
    }

    void Update()
    {
        if (graSkonczona && !poprzednioGraSkonczona)
        {
            poprzednioGraSkonczona = true;
            czasZakonczeniaGry = Time.unscaledTime;
            WstrzasKamery(0.35f, 0.35f);
        }

        if (!graSkonczona && graRozpoczeta)
        {
            if (!banerPokazany)
            {
                banerPokazany = true;
                czasBaneraPoziomu = 2.5f;
            }

            if (pozostalyCzasZwolnienia > 0f)
            {
                pozostalyCzasZwolnienia = Mathf.Max(0f, pozostalyCzasZwolnienia - Time.deltaTime);
            }

            float docelowyMnoznik = pozostalyCzasZwolnienia > 0f ? mnoznikZwolnienia : 1f;
            aktualnyMnoznikPredkosci = Mathf.Lerp(aktualnyMnoznikPredkosci, docelowyMnoznik, Time.deltaTime * 5f);
            silaWinietyZwolnienia = Mathf.Lerp(silaWinietyZwolnienia, pozostalyCzasZwolnienia > 0f ? 1f : 0f, Time.deltaTime * 5f);

            if (muzykaPoziomu != null)
            {
                float docelowyPitch = pozostalyCzasZwolnienia > 0f ? 0.82f : 1f;
                muzykaPoziomu.pitch = Mathf.Lerp(muzykaPoziomu.pitch, docelowyPitch, Time.deltaTime * 4f);
            }

            float bazowaPredkoscChwili = Mathf.Min(maksPredkoscRuchu, predkoscRuchu + (wynik / 500f));
            float aktualnaPredkosc = bazowaPredkoscChwili * aktualnyMnoznikPredkosci;

            if (wygenerowaneKafelki.Count > 0)
            {
                transform.Translate(
                    -wygenerowaneKafelki[0].transform.forward * Time.deltaTime * aktualnaPredkosc,
                    Space.World
                );
            }

            wynik += Time.deltaTime * predkoscRuchu;

            if (dynamiczneFOV && kameraGlowne != null)
            {
                float procentPrzyspieszenia = Mathf.Clamp01(Mathf.InverseLerp(predkoscRuchu, maksPredkoscRuchu, aktualnaPredkosc));
                float doceloweFOV = bazoweFOV + procentPrzyspieszenia * maksDodatkoweFOV - (silaWinietyZwolnienia * 4f);
                kameraGlowne.fieldOfView = Mathf.Lerp(kameraGlowne.fieldOfView, doceloweFOV, Time.deltaTime * 4f);
            }

            if (!scenaJuzZmieniona && progWynikuDoZmianySceny > 0 && wynik >= progWynikuDoZmianySceny)
            {
                scenaJuzZmieniona = true;
                if (!string.IsNullOrEmpty(nazwaKolejnejSceny))
                {
                    sumaWynikow += wynik + bonusowePunkty;
                    bonusowePunkty = 0f;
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
        else if (muzykaPoziomu != null)
        {
            muzykaPoziomu.pitch = Mathf.Lerp(muzykaPoziomu.pitch, 1f, Time.deltaTime * 4f);
        }

        if (czasBaneraPoziomu > 0f) czasBaneraPoziomu = Mathf.Max(0f, czasBaneraPoziomu - Time.deltaTime);
        if (czasPowiadomieniaBonusu > 0f) czasPowiadomieniaBonusu = Mathf.Max(0f, czasPowiadomieniaBonusu - Time.deltaTime);
        if (czasBlysku2X > 0f) czasBlysku2X = Mathf.Max(0f, czasBlysku2X - Time.deltaTime);

        AktualizujWstrzasKamery();
        RecyklujKafelki();
        ObsluzWejscieStanuGry();
    }

    void AktualizujWstrzasKamery()
    {
        if (!wlaczWstrzasKamery || !aktywnyWstrzas || kameraGlowne == null || !pozycjaKameryZapisana)
        {
            return;
        }

        if (pozostalyWstrzas > 0f)
        {
            pozostalyWstrzas -= Time.unscaledDeltaTime;
            Vector3 losowyOffset = Random.insideUnitSphere * silaWstrzasu;
            losowyOffset.z = 0f;
            kameraGlowne.transform.localPosition = bazowaPozycjaKamery + losowyOffset;
        }
        else
        {
            kameraGlowne.transform.localPosition = bazowaPozycjaKamery;
            silaWstrzasu = 0f;
            aktywnyWstrzas = false;
        }
    }

    void RecyklujKafelki()
    {
        if (wygenerowaneKafelki.Count == 0 || kameraGlowne == null)
        {
            return;
        }

        while (wygenerowaneKafelki.Count > 0 &&
               kameraGlowne.WorldToViewportPoint(wygenerowaneKafelki[0].punktKoncowy.position).z < 0f)
        {
            KafelekPlatformy staryKafelek = wygenerowaneKafelki[0];
            wygenerowaneKafelki.RemoveAt(0);

            staryKafelek.DezaktywujWszystkiePrzeszkody();
            staryKafelek.gameObject.SetActive(false);
            pulaNieaktywnych.Add(staryKafelek);

            KafelekPlatformy nowyKafelek = PobierzLosowyKafelekZPuli();
            if (nowyKafelek == null)
            {
                break;
            }

            KafelekPlatformy ostatniKafelek = wygenerowaneKafelki[wygenerowaneKafelki.Count - 1];
            nowyKafelek.transform.position = ostatniKafelek.punktKoncowy.position - nowyKafelek.punktStartowy.localPosition;
            nowyKafelek.transform.rotation = Quaternion.identity;
            nowyKafelek.gameObject.SetActive(true);

            licznikWygenerowanychKafelkow++;
            bool bezpiecznyKafelek = coIleBezpiecznyKafelek > 0 &&
                                     (licznikWygenerowanychKafelkow % coIleBezpiecznyKafelek == 0);

            float trudnosc = progWynikuDoZmianySceny > 0
                ? Mathf.Clamp01(wynik / progWynikuDoZmianySceny)
                : Mathf.Clamp01(wynik / 1500f);

            nowyKafelek.AktywujLosowaPrzeszkode(trudnosc, bezpiecznyKafelek, true);
            wygenerowaneKafelki.Add(nowyKafelek);
        }
    }

    void ObsluzWejscieStanuGry()
    {
        if (!graSkonczona && graRozpoczeta)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (graSkonczona)
            {
                if (!przejscieDoKoncaRozpoczete && Time.unscaledTime - czasZakonczeniaGry >= 0.7f)
                {
                    przejscieDoKoncaRozpoczete = true;
                    int wynikKoncowy = (int)(sumaWynikow + wynik + bonusowePunkty);
                    PlayerPrefs.SetInt("Wynik gry", wynikKoncowy);
                    PlayerPrefs.Save();
                    Leaderboard.DodajProbe(wynikKoncowy);
                    ResetujStanGry();
                    FadeSceny.PrzejdzDoSceny("TheEnd");
                }
            }
            else
            {
                graRozpoczeta = true;
            }
        }
    }

    void PrzygotujStyleHud()
    {
        if (tloHud == null)
        {
            tloHud = UtworzTeksture(new Color(0.05f, 0.07f, 0.14f, 0.82f));
        }

        if (tloPaska == null)
        {
            tloPaska = UtworzTeksture(new Color(0.15f, 0.2f, 0.3f, 0.9f));
        }

        if (wypelnieniePaska == null)
        {
            wypelnieniePaska = UtworzTeksture(new Color(0.35f, 1f, 0.55f, 1f));
        }

        if (teksturaWiniety == null)
        {
            teksturaWiniety = UtworzTekstureWiniety(128);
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

        if (stylPaska == null)
        {
            stylPaska = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            stylPaska.normal.textColor = new Color(0.85f, 0.92f, 1f);
        }

        if (stylBonusu == null)
        {
            stylBonusu = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
        }
    }

    static Texture2D UtworzTeksture(Color kolor)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, kolor);
        tex.Apply();
        return tex;
    }

    static Texture2D UtworzTekstureWiniety(int rozmiar)
    {
        Texture2D tex = new Texture2D(rozmiar, rozmiar, TextureFormat.RGBA32, false);
        float srodek = (rozmiar - 1) * 0.5f;

        for (int y = 0; y < rozmiar; y++)
        {
            for (int x = 0; x < rozmiar; x++)
            {
                float dx = (x - srodek) / srodek;
                float dy = (y - srodek) / srodek;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alfa = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((dist - 0.55f) / 0.65f));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }

        tex.Apply();
        return tex;
    }

    static Texture2D PobierzIkoneBonusu(TypIkonyBonusu typ)
    {
        switch (typ)
        {
            case TypIkonyBonusu.DwaX: return EfektyBonusow.Ikona2X();
            case TypIkonyBonusu.Klepsydra: return EfektyBonusow.IkonaKlepsydry();
            case TypIkonyBonusu.Banka: return EfektyBonusow.IkonaBanki();
            default: return null;
        }
    }

    void OnGUI()
    {
        PrzygotujStyleHud();

        if (!graSkonczona && graRozpoczeta)
        {
            if (silaWinietyZwolnienia > 0.01f)
            {
                GUI.color = new Color(0.3f, 0.72f, 1f, silaWinietyZwolnienia * 0.45f);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), teksturaWiniety);
            }

            if (czasBlysku2X > 0f)
            {
                float alfa2X = Mathf.Clamp01(czasBlysku2X / 0.6f) * 0.55f;
                GUI.color = new Color(1f, 0.85f, 0.2f, alfa2X);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), teksturaWiniety);
            }

            GUI.color = Color.white;
        }

        float skala = Mathf.Clamp(Screen.height / 1080f, 0.6f, 2f);
        Matrix4x4 staraMacierz = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(skala, skala, 1f));

        float wirtualnaSzerokosc = Screen.width / skala;
        float wirtualnaWysokosc = 1080f;
        int wyswietlanyWynik = (int)(sumaWynikow + wynik + bonusowePunkty);

        float wysPaneluWyniku = progWynikuDoZmianySceny > 0 ? 124f : 68f;
        GUI.DrawTexture(new Rect(24f, 24f, 360f, wysPaneluWyniku), tloHud);
        GUI.Label(new Rect(44f, 26f, 320f, 52f), "WYNIK: " + wyswietlanyWynik, stylWyniku);

        if (progWynikuDoZmianySceny > 0)
        {
            float postep = Mathf.Clamp01(wynik / progWynikuDoZmianySceny);
            GUI.Label(new Rect(44f, 76f, 320f, 24f),
                nazwaPoziomu + "  (" + Mathf.RoundToInt(postep * 100f) + "%)", stylPaska);
            GUI.DrawTexture(new Rect(44f, 108f, 320f, 12f), tloPaska);
            GUI.DrawTexture(new Rect(44f, 108f, 320f * postep, 12f), wypelnieniePaska);
        }

        float yStatus = 24f + wysPaneluWyniku + 10f;
        float czasTarczy = Gracz.instancja != null ? Gracz.instancja.PozostalyCzasTarczy() : 0f;

        if (czasTarczy > 0f)
        {
            GUI.DrawTexture(new Rect(24f, yStatus, 260f, 40f), tloHud);
            GUI.DrawTexture(new Rect(34f, yStatus + 6f, 28f, 28f), EfektyBonusow.IkonaBanki());
            stylPaska.normal.textColor = new Color(0.35f, 1f, 0.9f);
            GUI.Label(new Rect(72f, yStatus, 200f, 40f), czasTarczy.ToString("0.0") + " s", stylPaska);
            yStatus += 46f;
        }

        if (pozostalyCzasZwolnienia > 0f)
        {
            GUI.DrawTexture(new Rect(24f, yStatus, 260f, 40f), tloHud);
            GUI.DrawTexture(new Rect(34f, yStatus + 6f, 28f, 28f), EfektyBonusow.IkonaKlepsydry());
            stylPaska.normal.textColor = new Color(0.55f, 0.85f, 1f);
            GUI.Label(new Rect(72f, yStatus, 200f, 40f), pozostalyCzasZwolnienia.ToString("0.0") + " s  (-50%)", stylPaska);
        }

        stylPaska.normal.textColor = new Color(0.85f, 0.92f, 1f);

        GUI.DrawTexture(new Rect(wirtualnaSzerokosc - 564f, 24f, 540f, 56f), tloHud);
        GUI.Label(new Rect(wirtualnaSzerokosc - 544f, 24f, 500f, 56f),
            "Strzal: LPM / F / Shift   |   Lot: Spacja / Ctrl", stylPodpowiedzi);

        if (czasBaneraPoziomu > 0f && !graSkonczona && graRozpoczeta && !string.IsNullOrEmpty(nazwaPoziomu))
        {
            float alfaBanera = Mathf.Clamp01(czasBaneraPoziomu / 0.6f);
            GUI.color = new Color(1f, 1f, 1f, alfaBanera);
            float szerBanera = 420f;
            float xBanera = (wirtualnaSzerokosc - szerBanera) * 0.5f;
            GUI.DrawTexture(new Rect(xBanera, 24f, szerBanera, 64f), tloHud);
            stylTytulu.normal.textColor = new Color(0.35f, 1f, 0.55f, alfaBanera);
            GUI.Label(new Rect(xBanera, 24f, szerBanera, 64f), nazwaPoziomu, stylTytulu);
            GUI.color = Color.white;
        }

        if (czasPowiadomieniaBonusu > 0f && !graSkonczona && graRozpoczeta)
        {
            float alfaBonusu = Mathf.Clamp01(czasPowiadomieniaBonusu / 0.5f);
            float uniesienie = (1f - Mathf.Clamp01(czasPowiadomieniaBonusu / 2.2f)) * 14f;
            GUI.color = new Color(1f, 1f, 1f, alfaBonusu);

            float szerBonusu = 480f;
            float xBonusu = (wirtualnaSzerokosc - szerBonusu) * 0.5f;
            float yBonusu = (czasBaneraPoziomu > 0f ? 98f : 28f) - uniesienie;
            GUI.DrawTexture(new Rect(xBonusu, yBonusu, szerBonusu, 52f), tloHud);

            Texture2D ikona = PobierzIkoneBonusu(ikonaPowiadomieniaBonusu);
            float xTekstu = xBonusu;
            float szerTekstu = szerBonusu;
            if (ikona != null)
            {
                GUI.DrawTexture(new Rect(xBonusu + 16f, yBonusu + 8f, 36f, 36f), ikona);
                xTekstu += 42f;
                szerTekstu -= 42f;
            }

            stylBonusu.normal.textColor = new Color(kolorPowiadomieniaBonusu.r, kolorPowiadomieniaBonusu.g, kolorPowiadomieniaBonusu.b, alfaBonusu);
            GUI.Label(new Rect(xTekstu, yBonusu, szerTekstu, 52f), tekstPowiadomieniaBonusu, stylBonusu);
            GUI.color = Color.white;
        }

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