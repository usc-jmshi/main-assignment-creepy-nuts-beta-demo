using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIScoreData : MonoBehaviour
{
    public GameObject player;
    public GameObject startPlatform;
    public float distance;
    public float time;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI timeText;

    // Update is called once per frame
    void Update()
    {
        CalculateDistance();
        UpdateHUD();
    }

    private void CalculateDistance()
    {
        distance = Vector3.Distance(player.transform.position, startPlatform.transform.position);
    }

    private void UpdateHUD()
    {
        time += Time.deltaTime;

        distanceText.text = distance.ToString("0");
        timeText.text = time.ToString("0.00");

    }
}
