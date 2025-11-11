using UnityEngine;

public class FogRechargeCollector : MonoBehaviour, Collectible
{
  public float rechargeAmount = 20;
    public void AfterCollect()
    {
    }

    public void OnChange()
    {
    }

    public void OnCollect()
    {
        CollectibleManager.Instance.health += rechargeAmount;
        if (CollectibleManager.Instance.health > CollectibleManager.Instance.maxHP)
    {
      CollectibleManager.Instance.health = CollectibleManager.Instance.maxHP;
    }

    PlayerController.Instance.GiveDash(1);
    }

    public void OnEffect()
    {
    }

    public void OnSpawn()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }
}
