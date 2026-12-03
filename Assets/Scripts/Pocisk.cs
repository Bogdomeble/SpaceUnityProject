using UnityEngine;

public class Pocisk : MonoBehaviour
{
    public float predkosc = 65f;
    public float czasZycia = 3f;
    public int obrazenia = 1;

    void Start()
    {
        Destroy(gameObject, czasZycia);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * predkosc * Time.deltaTime, Space.Self);
    }

    void OnTriggerEnter(Collider other)
    {
        ZniszczalnaPrzeszkoda cel = other.GetComponentInParent<ZniszczalnaPrzeszkoda>();
        if (cel != null)
        {
            cel.OtrzymajObrazenia(obrazenia);
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Finish"))
        {
            Destroy(gameObject);
        }
    }
}
