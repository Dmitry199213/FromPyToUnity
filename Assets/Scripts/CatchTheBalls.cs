using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CatchTheBalls : MonoBehaviour
{
    private const float ScreenWidth = 800f;
    private const float ScreenHeight = 600f;

    [Header("Игрок")]
    [SerializeField] private float playerSpeed = 300f;
    [SerializeField] private float playerRadius = 20f;

    [Header("Игра")]
    [SerializeField] private int gameDuration = 30;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private int startingBalls = 5;

    [Header("Текст интерфейса")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text gameOverText;

    private GameObject player;
    private readonly List<Ball> balls = new();

    private int score;
    private float gameTime;
    private float spawnTimer;

    private bool gameOver;

    private class Ball
    {
        public GameObject gameObject;
        public Vector2 position;
        public Vector2 velocity;
        public float radius;
    }

    private void Start()
    {
        SetupCamera();
        CreatePlayer();

        score = 0;
        gameTime = gameDuration;
        spawnTimer = spawnInterval;

        for (int i = 0; i < startingBalls; i++)
        {
            SpawnBall();
        }

        UpdateInterface();

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (gameOver)
        {
            return;
        }

        float deltaTime = Time.deltaTime;

        MovePlayer(deltaTime);
        MoveBalls(deltaTime);
        CheckCollisions();

        spawnTimer -= deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnBall();
            spawnTimer = spawnInterval;
        }

        gameTime -= deltaTime;

        if (gameTime <= 0f)
        {
            gameTime = 0f;
            EndGame();
        }

        UpdateInterface();
    }

    private void SetupCamera()
    {
        Camera camera = Camera.main;

        if (camera == null)
        {
            return;
        }

        camera.orthographic = true;
        camera.orthographicSize = ScreenHeight / 2f;
        camera.transform.position = new Vector3(
            ScreenWidth / 2f,
            ScreenHeight / 2f,
            -10f
        );
        camera.backgroundColor = Color.white;
    }

    private void CreatePlayer()
    {
        player = new GameObject("Player");

        SpriteRenderer spriteRenderer =
            player.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = CreateCircleSprite(
            playerRadius,
            Color.blue
        );

        spriteRenderer.sortingOrder = 1;

        player.transform.position = new Vector3(
            ScreenWidth / 2f,
            ScreenHeight / 2f,
            0f
        );
    }

    private void MovePlayer(float deltaTime)
    {
        if (Keyboard.current == null)
        {
            return;
        }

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

        // Чтобы по диагонали игрок не двигался быстрее.
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        Vector3 position = player.transform.position;

        position += new Vector3(
            direction.x,
            direction.y,
            0f
        ) * playerSpeed * deltaTime;

        position.x = Mathf.Clamp(
            position.x,
            playerRadius,
            ScreenWidth - playerRadius
        );

        position.y = Mathf.Clamp(
            position.y,
            playerRadius,
            ScreenHeight - playerRadius
        );

        player.transform.position = position;
    }

    private void SpawnBall()
    {
        float radius = Random.Range(10f, 30f);

        Vector2 position = new Vector2(
            Random.Range(radius, ScreenWidth - radius),
            Random.Range(radius, ScreenHeight - radius)
        );

        Vector2 velocity = Random.insideUnitCircle.normalized *
                           Random.Range(100f, 200f);

        // На случай, если Random.insideUnitCircle вернул почти нулевой вектор.
        if (velocity.sqrMagnitude < 0.01f)
        {
            velocity = Vector2.right * 100f;
        }

        Color color = Random.ColorHSV(
            0f, 1f,
            0.7f, 1f,
            0.8f, 1f
        );

        GameObject ballObject = new GameObject("Ball");

        SpriteRenderer spriteRenderer =
            ballObject.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = CreateCircleSprite(radius, color);
        spriteRenderer.sortingOrder = 1;

        ballObject.transform.position = new Vector3(
            position.x,
            position.y,
            0f
        );

        Ball ball = new Ball
        {
            gameObject = ballObject,
            position = position,
            velocity = velocity,
            radius = radius
        };

        balls.Add(ball);
    }

    private void MoveBalls(float deltaTime)
    {
        foreach (Ball ball in balls)
        {
            ball.position += ball.velocity * deltaTime;

            if (ball.position.x < ball.radius)
            {
                ball.position.x = ball.radius;
                ball.velocity.x *= -1f;
            }

            if (ball.position.x > ScreenWidth - ball.radius)
            {
                ball.position.x = ScreenWidth - ball.radius;
                ball.velocity.x *= -1f;
            }

            if (ball.position.y < ball.radius)
            {
                ball.position.y = ball.radius;
                ball.velocity.y *= -1f;
            }

            if (ball.position.y > ScreenHeight - ball.radius)
            {
                ball.position.y = ScreenHeight - ball.radius;
                ball.velocity.y *= -1f;
            }

            ball.gameObject.transform.position = new Vector3(
                ball.position.x,
                ball.position.y,
                0f
            );
        }
    }

    private void CheckCollisions()
    {
        Vector2 playerPosition = player.transform.position;

        for (int i = balls.Count - 1; i >= 0; i--)
        {
            Ball ball = balls[i];

            float distance = Vector2.Distance(
                playerPosition,
                ball.position
            );

            float collisionDistance =
                playerRadius + ball.radius;

            if (distance <= collisionDistance)
            {
                score++;

                Destroy(ball.gameObject);
                balls.RemoveAt(i);
            }
        }
    }

    private void UpdateInterface()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Счёт: {score}";
        }

        if (timeText != null)
        {
            timeText.text = $"Время: {Mathf.CeilToInt(gameTime)}";
        }
    }

    private void EndGame()
    {
        gameOver = true;

        if (gameOverText != null)
        {
            gameOverText.text = $"Игра окончена!\nСчёт: {score}";
            gameOverText.gameObject.SetActive(true);
        }

        Debug.Log($"Игра окончена! Счёт: {score}");
    }

    private Sprite CreateCircleSprite(
        float radius,
        Color color
    )
    {
        int diameter = Mathf.CeilToInt(radius * 2f) + 1;

        Texture2D texture = new Texture2D(
            diameter,
            diameter,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        Vector2 center = new Vector2(
            diameter / 2f,
            diameter / 2f
        );

        for (int x = 0; x < diameter; x++)
        {
            for (int y = 0; y < diameter; y++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    center
                );

                texture.SetPixel(
                    x,
                    y,
                    distance <= radius ? color : Color.clear
                );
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