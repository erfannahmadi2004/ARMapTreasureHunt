using ARMapHunt.Core;
using ARMapHunt.Events;
using ARMapHunt.QR;
using TMPro;
using UnityEngine;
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

            scanStatus.text = "در حال اسکن QR کد...";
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
                progressText.text =
                $"پیداشده   {gameManager.CollectedPieceCount} از {gameManager.RequiredPieceCount}";

                return;
            }

            progressText.text =
                $"پیداشده   {gameManager.CollectedPieceCount} از {gameManager.RequiredPieceCount}";
        }

        private void UpdateUI()
        {
            statusText.text =
                "برای شروع، QR کد شروع را اسکن کنید.";

            progressText.text =
                $"پیداشده   {gameManager.CollectedPieceCount} از {gameManager.RequiredPieceCount}";
        }

        private void OnMissionStarted(QRCodeDefinition qrCode)
        {
            if (qrCode.type == QRCodeType.Start)
            {
                statusText.text =
                    "ماموریت شروع شد! پنج تکه نقشه را پیدا کنید.";
            }
            else
            {
                statusText.text =
                    "لطفاً ابتدا QR کد شروع را اسکن کنید.";
            }

            isMissionComplete = false;

            scanButton.interactable = true;
            scanStatus.text = "اسکن کردن";
        }

        private void OnPieceCollected(QRCodeDefinition qrCode)
        {
            statusText.text =
               $"قطعه {qrCode.displayName} پیدا شد!";

            scanButton.gameObject.SetActive(false);
            statusText.gameObject.SetActive(false);
            closeButton.gameObject.SetActive(true);
        }

        private void OnDuplicatePiece(QRCodeDefinition qrCode)
        {
            if (qrCode.type == QRCodeType.Start)
            {
                statusText.text =
                    "شما قبلاً بازی را شروع کرده‌اید.";
            }
            else
            {
                statusText.text =
                    $"این کد QR قبلاً اسکن شده است.";
            }

            scanButton.interactable = true;
            scanStatus.text = "اسکن کردن";
        }

        private void OnMissionCompleted()
        {
            isMissionComplete = true;

            statusText.text =
                "ماموریت با موفقیت تکمیل شد!";
        }

        private void OnScanTimedOut()
        {
            scanStatus.text = "کدی یافت نشد مجدد تلاش کنید";

            StartCoroutine(ProcessAfterDelay());
        }

        IEnumerator ProcessAfterDelay()
        {
            yield return new WaitForSeconds(scanAgainTime);

            scanButton.interactable = true;
            scanStatus.text = "اسکن کردن";
        }

        public void CloseButtonPressed()
        {
            scanButton.gameObject.SetActive(true);
            statusText.gameObject.SetActive(true);
            closeButton.gameObject.SetActive(false);

            if (isMissionComplete)
            {
                scanButton.interactable = false;
                scanStatus.text =
                    "ماموریت تکمیل شده است :)";
            }
            else
            {
                scanButton.interactable = true;
                scanStatus.text = "اسکن کردن";
            }
        }
    }
}