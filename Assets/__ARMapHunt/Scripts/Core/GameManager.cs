using System.Collections.Generic;
using UnityEngine;
using ARMapHunt.QR;
using ARMapHunt.Events;

namespace ARMapHunt.Core
{
    public class GameManager : MonoBehaviour
    {
        public GameState CurrentState { get; private set; }

        public int CollectedPieceCount => collectedPieces.Count;

        public int RequiredPieceCount { get; private set; }

        private readonly HashSet<string> collectedPieces = new();

        [SerializeField]
        private QRCodeManager qrCodeManager;

        private void Awake()
        {
            CurrentState = GameState.WaitingForStart;

            RequiredPieceCount = qrCodeManager.MapPieceCount;
        }

        private void OnEnable()
        {
            QRCodeManager.OnQRCodeIdentified += HandleQRCode;
        }

        private void OnDisable()
        {
            QRCodeManager.OnQRCodeIdentified -= HandleQRCode;
        }

        private void HandleQRCode(QRCodeDefinition qrCode)
        {
            switch (CurrentState)
            {
                case GameState.WaitingForStart:
                    HandleWaitingForStart(qrCode);
                    break;

                case GameState.InProgress:
                    HandleInProgress(qrCode);
                    break;

                case GameState.Completed:
                    HandleCompleted(qrCode);
                    break;
            }
        }

        private void HandleWaitingForStart(QRCodeDefinition qrCode)
        {
            GameEvents.RaiseMissionStarted(qrCode);

            if (qrCode.type == QRCodeType.Start)
            {
                CurrentState = GameState.InProgress;

                collectedPieces.Clear();

                Debug.Log("Mission Started!");

                return;
            }

            Debug.Log("Please scan the Start QR code first.");
        }

        private void HandleInProgress(QRCodeDefinition qrCode)
        {
            if (qrCode.type == QRCodeType.Start)
            {
                Debug.Log("Start QR has already been scanned.");
                GameEvents.RaiseDuplicatePieceScanned(qrCode);
                return;
            }

            bool isNewPiece = collectedPieces.Add(qrCode.id);

            if (!isNewPiece)
            {
                Debug.Log($"Duplicate QR: {qrCode.displayName}");

                GameEvents.RaiseDuplicatePieceScanned(qrCode);

                return;
            }

            Debug.Log(
                $"New piece collected: {qrCode.displayName}"
            );

            Debug.Log(
                $"Progress: {CollectedPieceCount}/{RequiredPieceCount}"
            );
            GameEvents.RaisePieceCollected(qrCode);

            CheckMissionCompletion();
        }

        private void HandleCompleted(QRCodeDefinition qrCode)
        {
            Debug.Log("Mission already completed.");
        }

        private void CheckMissionCompletion()
        {
            if (CollectedPieceCount < RequiredPieceCount)
                return;

            CompleteMission();
        }

        private void CompleteMission()
        {
            CurrentState = GameState.Completed;

            Debug.Log("Mission Completed!");

            GameEvents.RaiseMissionCompleted();
        }
    }
}