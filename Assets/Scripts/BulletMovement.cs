using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private float lifeTime;

    public void Initialize(
        Vector2 newDirection,
        float newSpeed,
        float newLifeTime
    )
    {
        direction = newDirection;
        speed = newSpeed;
        lifeTime = newLifeTime;
    }

    private void Update()
    {
        transform.position +=
            (Vector3)(direction * speed * Time.deltaTime);

        lifeTime -= Time.deltaTime;

        if (lifeTime <= 0f)
        {
            Destroy(gameObject);
        }
    }
}