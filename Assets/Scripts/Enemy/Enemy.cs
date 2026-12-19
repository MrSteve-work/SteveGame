using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform startPoint;
    public Transform finishPoint;
    public float damage;
    public float speed = 2f;
    private Vector3 targetPos;
    public float DamageRate = 0.3f;
    private float nextDamageTime = 0f;
    private GameObject Player;

    private void Start()
    {
        Player = GameObject.FindWithTag("Player");
        transform.position = startPoint.position;
        targetPos = finishPoint.position;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && Time.time >= nextDamageTime)
        {
            collision.GetComponent<Health>().TakeDamage(damage);
            nextDamageTime = Time.time + DamageRate;
        }
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (transform.position == targetPos)
        {
            if (transform.position.x > finishPoint.position.x || transform.position == finishPoint.position)
            {
                targetPos = startPoint.position;
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            if (transform.position.x < finishPoint.position.x || transform.position == startPoint.position)
            {
                targetPos = finishPoint.position;
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }

        if (EnemyZone.instance != null)
        {
            if (EnemyZone.instance.TriggerZone == true)
            {
                targetPos = Player.transform.position;
                if (Player.transform.position.x > transform.position.x)
                {
                    transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
                else
                {
                    transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
            }
            else
            {
                if (transform.localScale.x > 0)
                {
                    targetPos = startPoint.position;
                }
                else
                {
                    targetPos = finishPoint.position;
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawLine(startPoint.position, finishPoint.position);
    }
}