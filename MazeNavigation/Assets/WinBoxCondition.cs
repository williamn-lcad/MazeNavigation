using UnityEngine;
using UnityEngine.SceneManagement;

public class WinBoxCondition : MonoBehaviour
{
    public float winDistance = 4f;
    public Transform player;

    private void Update()
    {
        float currentDistance = Vector3.Distance(transform.position, player.position);
        if (currentDistance <= winDistance)
        {
            Debug.Log("You win!");
        }
    }
}
