using ARMapHunt.Events;
using System.Collections;
using UnityEngine;

namespace ARMapHunt.Map
{
    public class MapPiecePresenter : MonoBehaviour
    {
        [Header("Presentation")]
        [SerializeField] private Transform presentationPoint;
        [SerializeField] private float appearDuration = 0.5f;
        [SerializeField] private float rotationSpeed = 45f;

        [Header("Placement")]
        [SerializeField] private GameObject placementTapArea;
        [SerializeField] private float placementDuration = 1f;

        private MapPiece currentPiece;
        private bool waitingForPlacement;

        public bool IsPresenting => waitingForPlacement;

        private Vector3 originalScale;



        public void Present(MapPiece piece)
        {
            if (piece == null)
                return;

            if (waitingForPlacement)
                return;

            currentPiece = piece;
            waitingForPlacement = true;

            currentPiece.gameObject.SetActive(true);

            PreparePiece();

            placementTapArea.SetActive(true);

            StartCoroutine(AppearAnimation());
        }

        private void PreparePiece()
        {
            Transform pieceTransform = currentPiece.transform;

            originalScale = pieceTransform.localScale;

            pieceTransform.position = presentationPoint.position;
            pieceTransform.rotation = presentationPoint.rotation;

            pieceTransform.localScale = Vector3.zero;
        }

        private IEnumerator AppearAnimation()
        {
            Transform pieceTransform = currentPiece.transform;

            float elapsed = 0f;

            while (elapsed < appearDuration)
            {
                elapsed += Time.deltaTime;

                float t = elapsed / appearDuration;

                pieceTransform.localScale =
                    Vector3.Lerp(
                        Vector3.zero,
                        originalScale,
                        t
                    );

                yield return null;
            }

            pieceTransform.localScale = originalScale;
        }

        private void Update()
        {
            if (!waitingForPlacement)
                return;

            if (currentPiece == null)
                return;

            currentPiece.transform.Rotate(
                Vector3.up,
                rotationSpeed * Time.deltaTime,
                Space.World
            );
        }

        public void HandlePlacementTap()
        {
            if (!waitingForPlacement)
                return;

            PlaceCurrentPiece();
        }

        private void PlaceCurrentPiece()
        {
            waitingForPlacement = false;

            placementTapArea.SetActive(false);

            StopAllCoroutines();

            StartCoroutine(PlaceAnimation());
        }

        private IEnumerator PlaceAnimation()
        {
            Transform pieceTransform = currentPiece.transform;

            Vector3 startPosition =
                pieceTransform.position;

            Quaternion startRotation =
                pieceTransform.rotation;

            Vector3 targetPosition =
                currentPiece.Target.position;

            Quaternion targetRotation =
                currentPiece.Target.rotation;

            float elapsed = 0f;

            while (elapsed < placementDuration)
            {
                elapsed += Time.deltaTime;

                float t = elapsed / placementDuration;

                // Smooth movement
                float smoothT =
                    Mathf.SmoothStep(0f, 1f, t);

                pieceTransform.position =
                    Vector3.Lerp(
                        startPosition,
                        targetPosition,
                        smoothT
                    );

                pieceTransform.rotation =
                    Quaternion.Slerp(
                        startRotation,
                        targetRotation,
                        smoothT
                    );

                yield return null;
            }

            pieceTransform.position = targetPosition;
            pieceTransform.rotation = targetRotation;

            currentPiece.GhostSection.SetActive(false);


            currentPiece = null;
        }
    }
}