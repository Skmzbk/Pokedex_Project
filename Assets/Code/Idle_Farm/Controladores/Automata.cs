using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Automata : MonoBehaviour
{
    public static float Times=1f;
    public static float Gold;
    public List<Creature_Gains> creaturas;
    public static int numerocreaturas;

    public void Start()
    {
        InvokeRepeating("Automatizar", 1, 1);
    }

    public void AgregarCreatura(Creature_Gains animalito)
    {
        if (creaturas == null)
        {
            creaturas = new List<Creature_Gains>();
        }
        creaturas.Add(animalito);
        creaturas.Sort(AcomodarLista);
        numerocreaturas = creaturas.Count;
    }

    private int AcomodarLista(Creature_Gains x, Creature_Gains y)
    {
        if (x.lugar < y.lugar)
        {
            return -1;
        }
        else if (x.lugar > y.lugar)
        {
            return 1;
        }
        return 0;
    }

    public void AumentarOPS (int lugar)
    {
        Contador_Universal.OPS += creaturas[lugar].Inicio;
    }

    public void DuplicarOPS(int lugar)
    {
        Contador_Universal.OPS += creaturas[lugar].Incremento;
    }


    void Automatizar()
    {
        for (int e = 0; e < creaturas.Count; e++)
        {
            Contador_Universal.Oro += creaturas[e].Incremento;
        }
    }
}
