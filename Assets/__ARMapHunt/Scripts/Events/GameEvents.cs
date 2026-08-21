using System;
using ARMapHunt.QR;

namespace ARMapHunt.Events
{
    public static class GameEvents
    {
        public static event Action<QRCodeDefinition> MissionStarted;
        public static event Action<QRCodeDefinition> PieceCollected;
        public static event Action<QRCodeDefinition> DuplicatePieceScanned;
        public static event Action MissionCompleted;

        public static void RaiseMissionStarted(QRCodeDefinition qrCode)
        {
            MissionStarted?.Invoke(qrCode);
        }

        public static void RaisePieceCollected(
            QRCodeDefinition qrCode)
        {
            PieceCollected?.Invoke(qrCode);
        }

        public static void RaiseDuplicatePieceScanned(
            QRCodeDefinition qrCode)
        {
            DuplicatePieceScanned?.Invoke(qrCode);
        }

        public static void RaiseMissionCompleted()
        {
            MissionCompleted?.Invoke();
        }
    }
}