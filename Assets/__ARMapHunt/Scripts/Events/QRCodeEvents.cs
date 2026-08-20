using System;

namespace ARMapHunt.Events
{
    public static class QRCodeEvents
    {
        public static event Action<string> QRCodeDetected;

        public static void RaiseQRCodeDetected(string rawValue)
        {
            QRCodeDetected?.Invoke(rawValue);
        }
    }
}