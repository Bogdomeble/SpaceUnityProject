using UnityEngine;

public enum TypPowerUpa
{
    Tarcza,
    SzybkiStrzal,
    PodwojnyStrzal
}

public class PowerUp : MonoBehaviour
{
    public TypPowerUpa typ = TypPowerUpa.Tarcza;
    public float czasTrwania = 6f;
    public float predkoscObrotu = 120f;
    public float zakresX = 3.2f;

    Vector3 pozycjaBazowa;
    bool pozycjaZapisana = false;

    void Awake()
    {
        pozycjaBazowa = transform.localPosition;
        pozycjaZapisana = true;
    }

    void OnEnable()
    {
        if (pozycjaZapisana)
        {
            float losX = Random.Range(-zakresX, zakresX);
            float losY = Random.Range(0.9f, 2.4f);
            transform.localPosition = new Vector3(losX, losY, pozycjaBazowa.z);
        }
    }

    void Update()
    {
        transform.Rotate(Vector3.up, predkoscObrotu * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        Gracz gracz = other.GetComponentInParent<Gracz>();
        if (gracz == null)
        {
            return;
        }

        switch (typ)
        {
            case TypPowerUpa.Tarcza:
                gracz.AktywujTarcze(czasTrwania);
                break;
            case TypPowerUpa.SzybkiStrzal:
                gracz.AktywujSzybkiStrzal(czasTrwania);
                break;
            case TypPowerUpa.PodwojnyStrzal:
                gracz.AktywujPodwojnyStrzal(czasTrwania);
                break;
        }

        gameObject.SetActive(false);
    }
}