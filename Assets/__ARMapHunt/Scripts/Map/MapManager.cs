using UnityEngine;
using ARMapHunt.Events;
using ARMapHunt.QR;

namespace ARMapHunt.Map
{
    public class MapManager : MonoBehaviour
    {
        [Header("Map Pieces")]
        [SerializeField]
        private MapPiece[] mapPieces;

        [Header("Presentation")]
        [SerializeField]
        private MapPiecePresenter presenter;

        private void OnEnable()
        {
            GameEvents.PieceCollected += OnPieceCollected;
        }

        private void OnDisable()
        {
            GameEvents.PieceCollected -= OnPieceCollected;
        }

        private void OnPieceCollected(QRCodeDefinition qrCode)
        {
            if (qrCode == null)
                return;

            MapPiece piece = FindPiece(qrCode.id);

            if (piece == null)
            {
                Debug.LogWarning(
                    $"No MapPiece found for QR ID: {qrCode.id}"
                );

                return;
            }

            presenter.Present(piece);

        }

        private MapPiece FindPiece(string pieceId)
        {
            foreach (MapPiece piece in mapPieces)
            {
                if (piece == null)
                    continue;

                if (piece.PieceId == pieceId)
                    return piece;
            }

            return null;
        }
    }
}