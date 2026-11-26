using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] public float _maxHealth = 100.0f;
    public float _health = 0.0f;
    [HideInInspector] private bool _isDead = false;

    [HideInInspector] public UnityEvent _onDamage = new UnityEvent();
    [HideInInspector] public UnityEvent _onDeath = new UnityEvent();

    void Start() {
        _health = _maxHealth; // TODO(0x): not optimal for save+load :p
    }

    void Update() { }

    public void ApplyDamage(ref HealthComponent o, float damage) {
        if (IsDead()) return;

        o.TakeDamage(damage);
    }

    public void TakeDamage(float damageAmount) {
        if (IsDead()) return;

        _health -= damageAmount;
        _onDamage.Invoke();
        if (_health <= 0)
        {
            _health = 0;
            _isDead = true;
            _onDeath.Invoke();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)] private bool IsDead() { return _isDead; }
}
