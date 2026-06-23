using System;
using System.Collections.Generic;
using Managers;
using UnityEngine;

public class PopupsSceneController
{
    private readonly PopupsManager _popupsManager;

    public PopupsSceneController(PopupsManager popupsManager)
    {
        _popupsManager = popupsManager;
    }

    public void ShowPopupButtonHandler()
    {
        _popupsManager.ShowPopup<NovelPopup>(
            dataContainer: new NovelPopup.NovelPopupData
            {
                Title = "Test Title",
                Body = "Test Body",
                Actions = new List<PopupAction>
                {
                    new PopupAction
                    {
                        Title = "Good Choice",
                        Callback = () => Debug.Log("Good Choice clicked")
                    },
                    new PopupAction
                    {
                        Title = "Bad Choice",
                        Callback = () => Debug.Log("Bad Choice clicked")
                    }
                }
            }
        );
    }
}