using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(ImageConversion))]
public class BotonPestana : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public Menu_Admin menuAdmin;
    public Image fondo;

    public void OnPointerClick(PointerEventData eventData)
    {
        menuAdmin.Clickpestana(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        menuAdmin.Entrarpestana(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        menuAdmin.Salirpestana(this);
    }

    void Start()
    {
        fondo = GetComponent<Image>();
        menuAdmin.Anadir(this);
    }

}
