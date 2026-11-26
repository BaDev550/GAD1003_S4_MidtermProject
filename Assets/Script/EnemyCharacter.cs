using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyCharacter : MonoBehaviour // TODO(0x): def needs a OOP aproach...
{
    [HideInInspector] public HealthComponent _healthComponent;
    [HideInInspector] public Animator _animator = null;

    public Slider _hpSlider;
    public TMP_Text _hpText;

    void Start()
    {
        _healthComponent = GetComponent<HealthComponent>(); // TODO(0x): general Character class as base enemy/char inherits
        if (_healthComponent == null) {
            Console.WriteLine("Failed to find 'HealthComponent' in enemy!");
            return;
        }

        _animator = GetComponent<Animator>();
        if (_animator == null) {
            Console.WriteLine("Failed to find 'Animator' in enemy!");
            return;
        }

        _healthComponent._onDamage.AddListener(OnDamage);
        _healthComponent._onDeath.AddListener(OnDeath);
    }

    void Update() { }

    public void OnDeath() {
        UpdateUIElements();
        _animator.Play("EnemyDeath");
        _hpSlider.gameObject.SetActive(false);
        _hpText.gameObject.SetActive(false);

        {
            GameState gameState = FindFirstObjectByType<GameState>();
            if (gameState != null)
            {
                gameState.Win();
            }else {
                Debug.Log("Failed to find GameState!!!!!!!!");
                return;
            }
        }
    }

    public void OnDamage()
    {
        UpdateUIElements();
        _animator.Play("EnemyHurt");
    }

    void UpdateUIElements()
    {
        string hpStr = _healthComponent._health.ToString();
        _hpSlider.value = _healthComponent._health / _healthComponent._maxHealth;
        _hpText.SetText(hpStr);
    }

    public void ReturnIdle() // TODO(0x): worst way possible
    {
        _animator.Play("EnemyIdle");
    }
}
