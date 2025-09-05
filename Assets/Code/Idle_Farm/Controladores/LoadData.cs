using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadData : MonoBehaviour
{
    public List<Creature_Gains> creaturas;

    public void CargarCreatura(Creature_Gains animalito)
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

    void Start()
    {
        if (Main_Menu.EstaCargando)
        {
            Contador_Universal.Nivel = PlayerPrefs.GetInt("Nivel");
            Contador_Universal.Oro = PlayerPrefs.GetFloat("Oro");
            Contador_Universal.Exp = PlayerPrefs.GetFloat("Exp");
            LevelUp.Subirdenivel = PlayerPrefs.GetFloat("ExpSubirnivel");

            for (int e = 0; e < creaturas.Count; e++)
            {
                creaturas[e].Incremento = PlayerPrefs.GetFloat("Incremento" + e);
            }


            //ExpBooks.Incremento = PlayerPrefs.GetFloat("Libros_I");
            //ExpBooks.Automejora = PlayerPrefs.GetFloat("Libros_AM");
            //ExpBooks.tiempo = PlayerPrefs.GetFloat("Libros_T");

            //Entrenador.Incremento = PlayerPrefs.GetFloat("Entrenador_I");
            //Entrenador.Automejora = PlayerPrefs.GetFloat("Entrenador_AM");
            //Entrenador.tiempo = PlayerPrefs.GetFloat("Entrenador_T");

            //Companero.Incremento = PlayerPrefs.GetFloat("Companero_I");
            //Companero.Automejora = PlayerPrefs.GetFloat("Companero_AM");
            //Companero.tiempo = PlayerPrefs.GetFloat("Companero_T");
        }
    }

}
