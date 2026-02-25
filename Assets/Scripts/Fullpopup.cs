using UnityEngine;

public class FullPopupDestroy : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.6f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
}