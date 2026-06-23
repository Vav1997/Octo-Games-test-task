using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class NovelPopup : BasePopup
{
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _bodyText;


    [SerializeField] private Transform _buttonContainer;
    [SerializeField] private Button _buttonPrefab;

    private NovelPopupData _data;

    public override void Initialize(IViewDataContainer dataContainer = null)
    {
        _data = (NovelPopupData)dataContainer;

        _titleText.text = _data.Title;
        _bodyText.text = _data.Body;

        BuildButtons();
    }

    private void BuildButtons()
    {
        ClearButtons();

        foreach (var action in _data.Actions)
        {
            var button = Instantiate(_buttonPrefab, _buttonContainer);
            button.GetComponentInChildren<TextMeshProUGUI>().text = action.Title;

            button.onClick.AddListener(() =>
            {
                action.Callback?.Invoke();
            });
        }
    }

    private void ClearButtons()
    {
        for (int i = 0; i < _buttonContainer.childCount; i++)
        {
            Destroy(_buttonContainer.GetChild(i).gameObject);
        }
    }

    public override void DeInitialize()
    {
        
    }

    protected override IEnumerator show(Action beforeShow = null, Action afterShow = null) {
    yield return transform
        .DOScale(1f, .4f)
        .SetEase(Ease.OutBack)
        .WaitForCompletion();
}

protected override IEnumerator hide(Action beforeHide = null, Action afterHide = null) {
    yield return transform
        .DOScale(0f, .4f)
        .SetEase(Ease.InBack)
        .WaitForCompletion();
}

    public class NovelPopupData : IPopupData
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public List<PopupAction> Actions { get; set; } = new List<PopupAction>();
    }
}