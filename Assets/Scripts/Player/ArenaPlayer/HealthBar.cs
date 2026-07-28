using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class HealthBar : MonoBehaviour
{
    public Slider healthBarSlider;
    public Gradient healthBarGradient;
    public Image fill;

    public void SetMaxHealth(float health) {

        healthBarSlider.maxValue = health;
        healthBarSlider.value = health;
        fill.color = healthBarGradient.Evaluate(1f);
    }
    public void SetHealth(float health) {
        
        healthBarSlider.value = health;
        fill.color = healthBarGradient.Evaluate(healthBarSlider.normalizedValue);
    }
}
