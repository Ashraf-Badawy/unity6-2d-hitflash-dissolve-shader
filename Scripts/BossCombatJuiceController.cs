using System.Collections;
using UnityEngine;

namespace PixelForgeFX.CombatVFX
{
    public class BossCombatJuiceController : MonoBehaviour
    {
        [Header("Camera Shake")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float defaultShakeIntensity = 0.25f;
        [SerializeField] private float defaultShakeDuration = 0.18f;

        [Header("Hit Stop")]
        [SerializeField] private float defaultHitStopSeconds = 0.055f;

        private Vector3 _originPos;
        private Coroutine _shakeRoutine;

        private void Awake()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
            if (cameraTransform != null)
            {
                _originPos = cameraTransform.localPosition;
            }
        }

        public void TriggerImpactJuice(float intensity = -1f, float duration = -1f, float hitStop = -1f)
        {
            float sInt = intensity > 0f ? intensity : defaultShakeIntensity;
            float sDur = duration > 0f ? duration : defaultShakeDuration;
            float hSec = hitStop >= 0f ? hitStop : defaultHitStopSeconds;

            if (hSec > 0f) StartCoroutine(DoHitStop(hSec));
            if (cameraTransform != null)
            {
                if (_shakeRoutine != null) StopCoroutine(_shakeRoutine);
                _shakeRoutine = StartCoroutine(DoCameraShake(sInt, sDur));
            }
        }

        private IEnumerator DoHitStop(float seconds)
        {
            float prev = Time.timeScale;
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(seconds);
            Time.timeScale = prev > 0f ? prev : 1f;
        }

        private IEnumerator DoCameraShake(float intensity, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float damper = 1f - Mathf.Clamp01(elapsed / duration);
                Vector2 offset = Random.insideUnitCircle * (intensity * damper);
                cameraTransform.localPosition = _originPos + new Vector3(offset.x, offset.y, 0f);
                yield return null;
            }
            cameraTransform.localPosition = _originPos;
        }
    }
}
