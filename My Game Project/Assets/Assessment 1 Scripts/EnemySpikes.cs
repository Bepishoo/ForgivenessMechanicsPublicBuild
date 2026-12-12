using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemySpikes : MonoBehaviour
{
    [SerializeField] private float m_Damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.parent == null) return;

        if (collision.transform.parent.TryGetComponent<HealthScript>(out var healthScript))
        {
            healthScript.ApplyDamage(m_Damage, this);
        }
    }
}
