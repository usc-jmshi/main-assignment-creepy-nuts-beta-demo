using UnityEngine;

public class GameManager: MonoBehaviour {
  public static GameManager Instance { get; private set; }

  [SerializeField]
  private DeathWall _deathWall;
  [SerializeField]
  private PlayerController _playerController;
  [SerializeField]
  private Transform _startTransform;
  //Variables to show score
  [SerializeField]
  private GameObject uI;
  private float distance;
  private float time;

  public void Die(DeathCause cause = DeathCause.DeathWall)
  {
    Debug.Log($"Player died: {cause}");

    if (DeathAnalytics.Instance != null)
      DeathAnalytics.Instance.RecordDeath(cause);
    else
      Debug.LogError("DeathAnalytics.Instance is null! Add DeathAnalytics component to scene.");


    distance = uI.GetComponent<UIScoreData>().distance;
    time = uI.GetComponent<UIScoreData>().time;
    DeathScreenUI.Instance.GameOver(distance, time);

    //Commented out as working on new death screen for player

    //NotificationUI.Instance.Notify("DEAD", Color.magenta);
    // _playerController.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
    // _playerController.transform.position = _startTransform.position;

    // _playerController.GiveDash(PlayerController.MaxDashes);

    // _deathWall.Reset();
  }
  
  public void Restart()
    {
      _playerController.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
      _playerController.transform.position = _startTransform.position;

      _playerController.GiveDash(PlayerController.MaxDashes);

      PlatformManager.Instance.Reset();
      _deathWall.Reset();
      CollectibleManager.Instance.Reset();
    }

  private void Awake() {
    Instance = this;
    
  }
}
