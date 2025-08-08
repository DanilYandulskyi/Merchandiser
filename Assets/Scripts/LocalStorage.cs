using UnityEngine;

public class LocalStorage : MonoBehaviour
{
    [SerializeField] private Buttons _buttons;

    private int playerLevel = 1;

    private void Start()
    {
        if (PlayerPrefs.HasKey("PlayerLevel"))
        { 
            LoadGame();
        }
        else
        {
            SaveGame();
        }
    }

    public void SaveGame()
    {
        PlayerPrefs.SetInt("PlayerLevel", playerLevel);
        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        if (PlayerPrefs.HasKey("PlayerLevel"))
        {
            playerLevel = PlayerPrefs.GetInt("PlayerLevel");
        }
    }
}