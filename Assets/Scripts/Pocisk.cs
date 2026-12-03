using UnityEngine;

public class Pocisk : MonoBehaviour
{
    public float predkosc = 65f;
    public float czasZycia = 3f;
    public int obrazenia = 1;
    public float promienWykrywania = 0.25f;
    public GameObject efektTrafienia;

    void Start()
    {
        Destroy(gameObject, czasZycia);
    }

    void Update()
    {
        float dystans = predkosc * Time.deltaTime;
        Vector3 kierunek = transform.forward;

        if (Physics.SphereCast(transform.position, promienWykrywania, kierunek, out RaycastHit hit, dystans, ~0, QueryTriggerInteraction.Collide))
        {
            if (ObsluzTrafienie(hit.collider, hit.point))
            {
                return;
            }
        }

        transform.Translate(Vector3.forward * dystans, Space.Self);
    }

    void OnTriggerEnter(Collider other)
    {
        ObsluzTrafienie(other, transform.position);
    }

    bool ObsluzTrafienie(Collider other, Vector3 punktTrafienia)
    {
        if (other.GetComponentInParent<Gracz>() != null)
        {
            return false;
        }

        ZniszczalnaPrzeszkoda cel = other.GetComponentInParent<ZniszczalnaPrzeszkoda>();
        if (cel != null)
        {
            cel.OtrzymajObrazenia(obrazenia);
            SpawnujEfekt(punktTrafienia);
            Destroy(gameObject);
            return true;
        }

        if (other.CompareTag("Finish"))
        {
            SpawnujEfekt(punktTrafienia);
            Destroy(gameObject);
            return true;
        }

        return false;
    }

    void SpawnujEfekt(Vector3 pozycja)
    {
        if (efektTrafienia != null)
        {
            GameObject efekt = Instantiate(efektTrafienia, pozycja, Quaternion.identity);
            Destroy(efekt, 1.5f);
        }
    }
}