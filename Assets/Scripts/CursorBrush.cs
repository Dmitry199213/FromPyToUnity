using UnityEngine;
using UnityEngine.InputSystem;

public class CursorBrush : MonoBehaviour
{
    private const int CanvasWidth = 300;
    private const int CanvasHeight = 200;

    [SerializeField] private int brushSize = 10;
    [SerializeField] private Color brushColor = Color.red;

    private Texture2D canvasTexture;
    private Camera mainCamera;
    private LineRenderer brushCursor;

    private void Start()
    {
        mainCamera = Camera.main;

        CreateCanvas();
        CreateBrushCursor();

        // Начальная позиция кисти — центр холста.
        MoveBrushCursor(new Vector3(
            CanvasWidth / 2f,
            CanvasHeight / 2f,
            0f
        ));
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        Vector3 mousePosition = GetMouseWorldPosition();

        // Перемещаем контур кисти за мышью.
        MoveBrushCursor(mousePosition);

        // Правая кнопка очищает холст.
        if (mouse.rightButton.wasPressedThisFrame)
        {
            ClearCanvas();
        }

        // Левая кнопка рисует.
        if (mouse.leftButton.isPressed && IsInsideCanvas(mousePosition))
        {
            DrawCircle(
                Mathf.RoundToInt(mousePosition.x),
                Mathf.RoundToInt(mousePosition.y)
            );
        }
    }

    private void CreateCanvas()
    {
        canvasTexture = new Texture2D(
            CanvasWidth,
            CanvasHeight,
            TextureFormat.RGBA32,
            false
        );

        canvasTexture.filterMode = FilterMode.Point;
        canvasTexture.wrapMode = TextureWrapMode.Clamp;

        ClearCanvas();

        GameObject canvasObject = new GameObject("Drawing Canvas");
        SpriteRenderer spriteRenderer =
            canvasObject.AddComponent<SpriteRenderer>();

        spriteRenderer.sprite = Sprite.Create(
            canvasTexture,
            new Rect(0, 0, CanvasWidth, CanvasHeight),
            new Vector2(0.5f, 0.5f),
            1f
        );

        canvasObject.transform.position = new Vector3(
            CanvasWidth / 2f,
            CanvasHeight / 2f,
            0f
        );

        spriteRenderer.sortingOrder = 0;
    }

    private void CreateBrushCursor()
    {
        GameObject cursorObject = new GameObject("Brush Cursor");

        brushCursor = cursorObject.AddComponent<LineRenderer>();

        brushCursor.useWorldSpace = true;
        brushCursor.loop = true;
        brushCursor.positionCount = 40;
        brushCursor.startWidth = 2f;
        brushCursor.endWidth = 2f;
        brushCursor.startColor = brushColor;
        brushCursor.endColor = brushColor;
        brushCursor.sortingOrder = 10;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader != null)
        {
            brushCursor.material = new Material(shader);
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePosition =
            Mouse.current.position.ReadValue();

        mousePosition.z = -mainCamera.transform.position.z;

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        worldPosition.z = -1f;

        return worldPosition;
    }

    private void MoveBrushCursor(Vector3 position)
    {
        if (brushCursor == null)
            return;

        float radius = brushSize;

        for (int i = 0; i < brushCursor.positionCount; i++)
        {
            float angle =
                i * Mathf.PI * 2f / brushCursor.positionCount;

            Vector3 point = new Vector3(
                position.x + Mathf.Cos(angle) * radius,
                position.y + Mathf.Sin(angle) * radius,
                -1f
            );

            brushCursor.SetPosition(i, point);
        }
    }

    private void DrawCircle(int centerX, int centerY)
    {
        int radius = brushSize;

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                if (x * x + y * y <= radius * radius)
                {
                    int pixelX = centerX + x;
                    int pixelY = centerY + y;

                    if (pixelX >= 0 &&
                        pixelX < CanvasWidth &&
                        pixelY >= 0 &&
                        pixelY < CanvasHeight)
                    {
                        canvasTexture.SetPixel(
                            pixelX,
                            pixelY,
                            brushColor
                        );
                    }
                }
            }
        }

        canvasTexture.Apply();
    }

    private void ClearCanvas()
    {
        Color[] pixels = new Color[CanvasWidth * CanvasHeight];

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }

        canvasTexture.SetPixels(pixels);
        canvasTexture.Apply();
    }

    private bool IsInsideCanvas(Vector3 position)
    {
        return position.x >= 0 &&
               position.x <= CanvasWidth &&
               position.y >= 0 &&
               position.y <= CanvasHeight;
    }
}