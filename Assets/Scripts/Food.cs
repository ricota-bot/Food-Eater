using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Food : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int foodValue;

    private bool isCollected = false;



    public void Collect()
    {
        if (isCollected) return; // evita coletar duas vezes
        isCollected = true;

        Destroy(gameObject);

        GameManager.Instance.AddScore(foodValue);
    }
}
