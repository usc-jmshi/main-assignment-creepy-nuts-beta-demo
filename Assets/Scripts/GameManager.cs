using UnityEngine;

public class GameManager: MonoBehaviour {
  public static GameManager Instance { get; private set; }

  [SerializeField]
  protected DeathWall _deathWall;
  [SerializeField]
  protected PlayerController _playerController;
  [SerializeField]
  protected Transform _startTransform;
  //Variables to show score
  [SerializeField]
  private UIScoreData uIScoreData;
  private float distance;
  private float time;

  public virtual void Die(DeathCause cause = DeathCause.DeathWall)
  {
    Debug.Log($"Player died: {cause}");

    if (DeathAnalytics.Instance != null)
      DeathAnalytics.Instance.RecordDeath(cause);
    else
      Debug.LogError("DeathAnalytics.Instance is null! Add DeathAnalytics component to scene.");

    if (uIScoreData.TryGetComponent<UIScoreData>(out UIScoreData _))
    {
      distance = uIScoreData.GetComponent<UIScoreData>().maxDistance;
      time = uIScoreData.GetComponent<UIScoreData>().time;
    }
    DeathScreenUI.Instance.GameOver(distance, time);
  }
  // public virtual void Die(DeathCause cause = DeathCause.DeathWall)
  // {
  //     Debug.Log($"Player died: {cause}");

  //     if (DeathAnalytics.Instance != null)
  //         DeathAnalytics.Instance.RecordDeath(cause);
  //     else
  //         Debug.LogError("DeathAnalytics.Instance is null! Add DeathAnalytics component to scene.");

  //     // Get distance & time from ScoreUI (UI Toolkit version)
  //     ScoreUI scoreUI = FindObjectOfType<ScoreUI>();
  //     float distance = 0f;
  //     float time = 0f;

  //     if (scoreUI != null)
  //     {
  //         distance = scoreUI.maxDistance;
  //         time = scoreUI.time;
  //     }

  //     // CALL THE NEW UI TOOLKIT DEATH SCREEN
  //     PlayerDiesUI.Instance.GameOver(distance, time);
  // }
  public void Restart()
    {
      _playerController.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
      _playerController.transform.position = _startTransform.position;

      _playerController.GiveDash(PlayerController.MaxDashes);

      PlatformManager.Instance.Reset();
      _deathWall.Reset();
    CollectibleManager.Instance.Reset();

    distance = 0;
    time = 0;
      
    }

  private void Awake() {
    Instance = this;
    distance = 0;
    time = 0;
  }
}
