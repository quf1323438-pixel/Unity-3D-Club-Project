using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Manager : Singleton<UI_Manager>
{
    [SerializeField] private GameObject UI_JobChoice;
    [SerializeField] private GameObject UI_MainMenu;
    [SerializeField] private GameObject UI_Setting;
    [SerializeField] private GameObject UI_Battle;


    public void JobChoice()
    {
        UI_MainMenu.SetActive(false);
        UI_JobChoice.SetActive(true);
    }

    public void Not_JobChoice()
    {
        UI_JobChoice.SetActive(false);
        UI_MainMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #endif
    }

    public void Setting()
    {
        UI_MainMenu.SetActive(false);
        UI_Setting.SetActive(true);
    }

    public void Not_Setting()
    {
        UI_MainMenu.SetActive(true);
        UI_Setting.SetActive(false);
    }

    public void StartBattle()
    {
        UI_JobChoice.SetActive(false);
        UI_Battle.SetActive(true);
    }

    
}
