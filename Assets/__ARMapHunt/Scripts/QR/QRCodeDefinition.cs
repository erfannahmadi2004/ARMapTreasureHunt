using System;

namespace ARMapHunt.QR
{
    [Serializable]
    public class QRCodeDefinition
    {
        public string id;
        public QRCodeType type;
        public string url;
        public string displayName;
    }
}