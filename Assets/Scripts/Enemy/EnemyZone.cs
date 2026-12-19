using UnityEngine;

public class EnemyZone : MonoBehaviour
{
    public static EnemyZone instance;
    public bool TriggerZone = false;

    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            TriggerZone = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        TriggerZone = false;
    }
}

