using UnityEngine;

public class GameManagerTutorial : GameManager
{
    [SerializeField]
    private GameObject spawn;

    public override void Die(DeathCause cause = DeathCause.DeathWall){
    NotificationUI.Instance.Notify("DEAD", Color.magenta);
    _playerController.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
    _playerController.transform.position = _startTransform.position;

        _playerController.GiveDash(PlayerController.MaxDashes);

        _deathWall.Moving = false;
        _deathWall.transform.position = spawn.transform.position;
    }

}
