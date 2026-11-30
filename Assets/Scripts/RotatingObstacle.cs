using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    public Vector3 rotationAxis = Vector3.up;
    public float rotationSpeed = 90f;
    public bool isAnimationEnabled = true;

    void Update()
    {
        if (isAnimationEnabled == true)
        {
            transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
        }
    }
}
