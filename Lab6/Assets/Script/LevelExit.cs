using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextLevel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.LoadLevel(nextLevel);
        }
    }
}
