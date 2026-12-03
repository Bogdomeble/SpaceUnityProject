using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class Gracz : MonoBehaviour
{
    public float grawitacja = 20f;
    public float wysokoscSkoku = 2.8f;
    public float predkoscRuchu = 4f;

    [Header("Strzelanie")]
    public GameObject prefabPocisku;
    public Transform punktStrzalu;
    public float czasMiedzyStrzalami = 0.25f;

    Rigidbody rigidbodyGracza;
    bool naZiemi = false;
    Vector3 domyslnaSkala;
    bool kuca = false;
    float czasNastepnegoStrzalu = 0f;

    void Start()
    {
        rigidbodyGracza = GetComponent<Rigidbody>();
        rigidbodyGracza.constraints = RigidbodyConstraints.FreezeRotation;
        rigidbodyGracza.useGravity = false; // uzywamy wlasnej grawitacji dla lepszej grywalnosci
        rigidbodyGracza.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        domyslnaSkala = transform.localScale;

        BoxCollider glownyCollider = GetComponent<BoxCollider>();
        glownyCollider.center = new Vector3(0f, 0.05f, -0.2f);
        glownyCollider.size = new Vector3(1.8f, 0.5f, 2.2f);

        Collider[] kolizjeDzieci = GetComponentsInChildren<Collider>();
        foreach (Collider col in kolizjeDzieci)
        {
            if (col.gameObject != gameObject)
            {
                col.enabled = false;
            }
        }
    }

    void Update()
    {
        float ruchPoziomy = Input.GetAxis("Horizontal");
        float ruchPionowy = Input.GetAxis("Vertical");

        float ruchGoraDol = 0f;
        if (Input.GetKey(KeyCode.Space)) ruchGoraDol = 1f;
        if (Input.GetKey(KeyCode.LeftControl)) ruchGoraDol = -1f;

        Vector3 predkosc = rigidbodyGracza.linearVelocity;
        predkosc.x = ruchPoziomy * predkoscRuchu;
        predkosc.z = ruchPionowy * predkoscRuchu;
        predkosc.y = ruchGoraDol * predkoscRuchu;
        rigidbodyGracza.linearVelocity = predkosc;

        if (GeneratorPodloza.instancja != null && GeneratorPodloza.instancja.CzyGraAktywna())
        {
            if (transform.position.y < -10f)
            {
                GeneratorPodloza.instancja.graSkonczona = true;
            }

            if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.F) || Input.GetKey(KeyCode.LeftShift)) &&
                Time.time >= czasNastepnegoStrzalu)
            {
                Wystrzel();
                czasNastepnegoStrzalu = Time.time + czasMiedzyStrzalami;
            }
        }
    }

    void Wystrzel()
    {
        Vector3 pozycja = punktStrzalu != null
            ? punktStrzalu.position
            : transform.position + transform.forward * 1.8f;
        Quaternion rotacja = punktStrzalu != null
            ? punktStrzalu.rotation
            : transform.rotation;

        if (prefabPocisku != null)
        {
            Instantiate(prefabPocisku, pozycja, rotacja);
        }
        else
        {
            GameObject pocisk = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pocisk.name = "Pocisk";
            pocisk.transform.position = pozycja;
            pocisk.transform.rotation = rotacja;
            pocisk.transform.localScale = new Vector3(0.3f, 0.3f, 0.8f);

            SphereCollider col = pocisk.GetComponent<SphereCollider>();
            col.isTrigger = true;

            Rigidbody rb = pocisk.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;

            pocisk.AddComponent<Pocisk>();
        }
    }

    void FixedUpdate()
    {
        // sztuczna grawitacja dziala tylko gdy NIE naciskamy spacji (lot naszym statkiem do gory)
        if (!Input.GetKey(KeyCode.Space))
        {
            rigidbodyGracza.AddForce(new Vector3(0, -grawitacja * rigidbodyGracza.mass, 0));
        }

        naZiemi = false;
    }

    void OnCollisionStay()
    {
        naZiemi = true;
    }

    float ObliczPredkoscSkoku()
    {
        return Mathf.Sqrt(2 * wysokoscSkoku * grawitacja);
    }

    void OnCollisionEnter(Collision kolizja)
    {
        if (GeneratorPodloza.instancja != null &&
            !GeneratorPodloza.instancja.graSkonczona &&
            kolizja.gameObject.CompareTag("Finish"))
        {
            GeneratorPodloza.instancja.graSkonczona = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (GeneratorPodloza.instancja != null &&
            !GeneratorPodloza.instancja.graSkonczona &&
            other.CompareTag("Finish"))
        {
            GeneratorPodloza.instancja.graSkonczona = true;
        }
    }
}
