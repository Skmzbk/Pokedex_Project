using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Mejoras : MonoBehaviour
{


    public void Clicky()
    {
        Contador_Universal.Oro += 500000;

        Contador_Universal.Exp += 500000;
    }

    public void Reset()
    {
        Contador_Universal.Oro = 0;

        Contador_Universal.Exp = 0;
    }
}
