using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public List<GameObject> buttonTabs;

    // 0: main
    // 1: turrets
    // 2: plants
    public List<GameObject> panels;
    public List<GameObject> flowerIcons;
    public List<Sprite> sillies;
    public List<TextMeshProUGUI> resourceText;
    public List<TextMeshProUGUI> turretResourceText;
    public List<Placeable> turretPlace;
    public GameObject pausePanel;
    public GameObject gmaeOverPanel;
    public GameObject background;
    public UnityEngine.UI.Image fade;
    public UnityEngine.UI.Image mainPauseBG;
    public UnityEngine.UI.Image gameOverBG;
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI gameOverText;
    public TutorialManager tutorialManager;
    public bool isPaused;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(fadeIn());
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape) && !GameData.Instance.inTutorial && !GameData.Instance.lost)
        {
            if (!isPaused)
            {
                roundText.text = "ROUND " + (RoundManager.Instance.roundOn + 1);

                for(int i = 0; i < 3; i++)
                {
                    resourceText[i].text = GameData.Instance.resources[i] + "";
                }
                resourceText[3].text = GameData.Instance.money + "";

                for(int i = 0; i < 3; i++)
                {
                    if(GameData.Instance.plantCount[i] > 0)
                    {
                        flowerIcons[i].SetActive(true);
                    }
                }

                pausePanel.SetActive(true);
                goToMainPause();
                Time.timeScale = 0;
            } else
            {
                pausePanel.SetActive(false);
                Time.timeScale = 1;
            }
            
            isPaused = !isPaused;
        }
    }

    public void goToMainPause()
    {
        panels[0].SetActive(true);
        panels[1].SetActive(false);
        panels[2].SetActive(false);

        buttonTabs[0].transform.SetAsLastSibling();
        buttonTabs[1].transform.SetSiblingIndex(1);
        buttonTabs[2].transform.SetSiblingIndex(1);

        mainPauseBG.sprite = sillies[UnityEngine.Random.Range(0, sillies.Count)];
    }

    public void goToTurrets()
    {
        panels[0].SetActive(false);
        panels[1].SetActive(true);
        panels[2].SetActive(false);

        buttonTabs[0].transform.SetSiblingIndex(1);
        buttonTabs[1].transform.SetAsLastSibling();
        buttonTabs[2].transform.SetSiblingIndex(1);

        for(int i = 0; i < 3; i++)
        {
            Placeable on = turretPlace[i];

            turretResourceText[0 + 3*i].text = "" + on.cost[0];
            turretResourceText[1 + 3*i].text = "" + on.cost[1];
            turretResourceText[2 + 3*i].text = "" + on.cost[2];
        }
    }

    public void goToPanlts()
    {
        panels[0].SetActive(false);
        panels[1].SetActive(false);
        panels[2].SetActive(true);

        buttonTabs[0].transform.SetSiblingIndex(1);
        buttonTabs[1].transform.SetSiblingIndex(1);
        buttonTabs[2].transform.SetAsLastSibling();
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
        StartCoroutine(fadeOut(1));
    }

    public void restart()
    {
        Time.timeScale = 1;
        StartCoroutine(fadeOut(0));
    }

    public void viewTutorial()
    {
        pausePanel.SetActive(false);
        isPaused = false;
        GameData.Instance.inTutorial = true;
        tutorialManager.startTutorial();
    }

    public void loseGame()
    {
        Time.timeScale = 0;
        gmaeOverPanel.SetActive(true);
        gameOverText.text = "You Lose :(";
        gameOverBG.sprite = sillies[UnityEngine.Random.Range(0, sillies.Count)];
    }

    public void winGame()
    {
        Time.timeScale = 0;
        gmaeOverPanel.SetActive(true);
        gameOverText.text = "You Win :D";
        gameOverBG.sprite = sillies[UnityEngine.Random.Range(0, sillies.Count)];
    }

    public IEnumerator fadeOut(int dif)
    {
        fade.color = new Color(0, 0, 0, 0);

        float timeElasped = 0;
        float duration = 1;

        while(timeElasped <= duration)
        {
            timeElasped += Time.deltaTime;

            float newAlpha = Mathf.Lerp(0, 1, timeElasped / duration);
            fade.color = new Color(0, 0, 0, newAlpha);
            yield return null;
        }

        if(dif == 0)
        {
            SceneManager.LoadScene("SampleScene");
        } else
        {
            SceneManager.LoadScene("TitleScreen");
        }
    }

    public IEnumerator fadeIn()
    {
        fade.color = new Color(0, 0, 0, 1);

        float timeElasped = 2;
        float duration = 1;

        while(timeElasped >= 0)
        {
            timeElasped -= Time.deltaTime;

            float newAlpha = Mathf.Lerp(0, 1, timeElasped/ duration);
            fade.color = new Color(0, 0, 0, newAlpha);
            yield return null;
        }

        Time.timeScale = 0;
        tutorialManager.startTutorial();
    }
}
