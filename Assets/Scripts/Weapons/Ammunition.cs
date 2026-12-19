using UnityEngine;
using UnityEngine.Pool;

public class Ammunition : MonoBehaviour
{
    [SerializeField] private Projectile _prefab;
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 50;

    private ObjectPool<Projectile> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Projectile>(
            createFunc: Create,
            actionOnRelease: Hide,
            actionOnDestroy: DestroyProjectile,
            collectionCheck: true,
            defaultCapacity: _defaultCapacity,
            maxSize: _maxSize);
    }

    private void OnDestroy()
    {
        _pool.Clear();
    }

    public Projectile Take(Vector3 position, Quaternion rotation)
    {
        Projectile projectile = _pool.Get();

        projectile.transform.SetParent(null);
        projectile.transform.SetPositionAndRotation(position, rotation);
        projectile.gameObject.SetActive(true);

        return projectile;
    }

    private Projectile Create()
    {
        Projectile projectile = Instantiate(_prefab);

        projectile.gameObject.SetActive(false);
        projectile.Expired += Return;

        return projectile;
    }

    private void Return(Projectile projectile)
    {
        if (this == null)
        {
            DestroyProjectile(projectile);
            return;
        }

        _pool.Release(projectile);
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
        Destroy(projectile.gameObject);
    }

}
