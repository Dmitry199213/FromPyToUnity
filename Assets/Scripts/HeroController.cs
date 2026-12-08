using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer))]
public class HeroController : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    private Camera gameCamera;
    private SpriteRenderer heroSprite;

    private void Start()
    {
        gameCamera = Camera.main;
        heroSprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        var keys = Keyboard.current;
        if (keys == null || gameCamera == null)
            return;

        Vector2 direction = Vector2.zero;

        if (keys.leftArrowKey.isPressed || keys.aKey.isPressed)
            direction.x -= 1;
        if (keys.rightArrowKey.isPressed || keys.dKey.isPressed)
            direction.x += 1;
        if (keys.upArrowKey.isPressed || keys.wKey.isPressed)
            direction.y += 1;
        if (keys.downArrowKey.isPressed || keys.sKey.isPressed)
            direction.y -= 1;

        // По диагонали скорость такая же, как по прямой.
        Vector2 movement = direction.normalized * speed * Time.deltaTime;
        Vector3 position = transform.position;
        position.x += movement.x;
        position.y += movement.y;

        // Границы ортографической камеры в единицах мира.
        float halfHeight = gameCamera.orthographicSize;
        float halfWidth = halfHeight * gameCamera.aspect;
        Vector3 center = gameCamera.transform.position;

        // Учитываем размер спрайта, чтобы круг не обрезался краем кадра.
        Vector3 margin = heroSprite.bounds.extents;
        position.x = Mathf.Clamp(position.x,
            center.x - halfWidth + margin.x,
            center.x + halfWidth - margin.x);
        position.y = Mathf.Clamp(position.y,
            center.y - halfHeight + margin.y,
            center.y + halfHeight - margin.y);

        transform.position = position;
    }
}
