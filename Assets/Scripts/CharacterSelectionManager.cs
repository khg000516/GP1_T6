using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectionManager : MonoBehaviour
{
    public void SelectWarrior()
    {
        StartGame("Warrior");
    }

    public void SelectArcher()
    {
        StartGame("Archer");
    }

    public void SelectMage()
    {
        StartGame("Mage");
    }

    private void StartGame(string characterName)
    {
        PlayerPrefs.SetString("SelectedCharacter", characterName);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}
