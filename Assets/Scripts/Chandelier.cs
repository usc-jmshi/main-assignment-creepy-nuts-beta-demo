using UnityEngine;

public class Chandelier : MonoBehaviour
{
  private void Update()
  {
      transform.position = new Vector3(
        transform.position.x, transform.position.y, PlayerController.Instance.transform.position.z);
  }
}
