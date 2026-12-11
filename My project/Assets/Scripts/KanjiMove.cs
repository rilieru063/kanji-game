using UnityEngine;

public class KanjiMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Vector3 moveDirection;

    [Header("äøéöÇÃå¯â ")]
    [SerializeField] private KanjiEffectData effectData;

    public void SetDirection(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }

    void Update()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime;

        // âÊñ äOÇ…èoÇΩÇÁçÌèú
        Vector3 screenPos = Camera.main.WorldToViewportPoint(transform.position);

        if (screenPos.x < -0.1f || screenPos.x > 1.1f ||
            screenPos.y < -0.1f || screenPos.y > 1.1f)
        {
            Destroy(gameObject);
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        if (CompareTag("Effect"))
        {
            PlayerHealth playerHealth =
                collision.gameObject.GetComponent<PlayerHealth>();

            if (playerHealth == null || effectData == null)
                return;

            switch (effectData.effectType)
            {
                case KanjiEffectType.Heal:
                    playerHealth.Heal(effectData.effectAmount);
                    break;

                case KanjiEffectType.Damage:
                    playerHealth.TakeDamage(effectData.effectAmount);
                    break;
            }

            Destroy(gameObject);
        }
        else if (CompareTag("Obstacle"))
        {
            // è¡Ç≥Ç∏Ç…écÇ∑
        }
    }

}
