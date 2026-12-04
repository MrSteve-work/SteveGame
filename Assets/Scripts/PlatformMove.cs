using UnityEngine;

public class PlatformMove : MonoBehaviour
{
    public Transform startPoint;
    public Transform finishPoint;
    public float speed = 3f;
    private Vector3 targetPos;

    private void Start()
    {
        transform.position = startPoint.position;
        targetPos = finishPoint.position;
    }
    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed*Time.deltaTime);

        if (transform.position == targetPos)
        {
            if (transform.position == finishPoint.position)
            {
                targetPos = startPoint.position;
            }
            else
            {
                targetPos = finishPoint.position;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        collision.transform.SetParent(transform);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        collision.transform.SetParent(null);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawLine(startPoint.position, finishPoint.position);
    }
}
