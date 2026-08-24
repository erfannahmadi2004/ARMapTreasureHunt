using ARMapHunt.Core;
using ARMapHunt.Events;
using ARMapHunt.QR;
using UnityEngine.UIElements;
using UnityEngine;
using System.Collections;
using UnityEngine.Events;

namespace ARMapHunt.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private UIDocument uiDocument;

        private Label statusText;
        private Label progressText;

        private Button closeButton;
        [Header("References")]
        [SerializeField]
        private QRCodeScanner qrScanner;

        [SerializeField]
        private GameManager gameManager;

        [SerializeField] private UnityEvent closeButtonClicked = new();



        private void OnEnable()
        {
            var root = uiDocument.rootVisualElement;

            statusText = root.Q<Label>("status");
            progressText = root.Q<Label>("progress");

            closeButton = root.Q<Button>("close-button");
            closeButton.clicked += closeButtonClicked.Invoke;

            GameEvents.MissionStarted += OnMissionStarted;
            GameEvents.PieceCollected += OnPieceCollected;
            GameEvents.DuplicatePieceScanned += OnDuplicatePiece;
            GameEvents.MissionCompleted += OnMissionCompleted;
        }

        private void OnDisable()
        {
            GameEvents.MissionStarted -= OnMissionStarted;
            GameEvents.PieceCollected -= OnPieceCollected;
            GameEvents.DuplicatePieceScanned -= OnDuplicatePiece;
            GameEvents.MissionCompleted -= OnMissionCompleted;
        }

        private void Start()
        {
            UpdateUI();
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

            UpdateProgress();
        }

        private void OnPieceCollected(QRCodeDefinition qrCode)
        {
            statusText.text =
               $"قطعه {qrCode.id} پیدا شد!";

            statusText.style.display = DisplayStyle.None;
            closeButton.style.display = DisplayStyle.Flex;

            UpdateProgress();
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
        }

        private void OnMissionCompleted()
        {
            statusText.text =
                "ماموریت با موفقیت تکمیل شد!";

            UpdateProgress();
        }

        public void CloseButtonPressed()
        {
            statusText.style.display = DisplayStyle.Flex;
            closeButton.style.display = DisplayStyle.None;
        }
    }
}