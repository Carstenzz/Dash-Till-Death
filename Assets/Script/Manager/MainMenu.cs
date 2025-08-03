using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingPanel;
    [SerializeField] private Image panelImage;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TextMeshProUGUI volumeText;

    public void OnClickStart()
    {
        SceneManager.LoadScene("Lobby");
    }

    public void OnClickTutorial()
    {
        SceneManager.LoadScene("Playground");
    }

    public void OnClickExit()
    {
        Application.Quit();
    }
}
