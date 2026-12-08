using UnityEngine;
using UnityEngine.InputSystem;

public class HeroShooter : MonoBehaviour
{
    private const float ScreenWidth = 1920f;
    private const float ScreenHeight = 1080f;

    [Header("Герой")]
    [SerializeField] private float heroSpeed = 300f;
    [SerializeField] private float heroRadius = 20f;

    [Header("Пули")]
    [SerializeField] private float bulletSpeed = 500f;
    [SerializeField] private float bulletRadius = 5f;
    [SerializeField] private float bulletLifeTime = 2f;

    private Camera mainCamera;
    private GameObject hero;

    private void Start()
    {
        mainCamera = Camera.main;

        SetupCamera();
        CreateHero();
    }

    private void Update()
    {
        MoveHero();

        if (Mouse.current != null &&
            Mouse.current.middleButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    private void SetupCamera()
    {
        if (mainCamera == null)
            return;

        mainCamera.transform.position =
            new Vector3(ScreenWidth / 2f, ScreenHeight / 2f, -10f);

        mainCamera.orthographic = true;
        mainCamera.orthographicSize = ScreenHeight / 2f;
        mainCamera.backgroundColor = Color.white;
    }

    private void CreateHero()
    {
        hero = new GameObject("Hero");

        SpriteRenderer spriteRenderer =
            hero.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = CreateCircleSprite(
            heroRadius,
            Color.blue
        );

        hero.transform.position = new Vector3(
            ScreenWidth / 2f,
            ScreenHeight / 2f,
            0f
        );

        spriteRenderer.sortingOrder = 1;
    }

    private void MoveHero()
    {
        if (Keyboard.current == null || hero == null)
            return;

        Vector2 direction = Vector2.zero;

        if (Keyboard.current.leftArrowKey.isPressed ||
            Keyboard.current.aKey.isPressed)
        {
            direction.x -= 1f;
        }

        if (Keyboard.current.rightArrowKey.isPressed ||
            Keyboard.current.dKey.isPressed)
        {
            direction.x += 1f;
        }

        if (Keyboard.current.upArrowKey.isPressed ||
            Keyboard.current.wKey.isPressed)
        {
            direction.y += 1f;
        }

        if (Keyboard.current.downArrowKey.isPressed ||
            Keyboard.current.sKey.isPressed)
        {
            direction.y -= 1f;
        }

        // Нормализация не позволяет двигаться быстрее по диагонали.
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        Vector3 position = hero.transform.position;

        position += new Vector3(
            direction.x,
            direction.y,
            0f
        ) * heroSpeed * Time.deltaTime;

        // Герой не выходит за пределы экрана.
        position.x = Mathf.Clamp(
            position.x,
            heroRadius,
            ScreenWidth - heroRadius
        );

        position.y = Mathf.Clamp(
            position.y,
            heroRadius,
            ScreenHeight - heroRadius
        );

        hero.transform.position = position;
    }

    private void Shoot()
    {
        if (Mouse.current == null || hero == null)
            return;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Vector3 worldMousePosition =
            mainCamera.ScreenToWorldPoint(
                new Vector3(
                    mousePosition.x,
                    mousePosition.y,
                    -mainCamera.transform.position.z
                )
            );

        Vector2 startPosition = hero.transform.position;

        Vector2 direction = new Vector2(
            worldMousePosition.x - startPosition.x,
            worldMousePosition.y - startPosition.y
        );

        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        GameObject bullet = new GameObject("Bullet");

        SpriteRenderer spriteRenderer =
            bullet.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = CreateCircleSprite(
            bulletRadius,
            Color.red
        );

        spriteRenderer.sortingOrder = 2;

        bullet.transform.position = new Vector3(
            startPosition.x,
            startPosition.y,
            -1f
        );

        BulletMovement bulletMovement =
            bullet.AddComponent<BulletMovement>();

        bulletMovement.Initialize(
            direction,
            bulletSpeed,
            bulletLifeTime
        );
    }

    private Sprite CreateCircleSprite(
        float radius,
        Color color
    )
    {
        int diameter = Mathf.RoundToInt(radius * 2f) + 1;

        Texture2D texture = new Texture2D(
            diameter,
            diameter,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        float center = radius;

        for (int x = 0; x < diameter; x++)
        {
            for (int y = 0; y < diameter; y++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    new Vector2(center, center)
                );

                if (distance <= radius)
                {
                    texture.SetPixel(x, y, color);
                }
                else
                {
                    texture.SetPixel(x, y, Color.clear);
                }
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, diameter, diameter),
            new Vector2(0.5f, 0.5f),
            1f
        );
    }
}