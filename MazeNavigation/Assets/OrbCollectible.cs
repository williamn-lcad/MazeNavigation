using UnityEngine;

public class OrbCollectible : MonoBehaviour
{
    public OrbScoreManager scoreManager;

    public float collectDistance = 1f;
    public Transform player;

    private void Update()
    {
        float currentDistance = Vector3.Distance(transform.position, player.position);
        if (currentDistance <= collectDistance )
        {
            scoreManager.AddScore();
            gameObject.SetActive(false);
        }     
    }
}
