using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class WpisLeaderboard
{
    public int wynik;
    public string data;
}

[Serializable]
public class DaneLeaderboard
{
    public List<WpisLeaderboard> proby = new List<WpisLeaderboard>();
}

public static class Leaderboard
{
    const int MaksLiczbaProb = 5;

    public static string SciezkaPliku => Path.Combine(Application.persistentDataPath, "leaderboard.json");

    public static void DodajProbe(int wynik)
    {
        DaneLeaderboard dane = Wczytaj();
        dane.proby.Insert(0, new WpisLeaderboard
        {
            wynik = wynik,
            data = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
        });

        while (dane.proby.Count > MaksLiczbaProb)
        {
            dane.proby.RemoveAt(dane.proby.Count - 1);
        }

        string json = JsonUtility.ToJson(dane, true);
        File.WriteAllText(SciezkaPliku, json);
    }

    public static DaneLeaderboard Wczytaj()
    {
        if (!File.Exists(SciezkaPliku))
        {
            return new DaneLeaderboard();
        }

        try
        {
            string json = File.ReadAllText(SciezkaPliku);
            DaneLeaderboard dane = JsonUtility.FromJson<DaneLeaderboard>(json);
            if (dane == null || dane.proby == null)
            {
                return new DaneLeaderboard();
            }
            return dane;
        }
        catch
        {
            return new DaneLeaderboard();
        }
    }
}
