using UnityEngine;

public class PlayerHurtbox : MonoBehaviour
{
    private PlayerController controller;

    private void Awake()
    {
        // Находим основной скрипт на родителе
        controller = GetComponentInParent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Проверяем касание только этим маленьким коллайдером
        if (other.CompareTag("Spikes"))
        {
            controller.Die();
        }
        
        if (other.CompareTag("Finish"))
        {
            controller.Win();
        }
    }
}