using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private HealthScript m_HealthScript;
    private Vector2 SpawnPoint;

    private void Awake()
    {
        m_HealthScript = GetComponent<HealthScript>();

        Debug.Assert(m_HealthScript != null);
    }

    private void Start()
    {
        m_HealthScript.OnDamaged += Handle_OnHealthDamage;
        m_HealthScript.OnDead += Handle_OnPlayerDies;
        SpawnPoint = transform.position;
    }

    private void OnDestroy()
    {
        m_HealthScript.OnDamaged -= Handle_OnHealthDamage;
        m_HealthScript.OnDead -= Handle_OnPlayerDies;
    }

    private void Handle_OnHealthDamage(float currentHealth, float maxHealth, float inboundDamage)
    {
        GameObject.FindGameObjectsWithTag("Collider");
        Debug.Log($"Current Health is: {currentHealth} out of: {maxHealth} and Damage recieved was: {inboundDamage}");

    }

    private void Handle_OnPlayerDies(MonoBehaviour causer)
    {
        Debug.Log($"Our player died due to: {causer.gameObject.name}");
        transform.position = SpawnPoint;
    }
}
