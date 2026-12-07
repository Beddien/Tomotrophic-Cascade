using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    public GameObject pauseScreen;
    public Slider hogSlider;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pauseScreen.SetActive(true);
            Time.timeScale = 0;
        }
    }

    void Unpause()
    {
        pauseScreen.SetActive(false);
        Time.timeScale = 1;
    }
    
    public void ToMenu()
    {
        pauseScreen.SetActive(false);
        InventoryManager.fruitsCollected = 0;
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }

    public void ToGame()
    {

        UnityEngine.SceneManagement.SceneManager.LoadScene("Level");
    }

    public void Settings()
    {
        
    }
}
