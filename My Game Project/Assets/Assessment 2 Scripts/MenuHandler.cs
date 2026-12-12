using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class MenuHandler : MonoBehaviour
{
    private UIDocument m_UIDocument;
    private Button m_Play;
    private Button m_Exit;


    public AudioClip Metal_Pipe_SFX;

    private void Awake()
    {
        m_UIDocument = GetComponent<UIDocument>();

        if (m_UIDocument == null)
            Debug.LogError("No UIDocument found!");

        m_Play = m_UIDocument.rootVisualElement.Q<Button>("Playbtn");
        m_Exit = m_UIDocument.rootVisualElement.Q<Button>("Exitbtn");

    }

    private void Handle_PlayGame(ClickEvent clickEvent)
    {
        Debug.Log("Play button clicked!");
        SceneManager.LoadScene(1);
    }

    private void Handle_ExitGame(ClickEvent clickEvent)
    {
        Debug.Log("Exit button clicked!");
        Application.Quit();
    }

    private void Handle_OnHover(MouseOverEvent pointerOverEvent)
    {
        Debug.Log("I am being hovered over!");
        AudioSource.PlayClipAtPoint(Metal_Pipe_SFX, new Vector3(0, 0, 0), 150.0f);
    }

    private void OnEnable()
    {
        m_Play.RegisterCallback<ClickEvent>(Handle_PlayGame);
        m_Exit.RegisterCallback<ClickEvent>(Handle_ExitGame);
        m_Play.RegisterCallback<MouseOverEvent>(Handle_OnHover);
        m_Exit.RegisterCallback<MouseOverEvent>(Handle_OnHover);
    }

    private void OnDisable()
    {
        m_Play.UnregisterCallback<ClickEvent>(Handle_PlayGame);
        m_Exit.UnregisterCallback<ClickEvent>(Handle_ExitGame);
        m_Play.UnregisterCallback<MouseOverEvent>(Handle_OnHover);
        m_Exit.UnregisterCallback<MouseOverEvent>(Handle_OnHover);
    }

    private void OnHover()
    {

    }
}
