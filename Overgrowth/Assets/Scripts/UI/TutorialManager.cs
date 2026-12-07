using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public List<GameObject> pages;
    public GameObject tutorialPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // startTutorial();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startTutorial()
    {
        GameData.Instance.inTutorial = true;
        Time.timeScale = 0;
        tutorialPanel.SetActive(true);
        pages[0].SetActive(true);
        pages[1].SetActive(false);
        pages[2].SetActive(false);
        pages[3].SetActive(false);
    }

    public void movePage(int index)
    {
        for(int i = 0; i < 4; i++)
        {
            if(i != index)
            {
                pages[i].SetActive(false);
            } else
            {
                pages[i].SetActive(true);
            }
        }
    }

    public void exit()
    {
        for(int i = 0; i < 4; i++)
        {
            pages[i].SetActive(false);
        }

        tutorialPanel.SetActive(false);
        GameData.Instance.inTutorial = false;
        Time.timeScale = 1;
    }
}
