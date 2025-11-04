using UnityEngine;

public class EnemyCollectible : MonoBehaviour, Collectible
{
    public float pushDistance = 10;
    public float detectableDistance = 10;
    public void AfterCollect()
    {
    }

    public void OnChange()
    {
    }

    public void OnCollect()
    {
        CollectibleManager.Instance.player.transform.position -= Vector3.forward * 10;
    }

    public void OnEffect()
    {
    }

    public void OnSpawn()
    {
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(this.transform.position, CollectibleManager.Instance.player.transform.position) <= detectableDistance)
        {
            GetComponent<MeshRenderer>().material.color = Color.black;
        }
        else
        {
            GetComponent<MeshRenderer>().material.color = Color.white;
        }
    }
}
