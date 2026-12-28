
using UnityEngine;
using TMPro;
using System.Collections;

public class DamagePopup : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float duration = 0.7f;

    private TMP_Text damageText;
    private Color originalColor;

    void Awake()
    {
        damageText = GetComponent<TMP_Text>();

        if (damageText != null)
        {
            originalColor = damageText.color;
            damageText.color = Color.yellow;
        }
        // หันข้อความเข้าหากล้อง 2D
        transform.rotation = Quaternion.Euler(0, 0, 0);
        // ให้อยู่ด้านหน้าภาพในเกม 2D
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        if (meshRenderer != null)
        {
            meshRenderer.sortingLayerName = "Default";
            meshRenderer.sortingOrder = 100;
        }
    }

    public void Setup(int damage)
    {
        if (damageText == null)
        {
            Debug.LogError("DamagePopup: TMP_Text not found!");
            return;
        }

        damageText.text = damage.ToString();
        StartCoroutine(AnimatePopup());
    }

    IEnumerator AnimatePopup()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            transform.position +=
                Vector3.up * moveSpeed * Time.deltaTime;

            Color color = originalColor;
            color.a = 1f - t;
            damageText.color = color;

            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}
