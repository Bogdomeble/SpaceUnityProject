using UnityEngine;

public class TheEnd : MonoBehaviour
{
    private int wynikKoncowy;
    private DaneLeaderboard leaderboard;
    private Texture2D tloPanelu;
    private GUIStyle stylTytulu;
    private GUIStyle stylNaglowka;
    private GUIStyle stylWpisu;
    private GUIStyle stylPierwszego;

    void Start()
    {
        wynikKoncowy = PlayerPrefs.GetInt("Wynik gry", 0);
        leaderboard = Leaderboard.Wczytaj();
    }

    void PrzygotujStyle()
    {
        if (tloPanelu == null)
        {
            tloPanelu = new Texture2D(1, 1);
            tloPanelu.SetPixel(0, 0, new Color(0.05f, 0.07f, 0.14f, 0.85f));
            tloPanelu.Apply();
        }

        if (stylTytulu == null)
        {
            stylTytulu = new GUIStyle(GUI.skin.label)
            {
                fontSize = 35,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            stylTytulu.normal.textColor = new Color(0.35f, 1f, 0.55f);
        }

        if (stylNaglowka == null)
        {
            stylNaglowka = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            stylNaglowka.normal.textColor = new Color(1f, 0.85f, 0.3f);
        }

        if (stylWpisu == null)
        {
            stylWpisu = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            stylWpisu.normal.textColor = Color.white;
        }

        if (stylPierwszego == null)
        {
            stylPierwszego = new GUIStyle(stylWpisu)
            {
                fontStyle = FontStyle.Bold
            };
            stylPierwszego.normal.textColor = new Color(1f, 0.85f, 0.3f);
        }
    }

    void OnGUI()
    {
        PrzygotujStyle();

        float skala = Mathf.Clamp(Screen.height / 1080f, 0.6f, 2f);
        Matrix4x4 staraMacierz = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(skala, skala, 1f));

        float wirtualnaSzerokosc = Screen.width / skala;
        float szerokoscKarty = 640f;
        float wysokoscKarty = 450f;
        float x = (wirtualnaSzerokosc - szerokoscKarty) * 0.5f;
        float y = 240f;

        GUI.DrawTexture(new Rect(x, y, szerokoscKarty, wysokoscKarty), tloPanelu);

        GUI.Label(new Rect(x + 20f, y + 25f, szerokoscKarty - 40f, 65f),
            "WYNIK KONCOWY: " + wynikKoncowy + " PKT", stylTytulu);

        GUI.Label(new Rect(x + 20f, y + 105f, szerokoscKarty - 40f, 45f),
            "TOP 5 NAJLEPSZYCH WYNIKOW", stylNaglowka);

        if (leaderboard != null && leaderboard.proby != null && leaderboard.proby.Count > 0)
        {
            for (int i = 0; i < leaderboard.proby.Count; i++)
            {
                WpisLeaderboard wpis = leaderboard.proby[i];
                GUIStyle styl = i == 0 ? stylPierwszego : stylWpisu;
                GUI.Label(
                    new Rect(x + 20f, y + 160f + i * 44f, szerokoscKarty - 40f, 40f),
                    (i + 1) + ".  " + wpis.wynik + " pkt   (" + wpis.data + ")",
                    styl
                );
            }
        }
        else
        {
            GUI.Label(new Rect(x + 20f, y + 180f, szerokoscKarty - 40f, 40f),
                "Brak zapisanych prob", stylWpisu);
        }

        GUI.matrix = staraMacierz;
    }
}