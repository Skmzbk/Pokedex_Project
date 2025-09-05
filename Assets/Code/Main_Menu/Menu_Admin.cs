using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Menu_Admin : MonoBehaviour
{
    public List<BotonPestana> BotonPestanas;
    public Sprite idle, hover, active;
    public BotonPestana pestana_activa;
    public List<GameObject> ventanas;

    public void Anadir(BotonPestana button)
    {
        if (BotonPestanas == null)
        {
            BotonPestanas = new List<BotonPestana>();
        }
        BotonPestanas.Add(button);
    }

    public void Entrarpestana(BotonPestana button)
    {
        Resetearpestanas();
        if (pestana_activa == null || button != pestana_activa)
        {
            button.fondo.sprite = hover;
        }
        button.fondo.sprite = hover;
    }

    public void Salirpestana(BotonPestana button)
    {
        Resetearpestanas();
    }

    public void Clickpestana(BotonPestana button)
    {
        pestana_activa = button;
        Resetearpestanas();
        button.fondo.sprite = active;
        int index = button.transform.GetSiblingIndex();
        for (int i = 0; i < ventanas.Count; i++)
        {
            if (i==index)
            {
                ventanas[i].SetActive(true);
            }
            else
            {
                ventanas[i].SetActive(false);
            }
        }
    }

    public void Resetearpestanas()
    {
        foreach(BotonPestana button in BotonPestanas)
        {
            if (pestana_activa!= null && button == pestana_activa)
            {
                continue;
            }
            button.fondo.sprite = idle;
        }

    }

}
