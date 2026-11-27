
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private SpriteRenderer tileA;
    [SerializeField] private SpriteRenderer tileB;

    [Header("Scrolling Settings")]
    [SerializeField] private float scrollSpeed = 0.5f;

    private float tileWidth;
    private float offset;

    private void Awake()
    {
        float cameraHeight =
            mainCamera.orthographicSize * 2f;

        float cameraWidth =
            cameraHeight * mainCamera.aspect;

        Vector2 spriteSize = tileA.sprite.bounds.size;

        float scale = Mathf.Max(
            cameraHeight / spriteSize.y,
            cameraWidth / spriteSize.x
        );

        tileA.transform.localScale =
            new Vector3(scale, scale, 1f);

        tileB.transform.localScale =
            new Vector3(scale, scale, 1f);

        tileWidth = tileA.bounds.size.x;

        PositionTiles();
    }

    private void Update()
    {
        if (gameManager.State != GameState.Playing)
            return;

        offset = Mathf.Repeat(
            offset + scrollSpeed * Time.deltaTime,
            tileWidth
        );

        PositionTiles();
    }

    private void PositionTiles()
    {
        float halfCameraWidth =
            mainCamera.orthographicSize *
            mainCamera.aspect;

        float leftEdge =
            mainCamera.transform.position.x -
            halfCameraWidth;

        float firstTileX =
            leftEdge + tileWidth / 2f - offset;

        float cameraY =
            mainCamera.transform.position.y;

        tileA.transform.position =
            new Vector3(firstTileX, cameraY, 0f);

        tileB.transform.position =
            new Vector3(
                firstTileX + tileWidth,
                cameraY,
                0f
            );
    }
}
