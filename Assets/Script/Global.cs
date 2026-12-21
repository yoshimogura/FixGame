using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Global : MonoBehaviour
{
    [Header("UI References")]
    public Slider hpSlider;
    public Image fillImage;         // ★追加：色を変えるためのFillのImage
    public TextMeshProUGUI HPText;

    [Header("Player Reference")]
    public Player PlayerHP;

    void Start()
    {
        if (PlayerHP == null)
        {
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj != null)
            {
                PlayerHP = playerObj.GetComponent<Player>();
            }
        }
    }

    void Update()
    {
        if (PlayerHP == null) return;

        if (hpSlider != null)
        {
            float ratio = (float)PlayerHP.hp / 100f;
            hpSlider.value = ratio;

            if (fillImage != null)
            {
                if (ratio > 0.5f)
                {
                    fillImage.color = new Color(0.2f, 0.8f, 0.2f); // 50%より上：緑
                }
                else if (ratio > 0.2f)
                {
                    fillImage.color = new Color(0.9f, 0.8f, 0.1f); // 20%〜50%：黄色
                }
                else
                {
                    fillImage.color = new Color(0.9f, 0.2f, 0.2f); // 20%以下：赤
                }
            }
        }

        if (HPText != null)
        {
            HPText.text = $"{PlayerHP.hp}%";
        }
    }
    
}