using ARMapHunt.Core;
using ARMapHunt.Events;
using ARMapHunt.QR;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.XR.ARCore;
using System.Collections;

namespace ARMapHunt.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private TMP_Text statusText;

        [SerializeField]
        private TMP_Text progressText;

        [SerializeField]
        private UnityEngine.UI.Button scanButton;

        [SerializeField]
        private UnityEngine.UI.Button closeButton;

        [SerializeField]
        private TMP_Text scanStatus;

        [Header("References")]
        [SerializeField]
        private QRCodeScanner qrScanner;

        [SerializeField]
        private GameManager gameManager;

        [Header("ScanAgainTime")]
        [SerializeField]
        private float scanAgainTime = 2;

        private bool isMissionComplete = false;


        private void OnEnable()
        {
            scanButton.onClick.AddListener(OnScanButtonClicked);

            GameEvents.MissionStarted += OnMissionStarted;
            GameEvents.PieceCollected += OnPieceCollected;
            GameEvents.DuplicatePieceScanned += OnDuplicatePiece;
            GameEvents.MissionCompleted += OnMissionCompleted;
            qrScanner.ScanTimedOut += OnScanTimedOut;
        }

        private void OnDisable()
        {
            scanButton.onClick.RemoveListener(OnScanButtonClicked);

            GameEvents.MissionStarted -= OnMissionStarted;
            GameEvents.PieceCollected -= OnPieceCollected;
            GameEvents.DuplicatePieceScanned -= OnDuplicatePiece;
            GameEvents.MissionCompleted -= OnMissionCompleted;
            qrScanner.ScanTimedOut -= OnScanTimedOut;
        }

        private void Start()
        {
            UpdateUI();
        }

        private void OnScanButtonClicked()
        {
            qrScanner.StartScanning();

            scanStatus.text = "Scan a QR code...";
            scanButton.interactable = false;
        }

        private void Update()
        {
            UpdateProgress();
        }

        private void UpdateProgress()
        {
            if (gameManager.CurrentState ==
                GameState.WaitingForStart)
            {
                progressText.text = "Progress: 0 / " +
                                    gameManager.RequiredPieceCount;

                return;
            }

            progressText.text =
                $"Progress: {gameManager.CollectedPieceCount} / " +
                $"{gameManager.RequiredPieceCount}";
        }

        private void UpdateUI()
        {
            statusText.text =
                "Scan the Start QR code to begin.";

            progressText.text =
                $"Progress: 0 / {gameManager.RequiredPieceCount}";
        }

        private void OnMissionStarted(QRCodeDefinition qrCode)
        {
            if (qrCode.type == QRCodeType.Start)
            {
                statusText.text =
                "Mission started! Find the five map pieces.";
            }
            else
            {
                statusText.text =
                "Please scan the Start QR code first.";
            }

            isMissionComplete = false;
            scanButton.interactable = true;
            scanStatus.text = "Scan";
        }

        private void OnPieceCollected(QRCodeDefinition qrCode)
        {
            statusText.text =
                $"{qrCode.displayName} found!";

            scanButton.gameObject.SetActive(false);
            statusText.gameObject.SetActive(false);
            closeButton.gameObject.SetActive(true);
        }

        private void OnDuplicatePiece(QRCodeDefinition qrCode)
        {
            if (qrCode.type == QRCodeType.Start)
            {
                statusText.text =
                $"you have already started the game.";
            }
            else
            {
                statusText.text =
                    $"{qrCode.displayName} was already scanned.";
            }

            scanButton.interactable = true;
            scanStatus.text = "Scan";
        }

        private void OnMissionCompleted()
        {
            isMissionComplete = true;
            statusText.text ="Mission Completed!";
        }

        private void OnScanTimedOut()
        {
            scanStatus.text = "QR code not found. Try again.";
            StartCoroutine(ProcessAfterDelay());
        }
        IEnumerator ProcessAfterDelay()
        {
            yield return new WaitForSeconds(scanAgainTime);
            scanButton.interactable = true;
            scanStatus.text = "Scan";
        }

        public void CloseButtonPressed()
        {
            scanButton.gameObject.SetActive(true);
            statusText.gameObject.SetActive(true);
            closeButton.gameObject.SetActive(false);
            if (isMissionComplete)
            {
                scanButton.interactable = false;
                scanStatus.text = "Mission is completed :)";
            }
            else
            {
                scanButton.interactable = true;
                scanStatus.text = "Scan";
            }
        }

    }
}