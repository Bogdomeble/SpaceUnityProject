using System.Collections.Generic;
using UnityEngine;

public class KafelekPlatformy : MonoBehaviour
{
    public Transform punktStartowy;
    public Transform punktKoncowy;
    public GameObject[] przeszkody;

    [Header("Elementy dodatkowe")]
    public ZniszczalnaPrzeszkoda[] celeZniszczalne;
    public Moneta[] monety;
    public GameObject[] powerUpy;
    public GameObject[] dekoracjeBoczne;

    [Header("Odbicie lustrzane (urozmaicenie poziomow)")]
    public bool pozwalajNaOdbicieLustrzane = true;
    [Range(0f, 1f)] public float szansaNaOdbicieLustrzane = 0.5f;

    [Header("Szanse i limity")]
    [Range(0f, 1f)] public float szansaNaPrzeszkode = 0.85f;
    [Range(0f, 1f)] public float szansaNaCelZniszczalny = 0.7f;
    [Range(0f, 1f)] public float szansaNaMonete = 0.5f;
    [Range(0f, 1f)] public float szansaNaPowerUp = 0.12f;
    public int maksMonetNaKafelku = 2;
    public int minDekoracji = 1;
    public int maxDekoracji = 3;

    int ostatniIndeksPrzeszkody = -1;
    bool bazaZapisana = false;
    readonly Dictionary<Transform, (Vector3 pos, Quaternion rot)> bazoweTransformy =
        new Dictionary<Transform, (Vector3 pos, Quaternion rot)>();

    void Awake()
    {
        ZapiszBazeTransformow();
    }

    void ZapiszBazeTransformow()
    {
        if (bazaZapisana) return;
        bazaZapisana = true;

        ZapiszTablice(przeszkody);
        ZapiszTablice(dekoracjeBoczne);
    }

    void ZapiszTablice(GameObject[] obiekty)
    {
        if (obiekty == null) return;

        for (int i = 0; i < obiekty.Length; i++)
        {
            if (obiekty[i] == null) continue;
            Transform[] wszystkie = obiekty[i].GetComponentsInChildren<Transform>(true);
            for (int j = 0; j < wszystkie.Length; j++)
            {
                Transform t = wszystkie[j];
                if (!bazoweTransformy.ContainsKey(t))
                {
                    bazoweTransformy[t] = (t.localPosition, t.localRotation);
                }
            }
        }
    }

    void ZastosujOdbicie(GameObject[] obiekty, bool odbij)
    {
        if (obiekty == null) return;

        for (int i = 0; i < obiekty.Length; i++)
        {
            if (obiekty[i] == null) continue;
            Transform[] wszystkie = obiekty[i].GetComponentsInChildren<Transform>(true);
            for (int j = 0; j < wszystkie.Length; j++)
            {
                Transform t = wszystkie[j];
                if (!bazoweTransformy.TryGetValue(t, out var baza)) continue;

                if (odbij)
                {
                    t.localPosition = new Vector3(-baza.pos.x, baza.pos.y, baza.pos.z);
                    t.localRotation = new Quaternion(baza.rot.x, -baza.rot.y, -baza.rot.z, baza.rot.w);
                }
                else
                {
                    t.localPosition = baza.pos;
                    t.localRotation = baza.rot;
                }
            }
        }
    }

    public void AktywujLosowaPrzeszkode()
    {
        AktywujLosowaPrzeszkode(0.5f, false, true);
    }

