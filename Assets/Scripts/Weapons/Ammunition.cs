using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Ammunition : MonoBehaviour
{
    [SerializeField] private Collider _ownerCollider;
    [SerializeField] private int _attackLayer;
    [SerializeField] private int _healLayer;
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 50;

    private readonly Dictionary<Projectile, ObjectPool<Projectile>> _poolsByPrefab = new Dictionary<Projectile, ObjectPool<Projectile>>();
    private readonly Dictionary<Projectile, ObjectPool<Projectile>> _poolsByProjectile = new Dictionary<Projectile, ObjectPool<Projectile>>();

    private void OnDestroy()
    {
        foreach (ObjectPool<Projectile> pool in _poolsByPrefab.Values)
        {
            pool.Clear();
        }
    }

    public Projectile Take(Emotion emotion, Vector3 position, Quaternion rotation)
    {
        Projectile projectile = GetPool(emotion.Projectile).Get();

        projectile.transform.SetParent(null);
        projectile.transform.SetPositionAndRotation(position, rotation);
        LayerChanger.SetLayer(projectile.gameObject, emotion.IsHealing ? _healLayer : _attackLayer);
        projectile.gameObject.SetActive(true);
        IgnoreOwner(projectile);

        return projectile;
    }

    private ObjectPool<Projectile> GetPool(Projectile prefab)
    {
        if (_poolsByPrefab.TryGetValue(prefab, out ObjectPool<Projectile> pool))
        {
            return pool;
        }

        pool = new ObjectPool<Projectile>(
            createFunc: () => Create(prefab),
            actionOnRelease: Hide,
            actionOnDestroy: DestroyProjectile,
            collectionCheck: true,
            defaultCapacity: _defaultCapacity,
            maxSize: _maxSize);

        _poolsByPrefab.Add(prefab, pool);
        return pool;
    }

    private Projectile Create(Projectile prefab)
    {
        Projectile projectile = Instantiate(prefab, transform);

        projectile.gameObject.SetActive(false);
        projectile.Expired += Return;
        _poolsByProjectile.Add(projectile, _poolsByPrefab[prefab]);

        return projectile;
    }

    private void IgnoreOwner(Projectile projectile)
    {
        if (_ownerCollider == null)
        {
            return;
        }

        foreach (Collider projectileCollider in projectile.GetComponentsInChildren<Collider>(true))
        {
            Physics.IgnoreCollision(projectileCollider, _ownerCollider);
        }
    }

    private void Return(Projectile projectile)
    {
        if (this == null)
        {
            DestroyProjectile(projectile);
            return;
        }

        _poolsByProjectile[projectile].Release(projectile);
    }

    private void Hide(Projectile projectile)
    {
        projectile.gameObject.SetActive(false);
        projectile.transform.SetParent(transform);
    }

    private void DestroyProjectile(Projectile projectile)
    {
        if (projectile == null)
        {
            return;
        }

        projectile.Expired -= Return;
        _poolsByProjectile.Remove(projectile);
        Destroy(projectile.gameObject);
    }
}
