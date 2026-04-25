using UnityEngine;
using UnityEngine.EventSystems;

public class MenuArrowFix : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public GameObject arrow;

    void OnEnable()
    {
        // Проверка при включении меню: если кнопка уже выбрана, включаем стрелку
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
            ShowArrow(true);
        else
            ShowArrow(false);
    }

    public void OnSelect(BaseEventData eventData) => ShowArrow(true);
    public void OnDeselect(BaseEventData eventData) => ShowArrow(false);

    private void ShowArrow(bool state)
    {
        if (arrow != null) arrow.SetActive(state);
    }
}