using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;

public class WinMenu : MonoBehaviour
{
    [SerializeField] private Button RestartButton;
    
    void Start()
    {
        if (RestartButton != null)
        {
            RestartButton.onClick.AddListener(RestartGame);
        }
        else
        {
            Debug.LogError("RestartButton no está asignado en el Inspector");
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Sample_Scene");
    }
}
