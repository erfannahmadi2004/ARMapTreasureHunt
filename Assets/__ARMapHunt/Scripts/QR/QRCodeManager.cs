using System.Collections.Generic;
using UnityEngine;
using ARMapHunt.Events;

namespace ARMapHunt.QR
{
    public class QRCodeManager : MonoBehaviour
    {
        [SerializeField]
        private List<QRCodeDefinition> qrCodes = new();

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
    }
}