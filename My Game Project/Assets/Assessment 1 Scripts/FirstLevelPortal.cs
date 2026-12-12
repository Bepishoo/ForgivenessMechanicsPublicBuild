using UnityEngine;
using UnityEngine.SceneManagement;

public class FirstLevelPortal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene(2);
    }
}
