using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public Slider volumeSlider;
    public void PlayGame()
    {
        SceneManager.LoadScene("Cutscene");
    }

    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("Volume", 100f);

        volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume / 100f;
    }

    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void SetFullScreen()
    {
        Screen.SetResolution(1920, 1080, FullScreenMode.ExclusiveFullScreen);
    }

    public void SetWindowed()
    {
        Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
    }

    public void SetBorderlessWindow()
    {
        Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void SetVolume(float value)
    {
        Debug.Log("Volume = " + value);
        AudioListener.volume = value / 100f;
        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }
}