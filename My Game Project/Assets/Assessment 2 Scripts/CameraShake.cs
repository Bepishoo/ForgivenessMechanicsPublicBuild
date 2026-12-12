using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private Transform PlayerPrefab;
    [SerializeField] private Transform Camera;

    public IEnumerator CamShake(float duration, float strength)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * strength;
            float y = Random.Range(-1f, 1f) * strength;

            Camera.position = new Vector3(PlayerPrefab.position.x + x, PlayerPrefab.position.y + y, -10f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Return the camera to the player without shaking
        Camera.position = new Vector3(PlayerPrefab.position.x, PlayerPrefab.position.y, -10f);
    }
}

