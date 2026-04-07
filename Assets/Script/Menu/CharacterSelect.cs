using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterSelect : MonoBehaviour
{
    public Sprite[] characters; 
    public Image characterDisplay; 
    private int selectedIndex = 0;

    void Start()
    {
        ShowCharacter();
    }

    public void NextCharacter()
    {
        selectedIndex++;
        if (selectedIndex >= characters.Length) selectedIndex = 0;
        ShowCharacter();
    }

    public void PreviousCharacter()
    {
        selectedIndex--;
        if (selectedIndex < 0) selectedIndex = characters.Length - 1;
        ShowCharacter();
    }

    void ShowCharacter()
    {
        characterDisplay.sprite = characters[selectedIndex];
    }

    public void PlayGame()
    {
        PlayerPrefs.SetInt("SelectedCharacter", selectedIndex);
        SceneManager.LoadScene("Game"); // Nom de ta scène de jeu
    }
}