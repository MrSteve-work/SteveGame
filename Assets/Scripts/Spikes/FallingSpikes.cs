using UnityEngine;

public class FallingSpikes : MonoBehaviour
{
    public GameObject foolSpikes;
    public float fallGravity = 2f;
    public float DestroySpikes = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            foolSpikes.GetComponent<Rigidbody2D>().gravityScale = fallGravity;
            Destroy(foolSpikes.gameObject, DestroySpikes);
        }
    }
}
