using UnityEngine;

public class ScalingObstacle : MonoBehaviour
{
    public float minScale = 1f;
    public float maxScale = 5f;
    public float scaleSpeed = 1.5f;
    public bool isAnimationEnabled = true;

    private bool isGrowing = true;

    void Start()
    {
        // Start at minimum scale
        transform.localScale = new Vector3(minScale, minScale, minScale);
    }

    void Update()
    {
        if (isAnimationEnabled)
        {
            float currentScale = transform.localScale.x;

            if (isGrowing)
            {
                // Grow bigger every frame
                currentScale = currentScale + scaleSpeed * Time.deltaTime;

                if (currentScale >= maxScale)
                {
                    currentScale = maxScale;
                    isGrowing = false;
                }
            }
            else
            {
                // Shrink smaller every frame
                currentScale = currentScale - scaleSpeed * Time.deltaTime;

                if (currentScale <= minScale)
                {
                    currentScale = minScale;
                    isGrowing = true;
                }
            }

            // Keep scale between minScale and maxScale
            currentScale = Mathf.Clamp(currentScale, minScale, maxScale);
            transform.localScale = new Vector3(currentScale, currentScale, currentScale);
        }
    }
}
