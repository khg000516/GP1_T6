using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBarUI : MonoBehaviour
{
    [SerializeField] private TMP_Text bossNameText;
    [SerializeField] private Slider healthSlider;
    //[SerializeField] private TMP_Text healthText;

    // 보스 체력 변경
    public void SetHealth(int currentHealth, int maxHealth)
    {
        gameObject.SetActive(true);

        int safeMaxHealth = Mathf.Max(1, maxHealth);
        int safeCurrentHealth =
            Mathf.Clamp(currentHealth, 0, safeMaxHealth);

        if (healthSlider != null)
        {
            healthSlider.minValue = 0;
            healthSlider.maxValue = safeMaxHealth;
            healthSlider.value = safeCurrentHealth;
        }
        /*
        if (healthText != null)
        {
            healthText.text =
                safeCurrentHealth + " / " + safeMaxHealth;
        }
        */
    }

    // 보스가 죽으면 체력바 숨기기
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}