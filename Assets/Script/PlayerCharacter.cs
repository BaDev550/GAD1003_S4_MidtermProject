using System;
using System.Collections;
using UnityEngine;
using System.Runtime.CompilerServices;
using System.Diagnostics.CodeAnalysis;
using UnityEngine.VFX;

enum PlayerState : UInt16
{
    Idle = 0,
    Stuned,
    Attacking
}

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private float _baseAttackDamage = 10.0f;
    [SerializeField] private float _critAttackDamage = 20.0f;
    [SerializeField] public EnemyCharacter _attackTarget = null;
    [HideInInspector] public HealthComponent _healthComponent;
    [HideInInspector] public Animator _animator = null;

    PlayerState _state = PlayerState.Idle;

    void Start()
    {
        _healthComponent = GetComponent<HealthComponent>();
        if (_healthComponent == null) {
            Console.WriteLine("Failed to find 'HealthComponent' in player!");
            return;
        }

        _animator = GetComponent<Animator>();
        if (_animator == null) {
            Console.WriteLine("Failed to find 'Animator' in player!");
            return;
        }
    }

    void Update() { }

    public void BaseAttack()
    {
        if (IsAttacking()) return;

        _state = PlayerState.Attacking;
        _animator.Play("PlayerBaseAttack");
    }

    public void CritAttack()
    {
        if (IsAttacking()) return;

        _state = PlayerState.Attacking;
        _animator.Play("PlayerCritAttack");
    }

    public void ApplyBaseDamageToTarget() { _healthComponent.ApplyDamage(ref _attackTarget._healthComponent, _baseAttackDamage); }
    public void ApplyCritDamageToTarget() { _healthComponent.ApplyDamage(ref _attackTarget._healthComponent, _critAttackDamage); }

    public void ReturnIdle() // TODO(0x): worst way possible
    {
        _animator.Play("PlayerIdle");
        _state = PlayerState.Idle;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)] private bool IsAttacking() { return (_state.Equals(PlayerState.Attacking)); }
}