    public void AktywujLosowaPrzeszkode(float trudnosc, bool bezpiecznyKafelek, bool generujElementy = true)
    {
        ZapiszBazeTransformow();
        DezaktywujWszystkiePrzeszkody();

        bool odbicieLustrzane = pozwalajNaOdbicieLustrzane && Random.value < szansaNaOdbicieLustrzane;
        ZastosujOdbicie(przeszkody, odbicieLustrzane);
        ZastosujOdbicie(dekoracjeBoczne, odbicieLustrzane);

        AktywujLosoweDekoracje();

        if (!generujElementy)
        {
            return;
        }

        if (bezpiecznyKafelek)
        {
            AktywujMonety(Mathf.Max(1, maksMonetNaKafelku), 0.9f);
            AktywujLosowyPowerUp(szansaNaPowerUp * 1.5f);
            return;
        }

        float aktualnaSzansaPrzeszkody = Mathf.Lerp(szansaNaPrzeszkode * 0.75f, Mathf.Min(1f, szansaNaPrzeszkode * 1.15f), trudnosc);
        if (przeszkody != null && przeszkody.Length > 0 && Random.value <= aktualnaSzansaPrzeszkody)
        {
            int indeks = WybierzIndeksBezPowtorzenia(przeszkody.Length, ostatniIndeksPrzeszkody);
            ostatniIndeksPrzeszkody = indeks;

            if (przeszkody[indeks] != null)
            {
                przeszkody[indeks].SetActive(true);
            }
        }

        float aktualnaSzansaCelu = Mathf.Lerp(szansaNaCelZniszczalny * 0.75f, Mathf.Min(1f, szansaNaCelZniszczalny * 1.15f), trudnosc);
        if (celeZniszczalne != null && celeZniszczalne.Length > 0 && Random.value <= aktualnaSzansaCelu)
        {
            int indeksCelu = Random.Range(0, celeZniszczalne.Length);
            if (celeZniszczalne[indeksCelu] != null)
            {
                celeZniszczalne[indeksCelu].gameObject.SetActive(true);
            }
        }

        AktywujMonety(maksMonetNaKafelku, szansaNaMonete);
        AktywujLosowyPowerUp(szansaNaPowerUp);
    }

    void AktywujMonety(int maksIlosc, float szansa)
    {
        if (monety == null || monety.Length == 0 || maksIlosc <= 0)
        {
            return;
        }

        List<int> dostepne = new List<int>();
        for (int i = 0; i < monety.Length; i++)
        {
            if (monety[i] != null)
            {
                dostepne.Add(i);
            }
        }

        int ileAktywowac = 0;
        if (Random.value <= szansa)
        {
            ileAktywowac = Random.Range(1, Mathf.Min(maksIlosc, dostepne.Count) + 1);
        }

        for (int i = 0; i < ileAktywowac && dostepne.Count > 0; i++)
        {
            int los = Random.Range(0, dostepne.Count);
            int indeksMonety = dostepne[los];
            dostepne.RemoveAt(los);
            monety[indeksMonety].gameObject.SetActive(true);
        }
    }

    void AktywujLosowyPowerUp(float szansa)
    {
        if (powerUpy == null || powerUpy.Length == 0 || Random.value > szansa)
        {
            return;
        }

        int indeks = Random.Range(0, powerUpy.Length);
        if (powerUpy[indeks] != null)
        {
            powerUpy[indeks].SetActive(true);
        }
    }

    void AktywujLosoweDekoracje()
    {
        if (dekoracjeBoczne == null || dekoracjeBoczne.Length == 0)
        {
            return;
        }

        List<int> indeksy = new List<int>();
        for (int i = 0; i < dekoracjeBoczne.Length; i++)
        {
            if (dekoracjeBoczne[i] != null)
            {
                indeksy.Add(i);
            }
        }

        int min = Mathf.Clamp(minDekoracji, 0, indeksy.Count);
        int max = Mathf.Clamp(maxDekoracji, min, indeksy.Count);
        int ile = Random.Range(min, max + 1);

        for (int i = 0; i < ile && indeksy.Count > 0; i++)
        {
            int los = Random.Range(0, indeksy.Count);
            dekoracjeBoczne[indeksy[los]].SetActive(true);
            indeksy.RemoveAt(los);
        }
    }

    static int WybierzIndeksBezPowtorzenia(int dlugosc, int ostatni)
    {
        if (dlugosc <= 1)
        {
            return 0;
        }

        int indeks = Random.Range(0, dlugosc);
        if (indeks == ostatni)
        {
            indeks = (indeks + Random.Range(1, dlugosc)) % dlugosc;
        }
        return indeks;
    }

    public void DezaktywujWszystkiePrzeszkody()
    {
        DezaktywujTablice(przeszkody);
        DezaktywujTablice(powerUpy);
        DezaktywujTablice(dekoracjeBoczne);

        if (celeZniszczalne != null)
        {
            for (int i = 0; i < celeZniszczalne.Length; i++)
            {
                if (celeZniszczalne[i] != null)
                {
                    celeZniszczalne[i].gameObject.SetActive(false);
                }
            }
        }

        if (monety != null)
        {
            for (int i = 0; i < monety.Length; i++)
            {
                if (monety[i] != null)
                {
                    monety[i].gameObject.SetActive(false);
                }
            }
        }
    }

    static void DezaktywujTablice(GameObject[] obiekty)
    {
        if (obiekty == null)
        {
            return;
        }

        for (int i = 0; i < obiekty.Length; i++)
        {
            if (obiekty[i] != null)
            {
                obiekty[i].SetActive(false);
            }
        }
    }
}