using ARMapHunt.Events;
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
        private float scanDuration = 0.25f;

        [SerializeField]
        private int loopThreshhold = 15;
        private int loopCount = 0;

        private float scanTimer;

        [SerializeField]
        private ARCameraManager cameraManager;

        private BarcodeReader barcodeReader;

        private void Awake()
        {
            barcodeReader = new BarcodeReader
            {
                AutoRotate = false,
            };
        }

        private void Update()
        {
            scanTimer -= Time.deltaTime;

            if (scanTimer <= 0f)
            {
                if (cameraManager == null)
                    return;

                if (!cameraManager.TryAcquireLatestCpuImage(out XRCpuImage image))
                    return;

                if (ProcessImage(image))
                    scanTimer = scanDuration;
                else if (++loopCount > loopThreshhold)
                {
                    scanTimer = scanDuration;
                    loopCount = 0;
                }

                image.Dispose();
            }
        }

        private bool ProcessImage(XRCpuImage image)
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

            buffer.Dispose();

            if (result != null)
            {
                QRCodeEvents.RaiseQRCodeDetected(result.Text);
                return true;
            }
            return false;
        }
    }
}