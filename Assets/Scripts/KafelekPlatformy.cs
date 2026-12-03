using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KafelekPlatformy : MonoBehaviour
{
    public Transform punktStartowy;     // Punkt poczatkowy naszego kafelka -> miejsce polaczenia z poprzednim kafelkiem
    public Transform punktKoncowy;      // Punkt koncowy naszego kafelka -> miejsce polaczenia z nastepnym kafelkiem
    public GameObject[] przeszkody;     // Rozne typy naszych przeszkod ktore zdefinujemy  -> losowo aktywowane

    [Header("Elementy dodatkowe")]
    public ZniszczalnaPrzeszkoda[] celeZniszczalne;
    public Moneta[] monety;
    [Range(0f, 1f)] public float szansaNaCelZniszczalny = 0.7f;
    [Range(0f, 1f)] public float szansaNaMonete = 0.45f;

    public void AktywujLosowaPrzeszkode()        //Metoda aktywujaca losowa przeszkode 
    {
        DezaktywujWszystkiePrzeszkody();

        if (przeszkody != null && przeszkody.Length > 0)
        {
            int indeks = Random.Range(0, przeszkody.Length);
            if (przeszkody[indeks] != null)
            {
                przeszkody[indeks].SetActive(true);
            }
        }

        if (celeZniszczalne != null && celeZniszczalne.Length > 0 && Random.value <= szansaNaCelZniszczalny)
        {
            int indeksCelu = Random.Range(0, celeZniszczalne.Length);
            if (celeZniszczalne[indeksCelu] != null)
            {
                celeZniszczalne[indeksCelu].gameObject.SetActive(true);
            }
        }

        if (monety != null && monety.Length > 0 && Random.value <= szansaNaMonete)
        {
            int indeksMonety = Random.Range(0, monety.Length);
            if (monety[indeksMonety] != null)
            {
                monety[indeksMonety].gameObject.SetActive(true);
            }
        }
    }

    public void DezaktywujWszystkiePrzeszkody()   //Metoda deaktywujaca wszystkie przeszkody
    {
        if (przeszkody != null)
        {
            for (int i = 0; i < przeszkody.Length; i++)
            {
                if (przeszkody[i] != null)
                {
                    przeszkody[i].SetActive(false);
                }
            }
        }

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
}
