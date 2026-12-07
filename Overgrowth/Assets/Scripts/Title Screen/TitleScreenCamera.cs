using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenCamera : MonoBehaviour
{
    public List<CinemachineCamera> cameras;
    public GameObject mainTitleScreenPanel;
    public GameObject startGameScreenPanel;
    public GameObject creditsPanel;
    public UnityEngine.UI.Image fadePanel;
    public int cameraOn = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        setCamera(0);
        StartCoroutine(fadeIn());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void moveToStartScreen()
    {
        mainTitleScreenPanel.SetActive(false);
        setCamera(1);
        StartCoroutine(waitStartScreen());
    }

    public void moveToTitleScreen()
    {
        startGameScreenPanel.SetActive(false);
        setCamera(0);
        StartCoroutine(waitTitleScreen());
    }

    public void startEasy()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void setCamera(int index)
    {
        cameras[cameraOn].Priority = 0;
        cameras[index].Priority = 1;
        cameraOn = index;
    }

    public void moveToCredits()
    {
        mainTitleScreenPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void exitCredits()
    {
        creditsPanel.SetActive(false);
        mainTitleScreenPanel.SetActive(true);
    }

    public void startGame(int dif)
    {
        StartCoroutine(fadeOut(dif));
    }

    public IEnumerator WaitToSetCamera(int index, float time)
    {
        yield return new WaitForSeconds(time);
        setCamera(index);
    }

    public IEnumerator waitStartScreen()
    {
        yield return new WaitForSeconds(2);
        startGameScreenPanel.SetActive(true);
    }

    public IEnumerator waitTitleScreen()
    {
        yield return new WaitForSeconds(2);
        mainTitleScreenPanel.SetActive(true);
    }

    public IEnumerator fadeOut(int dif)
    {
        fadePanel.color = new Color(0, 0, 0, 0);

        float timeElasped = 0;
        float duration = 1;

        while(timeElasped <= duration)
        {
            timeElasped += Time.deltaTime;

            float newAlpha = Mathf.Lerp(0, 1, timeElasped / duration);
            fadePanel.color = new Color(0, 0, 0, newAlpha);
            yield return null;
        }

        if(dif == 0)
        {
            startEasy();
        }
    }

    public IEnumerator fadeIn()
    {
        fadePanel.color = new Color(0, 0, 0, 1);

        float timeElasped = 2;
        float duration = 1;

        while(timeElasped >= 0)
        {
            timeElasped -= Time.deltaTime;

            float newAlpha = Mathf.Lerp(0, 1, timeElasped/ duration);
            fadePanel.color = new Color(0, 0, 0, newAlpha);
            yield return null;
        }
    }
}
