
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject pipePrefab;
    [SerializeField] private Camera mainCamera;

    [Header("Spawn Settings")]
    [SerializeField, Min(1f)]
    private float spawnDistance = 4.25f;

    [SerializeField] private float minHeight = -1.5f;
    [SerializeField] private float maxHeight = 1.5f;

    [Header("Screen Margins")]
    [SerializeField] private float spawnMargin = 1.2f;
    [SerializeField] private float cleanupMargin = 2.2f;

    private float distanceTraveled;
    private bool hasStarted;

    private void Start()
    {
        if (gameManager == null ||
            pipePrefab == null ||
            mainCamera == null)
        {
            Debug.LogError(
                "PipeSpawner references are missing!", this
            );

            enabled = false;
            return;
        }

        if (pipePrefab.GetComponent<PipeMover>() == null ||
            pipePrefab.GetComponentInChildren<ScoreTrigger>() == null)
        {
            Debug.LogError(
                "Pipe prefab components are missing!", this
            );

            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (gameManager.State != GameState.Playing)
            return;

        if (!hasStarted)
        {
            SpawnPipe();
            hasStarted = true;
            return;
        }

        distanceTraveled +=
            gameManager.PipeSpeed * Time.fixedDeltaTime;

        if (distanceTraveled >= spawnDistance)
        {
            distanceTraveled -= spawnDistance;
            SpawnPipe();
        }
    }

    private void SpawnPipe()
    {
        float randomHeight =
            Random.Range(minHeight, maxHeight);

        float halfCameraWidth =
            mainCamera.orthographicSize *
            mainCamera.aspect;

        float cameraX =
            mainCamera.transform.position.x;

        float spawnX =
            cameraX + halfCameraWidth + spawnMargin;

        float destroyX =
            cameraX - halfCameraWidth - cleanupMargin;

        Vector3 spawnPosition =
            new Vector3(spawnX, randomHeight, 0f);

        GameObject newPipe = Instantiate(
            pipePrefab,
            spawnPosition,
            Quaternion.identity
        );

        PipeMover mover =
            newPipe.GetComponent<PipeMover>();

        mover.Initialize(gameManager, destroyX);

        ScoreTrigger scoreTrigger =
            newPipe.GetComponentInChildren<ScoreTrigger>();

        scoreTrigger.Initialize(gameManager);
    }
}
