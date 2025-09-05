using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Contador_Universal : MonoBehaviour
{
    public static float Oro;
    public static float Exp;
    public static int Nivel = 1;
    public GameObject Mostrador_Oro;
    public GameObject Mostrador_Exp;
    public GameObject Mostrador_Nivel;
    public GameObject Mostrador_Ops;
    public GameObject Mostrador_Expps;
    public static float OPS=0, EXPPS=0;



    private void Update()
    {

        //Mostrador de Oro
        if (Mathf.Floor(Oro)>=1000000)
        {
            Mostrador_Oro.GetComponent<Text>().text = Mathf.Floor(Oro / 1000000) + "M Pesos";
        }
        else if (Mathf.Floor(Oro) >= 1000 && Mathf.Floor(Oro) < 1000000)
        {
            Mostrador_Oro.GetComponent<Text>().text = Mathf.Floor(Oro / 1000) + "K Pesos";
        }
        else
        {
            //4 testing
            //Mostrador_Oro.GetComponent<Text>().text = Oro + " Pesos";
            Mostrador_Oro.GetComponent<Text>().text = Mathf.Floor(Oro) + " Pesos";
        }

        //Mostrador de EXP
        if (Mathf.Floor(Exp) >= 1000000)
        {
            Mostrador_Exp.GetComponent<Text>().text = Mathf.Floor(Exp / 1000000) + "M EXP";
        }

        else if (Mathf.Floor(Exp) >= 1000 && Mathf.Floor(Exp) < 1000000)
        {
            Mostrador_Exp.GetComponent<Text>().text = Mathf.Floor(Exp / 1000) + "K EXP";
        }

        else
        {
            Mostrador_Exp.GetComponent<Text>().text = Mathf.Floor(Exp) + " EXP";
            
        }

        //mostrador Nivel
        Mostrador_Nivel.GetComponent<Text>().text = Nivel.ToString();

        //mostrador ORO por segundo
        if (Mathf.Floor(OPS) >= 1000000)
        {
            Mostrador_Ops.GetComponent<Text>().text = Mathf.Floor(OPS / 1000000) + "M OPS";
        }
        else if (Mathf.Floor(OPS) >= 1000 && Mathf.Floor(OPS) < 1000000)
        {
            Mostrador_Ops.GetComponent<Text>().text = Mathf.Floor(OPS / 1000) + "K OPS";
        }
        else
        {
            Mostrador_Ops.GetComponent<Text>().text = Mathf.Floor(OPS) + " Ops";
        }

        //mostrador EXP por segundo
        Mostrador_Expps.GetComponent<Text>().text = Mathf.Floor(EXPPS) +" Eps";
    }
}
