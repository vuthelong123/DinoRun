using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Object Pool cho một loại chướng ngại vật / quái cụ thể.
/// Khởi tạo trước (prewarm) và tái sử dụng object để không Instantiate/Destroy liên tục.
/// </summary>
public class ObstaclePool
{
    private readonly Hazard prefab;
    private readonly Transform container;
    private readonly Queue<Hazard> available = new Queue<Hazard>();
    private readonly List<Hazard> active = new List<Hazard>();

    public Hazard Prefab => prefab;
    public int TotalCreated { get; private set; }
    public int TotalSpawned { get; private set; }
    public int TotalReused { get; private set; }
    public int AvailableCount => available.Count;
    public int ActiveCount => active.Count;

    public ObstaclePool(Hazard prefab, Transform container, int initialSize)
    {
        this.prefab = prefab;
        this.container = container;
        Prewarm(initialSize);
    }

    public void Prewarm(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Hazard instance = CreateInstance();
            available.Enqueue(instance);
        }
    }

    public Hazard Get(Vector3 position, float baseSpeed)
    {
        Hazard instance;
        if (available.Count > 0)
        {
            instance = available.Dequeue();
            TotalReused++;
        }
        else
        {
            instance = CreateInstance();
        }

        TotalSpawned++;
        instance.gameObject.SetActive(true);
        instance.OnSpawnFromPool(this, baseSpeed, position);
        active.Add(instance);
        return instance;
    }

    public void Return(Hazard instance)
    {
        if (instance == null || !active.Remove(instance))
        {
            return;
        }

        instance.SetMoving(false);
        instance.gameObject.SetActive(false);
        available.Enqueue(instance);
    }

    public void SetAllBaseSpeed(float baseSpeed)
    {
        for (int i = 0; i < active.Count; i++)
        {
            if (active[i] != null)
            {
                active[i].SetBaseSpeed(baseSpeed);
            }
        }
    }

    public void SetAllMoving(bool moving)
    {
        for (int i = 0; i < active.Count; i++)
        {
            if (active[i] != null)
            {
                active[i].SetMoving(moving);
            }
        }
    }

    public void ReturnAllActive()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            Hazard instance = active[i];
            active.RemoveAt(i);
            if (instance != null)
            {
                instance.SetMoving(false);
                instance.gameObject.SetActive(false);
                available.Enqueue(instance);
            }
        }
    }

    private Hazard CreateInstance()
    {
        Hazard instance = Object.Instantiate(prefab, container);
        instance.name = $"{prefab.name}_{TotalCreated}";
        instance.gameObject.SetActive(false);
        TotalCreated++;
        return instance;
    }
}
