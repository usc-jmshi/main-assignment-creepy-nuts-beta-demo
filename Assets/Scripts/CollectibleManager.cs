using System.Collections.Generic;
using UnityEngine;

public class CollectibleManager : MonoBehaviour
{
    public static CollectibleManager Instance { get; private set; }
    public List<CollectibleEffector> effectors;
    public List<GameObject> cObjects;

    public float maxHP = 100;
    public float health;

    [Range(0,1)]
    public float spawnChance = 0.5f;
    public GameObject player;

    public List<GameObject> instantObj;

    void Init()
    {
        health = maxHP;

        for(int i = 0; i < instantObj.Count; i++)
        {
            GameObject existOne = instantObj[0];
            instantObj.RemoveAt(0);
            Destroy(existOne);
        }
    }

    private void Awake()
    {
        Instance = this;
        Init();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        foreach(var effector in effectors)
        {
            effector.OnEffect();
        }
    }

    public void CreateCollectible(int index, Vector3 position, Quaternion rotation)
    {
        if(index < cObjects.Count)
        {
            var obj = Instantiate(cObjects[index], position, rotation);
            obj.GetComponent<Collectible>().OnSpawn();
            instantObj.Add(obj);
        }
            
    }

    public void CreateCollectible(int index, Vector3 position)
    {
        CreateCollectible(index, position, Quaternion.identity);
    }

    public void Reset()
    {
        Init();
    }
}
