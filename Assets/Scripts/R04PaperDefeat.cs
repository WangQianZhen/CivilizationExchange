using UnityEngine;

namespace CivilizationExchange
{
    // Detached visual only: no colliders, damage or enemy AI.
    public sealed class R04PaperDefeat : MonoBehaviour
    {
        private Quaternion initialRotation;
        private Vector3 initialScale;
        private float elapsed;
        private float duration = .55f;
        public void Begin(bool boss = false)
        {
            duration = boss ? 1.15f : .55f;
            initialRotation = transform.rotation;
            initialScale = transform.localScale;
        }
        private void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsed/duration);
            transform.rotation = initialRotation * Quaternion.Euler(92f*Mathf.SmoothStep(0,1,p),0,22f*p);
            transform.localScale = initialScale * Mathf.Lerp(1f,.05f,Mathf.Clamp01((p-.55f)/.45f));
            if (p >= 1f) Destroy(gameObject);
        }
    }
}
