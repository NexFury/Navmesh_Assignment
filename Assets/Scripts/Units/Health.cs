using UnityEngine;
using UnityEngine.UI;

namespace com.Goosebump.Prototype
{
    [RequireComponent(typeof(Canvas))]
    public class Health : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;

        [SerializeField] private Color highHealth, medHealth, lowHealth;

        [SerializeField] private Slider healthBar;
        [SerializeField] private Image fill;

        private float currentHealth, maxHealth = 100;

        public float CurrentHealth => currentHealth;

        void Start()
        {
            if(canvas == null)
                canvas = GetComponent<Canvas>();

            if(canvas.worldCamera == null)
                canvas.worldCamera = Camera.main;

            // Initializing values
            currentHealth = maxHealth;
            healthBar.minValue = 0;
            healthBar.maxValue = healthBar.value = currentHealth;
            DisplayHealthBar();
        }

        private void DisplayHealthBar() => healthBar.gameObject.SetActive(healthBar.value > 0 && healthBar.value < healthBar.maxValue);

        private void Heal(float healAmount) => SetHealth(currentHealth + healAmount);

        public void TakeDamage(float damageAmount)
        {
            SetHealth(currentHealth - damageAmount);

            //Die logic goes here
        }

        private void SetHealth(float newHealth)
        {
            currentHealth = Mathf.Clamp(newHealth, 0, maxHealth);
            healthBar.value = currentHealth;

            DisplayHealthBar();
            UpdateFillColor();
        }

        private void UpdateFillColor()
        {
            Color targetColor;
            switch (currentHealth)
            {
                case >= 70:
                    targetColor = highHealth;
                    break;
                case >= 30 and < 70:
                    targetColor = medHealth;
                    break;
                default:
                    targetColor = lowHealth;
                    break;
            }

            if(fill.color != targetColor)
                fill.color = targetColor;
        }
    }
}