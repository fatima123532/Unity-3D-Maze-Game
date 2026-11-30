using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 3f;
    public bool isAnimationEnabled = true;

    private bool movingToB = true;

    void Start()
    {
        // Start at point A
        if (pointA != null)
        {
            transform.position = pointA.position;
        }
    }

    void Update()
    {
        if (isAnimationEnabled && pointA != null && pointB != null)
        {
            if (movingToB)
            {
                // Move toward point B
                transform.position = Vector3.MoveTowards(transform.position, pointB.position, moveSpeed * Time.deltaTime);

                if (transform.position == pointB.position)
                {
                    movingToB = false;
                }
            }
            else
            {
                // Move back toward point A
                transform.position = Vector3.MoveTowards(transform.position, pointA.position, moveSpeed * Time.deltaTime);

                if (transform.position == pointA.position)
                {
                    movingToB = true;
                }
            }
        }
    }
}
