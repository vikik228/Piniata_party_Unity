using UnityEngine;
using UnityEngine.EventSystems;

public class MenuArrowHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject arrow; // Сюда в инспекторе перетащи стрелку этой кнопки

    void OnEnable() => arrow.SetActive(false); // Выключаем стрелки при открытии меню

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (arrow != null) arrow.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (arrow != null) arrow.SetActive(false);
    }
}