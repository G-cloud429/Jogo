
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PollutionManager : MonoBehaviour
{
    public static PollutionManager Instance;

    public Slider pollutionBar;
    public TMP_Text pollutionText;
    public Image pollutionFog;

    private float pollution = 0f;
    private bool pollutionLimitReached = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdatePollutionUI();
    }

    public void AddPollution(float amount)
    {
        if (pollutionLimitReached) return;

        pollution += amount;
        pollution = Mathf.Clamp(pollution, 0f, 100f);

        UpdatePollutionUI();

        if (pollution >= 100f)
        {
            pollutionLimitReached = true;
            Debug.Log("GAME OVER! O oceano está demasiado poluído!");
            
            FindFirstObjectByType<GameTimer>().EndGamePollution();
        }
    }

    public void ReducePollution(float amount)
    {
        if (pollutionLimitReached) return;

        pollution -= amount;
        pollution = Mathf.Clamp(pollution, 0f, 100f);

        UpdatePollutionUI();
    }

    void UpdatePollutionUI()
    {
        pollutionBar.value = pollution;
        pollutionText.text = "POLUIÇÃO: " + Mathf.RoundToInt(pollution) + "%";

        Image fill = pollutionBar.fillRect.GetComponent<Image>();

        if (pollution < 40f)
            fill.color = Color.green;
        else if (pollution < 70f)
            fill.color = Color.yellow;
        else
            fill.color = Color.red;

        Color fogColor = new Color(0.25f, 0.55f, 0.25f);
        float fogAlpha = Mathf.Lerp(0f, 0.45f, pollution / 100f);

        pollutionFog.color = new Color(
            fogColor.r, fogColor.g, fogColor.b, fogAlpha
        );
    }
}
