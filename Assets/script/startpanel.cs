using UnityEngine;

public class StartMenu : MonoBehaviour
{
    public GameObject startPanel;
    public player playerMovement;

    private void Start()
    {
        startPanel.SetActive(true);

        playerMovement.enabled = false;

        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        startPanel.SetActive(false);

        playerMovement.enabled = true;

        Time.timeScale = 1f;
    }
}