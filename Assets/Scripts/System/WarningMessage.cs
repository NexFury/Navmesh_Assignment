using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.Goosebump.Prototype
{
    public class WarningMessage : MonoBehaviour
    {
        [SerializeField] private Image warningTextBg;
        [SerializeField] private TMP_Text warningText;

        private WaitForSeconds waitTime = new(2);

        private Coroutine warningCoroutine;

        [HideInInspector] public static WarningMessage Instance;

        void Awake() => Instance = this;

        void Start() => warningTextBg.gameObject.SetActive(false);

        public void DisplayWarningMessage(string message)
        {
            if(warningCoroutine != null)
                StopCoroutine(warningCoroutine);

            warningCoroutine = StartCoroutine(DisplayWarningText(message));
        }

        private IEnumerator DisplayWarningText(string message)
        {
            // Can be animated using Dotween but keeping it simple for this prototype
            warningTextBg.gameObject.SetActive(true);
            warningText.text = message;
            yield return waitTime;
            warningTextBg.gameObject.SetActive(false);
        }
    }
}