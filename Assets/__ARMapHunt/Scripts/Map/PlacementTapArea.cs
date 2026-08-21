using UnityEngine;
using UnityEngine.EventSystems;

namespace ARMapHunt.Map
{
    public class PlacementTapArea : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField]
        private MapPiecePresenter presenter;

        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log("PLACEMENT TAP RECEIVED");

            if (presenter == null)
            {
                Debug.LogError("Presenter is NULL!");
                return;
            }

            presenter.HandlePlacementTap();
        }
    }
}