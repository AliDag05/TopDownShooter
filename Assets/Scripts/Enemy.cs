using System;
using UnityEngine;
using UnityEngine.Pool;

public class Enemy : MonoBehaviour
{
    [SerializeField] private GameObject _enemySoulPrefab;
    [SerializeField] private float _speed = 5.0f;
    [SerializeField] private float _health = 3;
    [SerializeField] private float _attackCooldown = 1.0f;

    private IObjectPool<Enemy> _pool;

    public event Action<Enemy> OnDeath;

    private Rigidbody2D _rb;
    private Transform _playerTransform;
    private DamageFlash _damageFlash;

    private float _nextAttackTime;
    private float _currentHealth;
    private bool _isReleased;
    Vector2 lookDir;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _damageFlash = GetComponent<DamageFlash>();
    }

    public void Init(Transform playerTransform)
    {
        _playerTransform = playerTransform;
        _currentHealth = _health;
        _isReleased = false;
        _damageFlash?.ResetColor();
    }

    public void SetPool(IObjectPool<Enemy> pool)
    {
        _pool = pool;
    }

    private void FixedUpdate()
    {
        if (_playerTransform != null)
        {
            lookDir = (_playerTransform.position - transform.position).normalized;
            _rb.linearVelocity = lookDir * _speed;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

        if (playerHealth != null) 
        {
            if (Time.time >= _nextAttackTime)
            {
                playerHealth.TakeDamage(1);
                _nextAttackTime = Time.time + _attackCooldown;
            }
             
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (_isReleased || _currentHealth <= 0) return;

        _damageFlash?.Flash();

        _currentHealth -= damageAmount;
        
        if (_currentHealth <= 0) 
        {
            GameObject soulObj = Instantiate(_enemySoulPrefab, transform.position, Quaternion.identity);
            Soul soul = soulObj.GetComponent<Soul>();

            if (soul != null)
            {
                soul.Init(_playerTransform);
            }

            OnDeath?.Invoke(this);

            ReleaseToPool();
        }
    }

    private void ReleaseToPool()
    {
        if (_isReleased) return;
        _isReleased = true;
        _pool?.Release(this);
    }
}
