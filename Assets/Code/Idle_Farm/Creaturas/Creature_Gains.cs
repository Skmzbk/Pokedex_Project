using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Creature_Gains : MonoBehaviour
{
    //incremento es el valor que toma Automata/veces que se ha comprado
    public float Incremento = 0f, tiempo = 0f;
    //cantidad que da y presio de compra
    public float Inicio, Automejora;
    public GameObject Texto_Boton,Stats;
    public Button Auto;
    public int lugar;
    private int ayuda;
    public Button tarjeta;

    public float Multiplicador=1;
    public string Nombre_Creatura;
    public Automata automata;
    public SaveData savedata;
    public LoadData loaddata;

    //costo del x2 y x4
    public float costoMejora;
    public bool x2Activo=false, x4Activo = false;
    public Button botonMejora;
    public GameObject Texto_Boton_Mejora;

    //Imagen creatura
    public Sprite oculto, bebe, joven, adulto;
    public Image imagen;

    public void Awake()
    {
        Inicio = .1f;
        Automejora = 10f;
        costoMejora = 500f;
        automata.AgregarCreatura(this);
        savedata.SalvarCreatura(this);
        loaddata.CargarCreatura(this);
        lugar = transform.GetSiblingIndex();
        ayuda = lugar;
        for (int i = 0; i < ayuda; i++)
        {
            Inicio *=10;
            Automejora *= 10f;
            costoMejora *= 10f;
        }
    }

    public void Clicky()
    {
        if (tiempo<1)
        {
            Incremento = Inicio;
        }
        else
        {
            Incremento += Inicio;
        }
            tiempo += 1;
            automata.AumentarOPS(lugar);
            Contador_Universal.Oro -= Automejora;
            Automejora += (Mathf.Floor(Automejora*.15f));
    }

    public void Mejora()
    {
        if (Contador_Universal.Exp >= costoMejora && !x2Activo)
        {
            Contador_Universal.Exp -= costoMejora;
            Multiplicador *= 2;
            x2Activo = true;
            automata.DuplicarOPS(lugar);
            Incremento *= Multiplicador;
            Inicio *= Multiplicador;
            costoMejora *= 5;
        }
        else if (Contador_Universal.Exp >= costoMejora && x2Activo && !x4Activo)
        {
            Contador_Universal.Exp -= costoMejora;
            Multiplicador *= 2;
            x4Activo = true;
            automata.DuplicarOPS(lugar);
            Incremento *= Multiplicador;
            Inicio *= Multiplicador;
        }

    }

    private void Update()
    {
        if (tiempo < 1 && Contador_Universal.Oro < Automejora)
        {
            tarjeta.interactable = false;
        }
        else
        {
            tarjeta.interactable = true;
        }

        //cuanto para Automejorar
        if (Automejora >= 1000000000)
        {
            Texto_Boton.GetComponent<Text>().text = "Capturar " + Automejora / 1000000000 + "B";
        }
        else if (Automejora >= 1000000 && Automejora < 1000000000)
        {
            Texto_Boton.GetComponent<Text>().text = "Capturar " + Automejora / 1000000 + "M";
        }
        else if (Automejora >= 1000 && Automejora < 1000000)
        {
            Texto_Boton.GetComponent<Text>().text = "Capturar " + Automejora / 1000 + "K";
        }
        else
        {
            Texto_Boton.GetComponent<Text>().text = "Capturar " + Automejora;
        }

        //display cuando se compran mejoras
        if (tiempo >= 1)
        {
            Stats.GetComponent<Text>().text = "Tienes " + tiempo +" "+ Nombre_Creatura+" " + Incremento + " O.p.s.";
        }


        //Boton automejora
        if (Contador_Universal.Oro >= Automejora)
        {
            Auto.interactable = true;
        }
        else
        {
            Auto.interactable = false;
        }

        //cuanto para multiplicadores
        if (!x2Activo)
        {
            if (costoMejora >= 1000000000)
            {
                Texto_Boton_Mejora.GetComponent<Text>().text = "x2 =" + costoMejora / 1000000000 + "B";
            }
            else if (costoMejora >= 1000000 && costoMejora < 1000000000)
            {
                Texto_Boton_Mejora.GetComponent<Text>().text = "x2 =" + costoMejora / 1000000 + "M";
            }
            else if (costoMejora >= 1000 && Automejora < 1000000)
            {
                Texto_Boton_Mejora.GetComponent<Text>().text = "x2 =" + costoMejora / 1000 + "K";
            }
            else
            {
                Texto_Boton_Mejora.GetComponent<Text>().text = "x2 =" + costoMejora;
            }            
        }
        else if (x2Activo && !x4Activo)
        {
            if (costoMejora >= 1000000000)
            {
                Texto_Boton_Mejora.GetComponent<Text>().text = "x4 =" + costoMejora / 1000000000 + "B";
            }
            else if (costoMejora >= 1000000 && costoMejora < 1000000000)
            {
                Texto_Boton_Mejora.GetComponent<Text>().text = "x4 =" + costoMejora / 1000000 + "M";
            }
            else if (costoMejora >= 1000 && Automejora < 1000000)
            {
                Texto_Boton_Mejora.GetComponent<Text>().text = "x4 =" + costoMejora / 1000 + "K";
            }
            else
            {
                Texto_Boton_Mejora.GetComponent<Text>().text = "x4 =" + costoMejora;
            }
        }

        //boton Multiplicadores
        if (Contador_Universal.Oro >= costoMejora && !x2Activo || Contador_Universal.Oro >= costoMejora && x2Activo && !x4Activo)
        {
            botonMejora.interactable = true;
        }
        else
        {
            botonMejora.interactable = false;
        }
    }
}
