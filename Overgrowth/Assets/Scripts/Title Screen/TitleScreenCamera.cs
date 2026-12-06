using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenCamera : MonoBehaviour
{
    public List<CinemachineCamera> cameras;
    public GameObject mainTitleScreenPanel;
    public GameObject startGameScreenPanel;
    public int cameraOn = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        setCamera(0);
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
}
