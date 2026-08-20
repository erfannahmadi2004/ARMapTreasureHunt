using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using ZXing;

namespace ARMapHunt.QR
{
    public class QRCodeScanner : MonoBehaviour
    {
        [SerializeField]
        private ARCameraManager cameraManager;

        private BarcodeReader barcodeReader;

        private void Awake()
        {
            barcodeReader = new BarcodeReader
            {
                AutoRotate = false,
                TryInverted = true
            };
        }

        private void Update()
        {
            if (cameraManager == null)
                return;

            if (!cameraManager.TryAcquireLatestCpuImage(out XRCpuImage image))
                return;

            ProcessImage(image);

            image.Dispose();
        }

        private void ProcessImage(XRCpuImage image)
        {
            var conversionParams = new XRCpuImage.ConversionParams
            {
                inputRect = new RectInt(0, 0, image.width, image.height),
                outputDimensions = new Vector2Int(image.width, image.height),
                outputFormat = TextureFormat.RGB24,
                transformation = XRCpuImage.Transformation.None
            };

            int size = image.GetConvertedDataSize(conversionParams);

            var buffer = new NativeArray<byte>(
                size,
                Allocator.Temp
            );

            image.Convert(conversionParams, buffer);

            var result = barcodeReader.Decode(
                buffer.ToArray(),
                image.width,
                image.height,
                RGBLuminanceSource.BitmapFormat.RGB24
            );

            if (result != null)
            {
                Debug.Log($"QR Detected: {result.Text}");
            }

            buffer.Dispose();
        }
    }
}