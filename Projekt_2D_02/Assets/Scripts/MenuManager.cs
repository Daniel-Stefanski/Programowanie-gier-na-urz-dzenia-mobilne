
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Student_vs_Sesja");
    }

    public void QuitGame()
    {
        Debug.Log("Zamykanie aplikacji.");
        Application.Quit();
    }
}