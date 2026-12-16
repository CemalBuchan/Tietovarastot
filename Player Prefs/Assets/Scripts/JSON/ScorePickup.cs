using UnityEngine;

public class ScorePickup : MonoBehaviour
{
    [SerializeField] private int points = 10;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.AddScore(points);
            Destroy(gameObject);
        }
    }
}
