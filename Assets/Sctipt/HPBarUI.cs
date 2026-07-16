using UnityEngine;
using UnityEngine.UI;

public class HPBarUI : MonoBehaviour
{
    public Slider slider;

    public void SetHP(int currentHP, int maxHP)
    {
        slider.value = currentHP;
        slider.maxValue = maxHP;
    }
}
