using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Menu References")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Image panelImage;

    private bool isPaused = false;

    //private void Start()
    //{
    //    SoundSetting.Instance.ApplyVolume();
    //}

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menuPanel.activeSelf)
            {
                TogglePauseMenu(); 
            }
            else
            {
                TogglePauseMenu(); 
            }
        }
    }

    private void TogglePauseMenu()
    {
        if (isPaused) panelImage.color = new Color(0f, 0f, 0f, 0f);
        else panelImage.color = new Color(0f, 0f, 0f, 0.75f);

        isPaused = !isPaused;
        menuPanel.SetActive(isPaused);
    }

    public void OnResume()
    {
        isPaused = false;
        menuPanel.SetActive(false);
    }

    public void OnExit()
    {
        SceneManager.LoadScene("MainMenu"); 
    }
}
