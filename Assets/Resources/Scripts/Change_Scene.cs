using UnityEngine;
using UnityEngine.SceneManagement;

public class Change_Scene : MonoBehaviour {
    
    public void GoToGameplay() {
        SceneManager.LoadScene("Gameplay");
    }

    public void GoToMenu() {
        SceneManager.LoadScene("Menu");
    }

}