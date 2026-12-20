using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField PlayerName;
    public TMP_Dropdown animalDropdown;
    public int selectedAnimalIndex;
    public GameObject titleScreen;
    public GameObject highScoreScreen;

    public TMP_Text[] highscoreTexts;

    public void Start()
    {
        // Set the selected animal index from MenuManager
        selectedAnimalIndex = MenuManager.Instance.selectedAnimalIndex;
        animalDropdown.value = selectedAnimalIndex;
        PlayerName.text = MenuManager.Instance.Player.playerName;
    }

    public void StartNew()
    {
        MenuManager.Instance.Player.playerName = PlayerName.text;
        MenuManager.Instance.Player.animal = animalDropdown.options[animalDropdown.value].text;
        MenuManager.Instance.Player.time = 0;
        MenuManager.Instance.selectedAnimalIndex = animalDropdown.value;

        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void Exit()
    {

#if UNITY_EDITOR
        //Don't forget since this use editor code, need to add "using UnityEditor" at the top and wrap it between #if
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void ShowHighScores()
    {
        MenuManager.Instance.UpdateHighScoreUI(highscoreTexts);
        titleScreen.SetActive(false);
        highScoreScreen.SetActive(true);

    }

    public void BackToTitle()
    {
        titleScreen.SetActive(true);
        highScoreScreen.SetActive(false);
    }


}
