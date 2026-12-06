using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public TextMeshProUGUI roundText;
    public bool isPaused;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
            {
                roundText.text = "ROUND " + (RoundManager.Instance.roundOn + 1);
                pausePanel.SetActive(true);
                Time.timeScale = 0;
            } else
            {
                pausePanel.SetActive(false);
                Time.timeScale = 1;
            }
            
            isPaused = !isPaused;
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        pausePanel.SetActive(false);
        isPaused = false;
    }

    public void ExitButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("TitleScreen");
    }
}
