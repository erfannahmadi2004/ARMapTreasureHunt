using UnityEngine;

namespace ARMapHunt.Map
{
    public class MapPiece : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField]
        private string pieceId;

        [SerializeField]
        private string displayName;

        [Header("Map")]
        [SerializeField]
        private Transform target;

        [Header("Points of Interest")]
        [SerializeField]
        private string[] pointsOfInterest;

        [Header("Ghost")]
        [SerializeField]
        private GameObject ghostSection;

        public string PieceId => pieceId;
        public string DisplayName => displayName;
        public Transform Target => target;
        public string[] PointsOfInterest => pointsOfInterest;
        public GameObject GhostSection => ghostSection;
    }
}