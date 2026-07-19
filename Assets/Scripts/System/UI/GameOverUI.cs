using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace com.Goosebump.Prototype
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private Image backgroundImage;

        [SerializeField] private Color victoryBgColor, defeatBgColor;
        [SerializeField] private GameObject victoryPanel, defeatPanel;

        void OnEnable() => GameManager.GameResult += DisplayGameOverScreen;

        void OnDisable() => GameManager.GameResult -= DisplayGameOverScreen;

        void Start()
        {
            victoryPanel.SetActive(false);
            defeatPanel.SetActive(false);

            backgroundImage.transform.localScale = Vector3.one * 0.001f;
        }

        public void DisplayGameOverScreen(bool win)
        {
            backgroundImage.color = win ? victoryBgColor : defeatBgColor;

            if(win)
                victoryPanel.SetActive(true);
            else
                defeatPanel.SetActive(true);

            backgroundImage.transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutBack);
        }

        //On-Click Event
        public void RestartLevel()
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }
    }
}