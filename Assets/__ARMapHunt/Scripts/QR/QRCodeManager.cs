using ARMapHunt.Events;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ARMapHunt.QR
{
    public class QRCodeManager : MonoBehaviour
    {
        [SerializeField]
        private List<QRCodeDefinition> qrCodes = new();

        public static event Action<QRCodeDefinition> OnQRCodeIdentified;

        public int TotalQRCodeCount => qrCodes.Count;

        private void OnEnable()
        {
            QRCodeEvents.QRCodeDetected += HandleQRCodeDetected;
        }

        private void OnDisable()
        {
            QRCodeEvents.QRCodeDetected -= HandleQRCodeDetected;
        }

        private void HandleQRCodeDetected(string rawValue)
        {
            QRCodeDefinition definition = FindQRCode(rawValue);

            if (definition == null)
            {
                Debug.LogWarning($"Unknown QR Code: {rawValue}");
                return;
            }

            Debug.Log(
                $"QR Identified: {definition.id} | " +
                $"{definition.displayName}"
            );

            OnQRCodeIdentified?.Invoke(definition);
        }

        private QRCodeDefinition FindQRCode(string rawValue)
        {
            foreach (QRCodeDefinition qrCode in qrCodes)
            {
                if (qrCode == null)
                    continue;

                if (string.Equals(
                    qrCode.url,
                    rawValue,
                    System.StringComparison.OrdinalIgnoreCase))
                {
                    return qrCode;
                }
            }

            return null;
        }

        public int MapPieceCount
        {
            get
            {
                int count = 0;

                foreach (QRCodeDefinition qrCode in qrCodes)
                {
                    if (qrCode != null &&
                        qrCode.type == QRCodeType.MapPiece)
                    {
                        count++;
                    }
                }

                return count;
            }
        }
    }
}