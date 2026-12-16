using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour

    {
        [Header("Referencias")]
        [SerializeField] private Health targetHealth;
        [SerializeField] private Image fillImage;

        [Header("Opciones")]
        [SerializeField] private bool autoFindPlayerHealth = false;
        [SerializeField] private bool hideWhenFull = false;
        [SerializeField] private bool billboardToCamera = false; // Útil en World Space

        private Transform camTransform;

        private void Awake()
        {
            if (autoFindPlayerHealth && targetHealth == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    targetHealth = player.GetComponent<Health>();
                }
            }

            if (Camera.main != null)
            {
                camTransform = Camera.main.transform;
            }
        }

        private void OnEnable()
        {
            if (targetHealth != null)
            {
                targetHealth.OnHealthChanged += HandleHealthChanged;
                HandleHealthChanged(targetHealth.CurrentHealth, targetHealth.MaxHealth);
            }
        }

        private void OnDisable()
        {
            if (targetHealth != null)
            {
                targetHealth.OnHealthChanged -= HandleHealthChanged;
            }
        }

        private void LateUpdate()
        {
            if (billboardToCamera && camTransform != null)
            {
                transform.forward = camTransform.forward;
            }
        }

        private void HandleHealthChanged(float current, float max)
        {
            if (fillImage == null) return;

            float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            fillImage.fillAmount = ratio;

            if (hideWhenFull)
            {
                gameObject.SetActive(current < max && current > 0f);
            }
        }
    }
