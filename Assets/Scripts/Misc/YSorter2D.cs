using UnityEngine;


[RequireComponent(typeof(SpriteRenderer))]
public class YSorter2D : MonoBehaviour
{
    [SerializeField] float multiplier = 100f;
    [SerializeField] int bias = 0;

    SpriteRenderer sr;

    void Awake() => sr = GetComponent<SpriteRenderer>();

    void LateUpdate()
    {
        if (sr == null) return;
        int order = Mathf.RoundToInt(-transform.position.y * multiplier) + bias;
        sr.sortingOrder = Mathf.Clamp(order, -23767, 32767);
    }
} 
