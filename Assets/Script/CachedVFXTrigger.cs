using UnityEngine;

public class CachedVFXTrigger : MonoBehaviour
{
    [SerializeField] public ParticleSystem _particalEffectPrefab;
    [SerializeField] public GameObject _particalEffectSpawnLoc;
    private ParticleSystem _particalEffectCached;

    void TriggerEffect()
    {
        if (_particalEffectPrefab == null || _particalEffectSpawnLoc == null)
        {
            return;
        }

        if (_particalEffectCached != null)
        {
            _particalEffectCached.gameObject.SetActive(true);
            _particalEffectCached.transform.SetPositionAndRotation(
                _particalEffectSpawnLoc.transform.position,
                _particalEffectSpawnLoc.transform.rotation
                );
        }
        else
        {
            _particalEffectCached = Instantiate(
                _particalEffectPrefab,
                _particalEffectSpawnLoc.transform.position,
                _particalEffectSpawnLoc.transform.rotation
                );
        }
        _particalEffectCached.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        _particalEffectCached.Play();
    }

    void DisableEffect()
    {
        if (_particalEffectCached == null) return;

        _particalEffectCached.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        _particalEffectCached.gameObject.SetActive(false);
    }
}
