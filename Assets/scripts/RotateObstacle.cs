using UnityEngine;

public class RotateObstacle : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Speed of rotation in degrees per second.")]
    [SerializeField] private float rotationSpeed = 360f; // Полный оборот в секунду по умолчанию

    [Tooltip("Axis to rotate around. For 2D, this is usually the Z axis.")]
    [SerializeField] private Vector3 rotationAxis = Vector3.forward; // (0, 0, 1)

    private void Update()
    {
        // Вращаем объект каждый кадр
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }
}