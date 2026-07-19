using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System;

namespace com.Goosebump.Prototype
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private Button infoButton, closeButton;
        [SerializeField] private RectTransform infoPanel;

        private readonly float animDuration = 0.75f;

        void Start() => infoPanel.localScale = Vector3.one * 0.001f;

        //On-Click Event
        public void InfoButton()
        {
            infoButton.interactable = false;
            closeButton.interactable = true;
            infoPanel.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack);
        }

        //On-Click Event
        public void CloseButton()
        {
            infoButton.interactable = true;
            closeButton.interactable = false;
            infoPanel.DOScale(Vector3.one * 0.01f, animDuration).SetEase(Ease.InBack);
        }

        // On Click event
        public void QuitGame() => Application.Quit();
    }
}