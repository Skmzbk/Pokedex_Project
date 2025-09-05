using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveData : MonoBehaviour
{
    public List<Creature_Gains> creaturas;

    public void Start()
    {
        InvokeRepeating("GuardarPartida", 60,60);
    }

    public void SalvarCreatura(Creature_Gains animalito)
    {
        if (creaturas == null)
        {
            creaturas = new List<Creature_Gains>();
        }
        creaturas.Add(animalito);
        creaturas.Sort(AcomodarLista);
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

    void GuardarPartida()
    {
        PlayerPrefs.SetInt("Nivel",Contador_Universal.Nivel);
        PlayerPrefs.SetFloat("Oro", Contador_Universal.Oro);
        PlayerPrefs.SetFloat("Exp", Contador_Universal.Exp);
        PlayerPrefs.SetFloat("ExpSubirnivel", LevelUp.Subirdenivel);

        for (int e = 0; e < creaturas.Count; e++)
        {
            PlayerPrefs.SetFloat("Incremento"+e,creaturas[e].Incremento);
        }

        //PlayerPrefs.SetFloat("Libros_I", ExpBooks.Incremento);
        //PlayerPrefs.SetFloat("Libros_AM", ExpBooks.Automejora);
        //PlayerPrefs.SetFloat("Libros_T", ExpBooks.tiempo);

        //PlayerPrefs.SetFloat("Entrenador_I", Entrenador.Incremento);
        //PlayerPrefs.SetFloat("Entrenador_AM", Entrenador.Automejora);
        //PlayerPrefs.SetFloat("Entrenador_T", Entrenador.tiempo);

        //PlayerPrefs.SetFloat("Companero_I", Companero.Incremento);
        //PlayerPrefs.SetFloat("Companero_AM", Companero.Automejora);
        //PlayerPrefs.SetFloat("Companero_T", Companero.tiempo);
    }

}
