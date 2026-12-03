using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SManager : MonoBehaviour
{
    public void IdzDoSceny()
    {
        GeneratorPodloza.ResetujStanGry();
        FadeSceny.PrzejdzDoSceny(1);
    }

    public void Wyjdz()
    {
        Application.Quit();
    }

    public void IdzInstrukca()
    {
        FadeSceny.PrzejdzDoSceny(2);
    }

    public void IdzMenu()
    {
        FadeSceny.PrzejdzDoSceny(0);
    }
}
