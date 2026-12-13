using UnityEngine;
using static PlayerController;

public class NoiseDebugger : MonoBehaviour
{
    private Vector3 lastNoisePosition;
    private float lastNoiseRadius;
    private float lastNoiseTime;

    void OnEnable() { NoiseSystem.OnNoise += HandleNoise; }
    void OnDisable() { NoiseSystem.OnNoise -= HandleNoise; }
    void HandleNoise(Vector3 position, float radius)
    {
        Debug.Log($"Noise! Radius {radius} m");
        lastNoisePosition = position;
        lastNoiseRadius = radius;
        lastNoiseTime = Time.time;
    }
    void OnDrawGizmos()
    {
        if (lastNoiseRadius == 0f)
            return;
        else if (Time.time - lastNoiseTime > 1.5f)
            return;
        else
            {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(lastNoisePosition, lastNoiseRadius);
        }
    }
}
