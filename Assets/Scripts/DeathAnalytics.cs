using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public enum DeathCause
{
    DeathWall,
    FellOffPlatform,
    Obstacle,
    Abandoned,
    Quit
}

public class DeathAnalytics : MonoBehaviour
{
    public static DeathAnalytics Instance { get; private set; }
    
    private float survivalStartTime;
    private int colorSwitches;
    private int dashCount;
    private float maxDistance;
    private float totalVisibilityTime;
    private float visibilityStartTime;
    private bool isVisible;
    private const string FORM_URL = "https://docs.google.com/forms/d/e/1FAIpQLScyYWkslH_p_cVRZpg3mebNviUg3KvmGGPonxCAAhElUuav4g/formResponse";
    
    private void Awake()
    {
        Instance = this;
        StartSurvivalTimer();
    }
    
    public void StartSurvivalTimer()
    {
        survivalStartTime = Time.time;
        colorSwitches = 0;
        dashCount = 0;
        maxDistance = 0f;
        totalVisibilityTime = 0f;
        isVisible = true;
        visibilityStartTime = Time.time;
    }
    
    public void RecordColorSwitch()
    {
        colorSwitches++;
    }
    
    public void RecordDash()
    {
        dashCount++;
    }
    
    public void UpdateDistance(float distance)
    {
        if (distance > maxDistance)
            maxDistance = distance;
    }
    
    public void SetVisibility(bool visible)
    {
        if (isVisible && !visible)
        {
            // Becoming invisible - add current visible time
            totalVisibilityTime += Time.time - visibilityStartTime;
        }
        else if (!isVisible && visible)
        {
            // Becoming visible - start new timer
            visibilityStartTime = Time.time;
        }
        isVisible = visible;
    }
    
    public void RecordDeath(DeathCause cause)
    {
        // Final visibility calculation if still visible
        if (isVisible)
            totalVisibilityTime += Time.time - visibilityStartTime;
            
        float survivalTime = Time.time - survivalStartTime;
        float avgVisibility = survivalTime > 0 ? (totalVisibilityTime / survivalTime) * 100f : 0f;
        
        StartCoroutine(SendToGoogleForm(survivalTime, cause, maxDistance, avgVisibility));
        StartSurvivalTimer();
    }
    
    private IEnumerator SendToGoogleForm(float timeSpent, DeathCause cause, float distance, float visibility)
    {
        Debug.Log($"Sending to form: Time={timeSpent:F1}s, Cause={GetCauseString(cause)}, Colors={colorSwitches}, Dashes={dashCount}, Distance={distance:F1}, Visibility={visibility:F1}%");
        
        WWWForm form = new WWWForm();
        
        form.AddField("entry.1616513856", "Death Event");
        form.AddField("entry.441659625", Mathf.RoundToInt(timeSpent).ToString());
        form.AddField("entry.1626598288", GetCauseString(cause));
        form.AddField("entry.694169683", colorSwitches.ToString());
        form.AddField("entry.969517712", dashCount.ToString());
        form.AddField("entry.2129873647", Mathf.RoundToInt(distance).ToString());
        form.AddField("entry.1084650254", Mathf.RoundToInt(visibility).ToString());
        
        UnityWebRequest www = UnityWebRequest.Post(FORM_URL, form);
        yield return www.SendWebRequest();
        
        if (www.result != UnityWebRequest.Result.Success)
            Debug.Log("Analytics failed: " + www.error);
        else
            Debug.Log("Analytics sent successfully!");
    }
    
    private string GetCauseString(DeathCause cause)
    {
        return cause switch
        {
            DeathCause.DeathWall => "Caught by Chasing Object",
            DeathCause.FellOffPlatform => "Block Landing Missed",
            DeathCause.Obstacle => "Obstacle",
            DeathCause.Abandoned => "User Abandonment",
            DeathCause.Quit => "User Quit",
            _ => "Unknown"
        };
    }
    
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) RecordDeath(DeathCause.Abandoned);
    }
    
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) RecordDeath(DeathCause.Abandoned);
    }
}