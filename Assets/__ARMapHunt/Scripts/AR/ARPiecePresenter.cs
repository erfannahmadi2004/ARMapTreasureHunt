using ARMapHunt.Events;
using ARMapHunt.QR;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARMapHunt.AR
{
    public class ARPiecePresenter : MonoBehaviour
    {
        [Header("AR")]
        [SerializeField]
        private ARTrackedImageManager trackedImageManager;

        [SerializeField]
        private Camera arCamera;

        [Header("Piece")]
        [SerializeField]
        private GameObject piecePrefab;

        [SerializeField]
        private GameObject northPiece;

        private GameObject rotatingModel;

        [Header("Fallback Spawn")]
        [SerializeField]
        private float fallbackSpawnDistance = 1.5f;

        [Header("Animation")]
        [SerializeField]
        private float appearDuration = 0.5f;

        [SerializeField]
        private float rotationSpeed = 60f;

        [SerializeField]
        private float scaleMultiplier = 1f;

        private QRCodeDefinition currentPiece;

        private GameObject currentInstance;

        private Vector3 targetScale;

        private float animationTime;

        private bool isAppearing;

        private const string NorthID = "PIECE_01 ";

        private void Awake()
        {
            if (arCamera == null)
            {
                arCamera = Camera.main;
            }
        }

        private void OnEnable()
        {
            trackedImageManager.trackablesChanged.AddListener(
                OnTrackedImagesChanged
            );

            GameEvents.PieceCollected += OnPieceCollected;
        }

        private void OnDisable()
        {
            trackedImageManager.trackablesChanged.RemoveListener(
                OnTrackedImagesChanged
            );

            GameEvents.PieceCollected -= OnPieceCollected;
        }

        private void Update()
        {
            if (currentInstance == null)
                return;

            // Rotate the model continuously
            if (rotatingModel != null)
            {
                rotatingModel.transform.Rotate(
                    Vector3.up,
                    rotationSpeed * Time.deltaTime,
                    Space.Self
                );
            }

            // Appear animation
            if (!isAppearing)
                return;

            animationTime += Time.deltaTime;

            float t = Mathf.Clamp01(
                animationTime / appearDuration
            );

            currentInstance.transform.localScale =
                Vector3.Lerp(
                    Vector3.zero,
                    targetScale,
                    t
                );

            if (t >= 1f)
            {
                isAppearing = false;
            }
        }

        private void OnPieceCollected(
            QRCodeDefinition qrCode)
        {
            if (qrCode == null)
                return;

            currentPiece = qrCode;

            Debug.Log(
                $"[Piece] QR identified: {currentPiece.id}"
            );

            TryCreatePiece();
        }

        private void OnTrackedImagesChanged(
            ARTrackablesChangedEventArgs<ARTrackedImage> args)
        {
            TryCreatePiece();
        }

        private void TryCreatePiece()
        {
            if (currentPiece == null)
                return;

            if (currentInstance != null)
                return;

            if (arCamera == null)
            {
                arCamera = Camera.main;

                if (arCamera == null)
                {
                    Debug.LogError(
                        "[Piece] AR Camera was not found."
                    );

                    return;
                }
            }

            /*
             * First priority:
             * Try to find a currently tracked image.
             */
            foreach (ARTrackedImage trackedImage
                     in trackedImageManager.trackables)
            {
                if (trackedImage == null)
                    continue;

                if (trackedImage.trackingState
                    != TrackingState.Tracking)
                {
                    continue;
                }

                Debug.Log(
                    $"[Piece] Found tracked image: " +
                    $"{trackedImage.referenceImage.name}"
                );

                SpawnPieceOnTrackedImage(trackedImage);

                return;
            }

            /*
             * No tracked image found.
             * Spawn in front of the camera.
             */
            SpawnPieceInFrontOfCamera();
        }

        private void SpawnPieceOnTrackedImage(
            ARTrackedImage trackedImage)
        {
            GameObject prefabToSpawn =
                GetPrefabForCurrentPiece();

            if (prefabToSpawn == null)
                return;

            /*
             * Position comes from the tracked image.
             */
            Vector3 spawnPosition =
                trackedImage.transform.position;

            /*
             * Rotation ALWAYS comes from the camera.
             *
             * We intentionally do NOT use:
             * trackedImage.transform.rotation
             */
            Quaternion spawnRotation =
                arCamera.transform.rotation;

            currentInstance = Instantiate(
                prefabToSpawn,
                spawnPosition,
                spawnRotation
            );

            SetupSpawnedPiece(prefabToSpawn);

            Debug.Log(
                $"[Piece] Spawned '{prefabToSpawn.name}' " +
                $"on tracked image with camera rotation."
            );
        }

        private void SpawnPieceInFrontOfCamera()
        {
            GameObject prefabToSpawn =
                GetPrefabForCurrentPiece();

            if (prefabToSpawn == null)
                return;

            /*
             * Position is calculated relative to the camera.
             */
            Vector3 spawnPosition =
                arCamera.transform.position +
                arCamera.transform.forward *
                fallbackSpawnDistance;

            /*
             * Rotation ALWAYS comes from the camera.
             */
            Quaternion spawnRotation =
                arCamera.transform.rotation;

            currentInstance = Instantiate(
                prefabToSpawn,
                spawnPosition,
                spawnRotation
            );

            SetupSpawnedPiece(prefabToSpawn);

            Debug.Log(
                $"[Piece] No tracked image found. " +
                $"Spawned '{prefabToSpawn.name}' " +
                $"in front of camera with camera rotation."
            );
        }

        private GameObject GetPrefabForCurrentPiece()
        {
            if (currentPiece == null)
                return null;

            GameObject prefabToSpawn;

            if (currentPiece.id == NorthID)
            {
                prefabToSpawn = northPiece;
            }
            else
            {
                prefabToSpawn = piecePrefab;
            }

            if (prefabToSpawn == null)
            {
                Debug.LogError(
                    $"[Piece] Prefab is not assigned " +
                    $"for QR ID: {currentPiece.id}"
                );
            }

            return prefabToSpawn;
        }

        private void SetupSpawnedPiece(
            GameObject prefabToSpawn)
        {
            Transform modelTransform =
                currentInstance.transform.Find("Model");

            if (modelTransform != null)
            {
                rotatingModel =
                    modelTransform.gameObject;
            }
            else
            {
                Debug.LogWarning(
                    "[Piece] 'Model' child was not found " +
                    $"inside '{prefabToSpawn.name}'."
                );

                rotatingModel =
                    currentInstance;
            }

            Vector3 originalScale =
                currentInstance.transform.localScale;

            targetScale =
                originalScale * scaleMultiplier;

            // Start from zero for appear animation
            currentInstance.transform.localScale =
                Vector3.zero;

            animationTime = 0f;
            isAppearing = true;
        }

        public void OnCloseButtonPressed()
        {
            if (currentInstance != null)
            {
                Destroy(currentInstance.gameObject);
                currentInstance = null;
            }

            rotatingModel = null;

            // Clear the piece reference
            // so it doesn't respawn automatically.
            currentPiece = null;

            // Reset animation state
            isAppearing = false;
            animationTime = 0f;
        }
    }
}