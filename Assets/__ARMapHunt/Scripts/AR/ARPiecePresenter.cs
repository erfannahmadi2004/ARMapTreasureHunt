using System.Collections;
using ARMapHunt.Events;
using ARMapHunt.QR;
using UnityEngine;

namespace ARMapHunt.AR
{
    public class ARPiecePresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera arCamera;
        [SerializeField] private GameObject piecePrefab;

        [Header("Spawn")]
        [SerializeField] private float spawnDistance = 2.0f;   // comfortable viewing distance
        [SerializeField] private float heightOffset = 0.3f;    // lift above camera height

        [Header("Animation")]
        [SerializeField] private float appearDuration = 0.5f;
        [SerializeField] private float rotationSpeed = 60f;

        private GameObject currentPiece;
        private Vector3 targetScale;

        [SerializeField]
        private Transform rotatingModel;

        private void OnEnable()
        {
            GameEvents.PieceCollected += OnPieceCollected;
        }

        private void OnDisable()
        {
            GameEvents.PieceCollected -= OnPieceCollected;
        }

        private void OnPieceCollected(QRCodeDefinition qrCode)
        {
            if (qrCode == null) return;
            ShowPiece();
        }

        private void ShowPiece()
        {
            if (currentPiece != null)
                Destroy(currentPiece);

            // Calculate position directly in front of the camera
            Vector3 spawnPosition = arCamera.transform.position
                                  + arCamera.transform.forward * spawnDistance
                                  + Vector3.up * heightOffset;

            // Rotate to face the camera, but stay upright
            Quaternion spawnRotation = Quaternion.LookRotation(
                Vector3.ProjectOnPlane(arCamera.transform.forward, Vector3.up),
                Vector3.up
            );

            currentPiece = Instantiate(piecePrefab, spawnPosition, spawnRotation);
            targetScale = currentPiece.transform.localScale;
            currentPiece.transform.localScale = Vector3.zero;

            rotatingModel = currentPiece.transform.Find("Model");

            StartCoroutine(AppearAnimation());
        }

        private IEnumerator AppearAnimation()
        {
            float elapsed = 0f;
            while (elapsed < appearDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / appearDuration);
                // Ease-out for a more natural pop
                float smoothT = 1f - Mathf.Pow(1f - t, 3f);
                currentPiece.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, smoothT);
                yield return null;
            }
            currentPiece.transform.localScale = targetScale;
        }

        private void Update()
        {
            if (currentPiece == null) return;
            if (rotatingModel == null) return;
            rotatingModel.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }

        public void OnCloseButtonPressed()
        {
            if (currentPiece != null)
                Destroy(currentPiece.gameObject);
        }
    }
}