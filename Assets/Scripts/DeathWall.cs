using UnityEngine;

public class DeathWall : MonoBehaviour
{
    public bool Moving;

    [SerializeField] private float _speed;
    [SerializeField] private float maxSpeed = 6f;            // highest allowed speed
    [SerializeField] public float speedIncreaseRate = 0.02f;
    [SerializeField] public float startSpeed = 2.5f;

    private void Awake()
    {
        _speed = startSpeed;
    }

    private void Update()
    {
        if (Moving)
        {
            // Move the wall forward
            transform.position += _speed * Time.deltaTime * Vector3.forward;

            // Gradually increase speed over time
            if (_speed < maxSpeed)
            {
                _speed += speedIncreaseRate * Time.deltaTime;
            }
        }
    }

    public void Reset()
    {
        Moving = false;

        // Reset speed to starting value (important!!!)
        _speed = startSpeed;

        transform.position = 25 * Vector3.back;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!Moving) return;

        if (collision.gameObject.TryGetComponent(out PlayerController playerController))
        {
            GameManager.Instance.Die(DeathCause.DeathWall);
        }
    }
}