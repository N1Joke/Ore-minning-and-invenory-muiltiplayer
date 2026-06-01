using Core;
using UnityEngine;
using UnityEngine.EventSystems;
using Gameplay.Inventory.Items;
using Gameplay.Networking;
using Infrastructure.Data;

namespace UI.InventoryPresenter
{
    public class InventorySlotView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        [SerializeField] private UnityEngine.UI.Image _icon;
        [SerializeField] private TMPro.TMP_Text _durabilityText;
        [SerializeField] private UnityEngine.UI.Image _highlight;

        public int SlotIndex { get; private set; }
        public static InventorySlotView DragSource { get; private set; }

        public void Setup(int index) => SlotIndex = index;

        public void SetItem(ItemInstanceState state, ItemDefinitionSO def)
        {
            bool empty = state.IsEmpty;
            if (_icon != null)
            {
                _icon.enabled = !empty;
                _icon.sprite = def != null ? def.Icon : null;
                _icon.color = empty ? Color.clear : Color.white;
            }

            if (_durabilityText != null)
                _durabilityText.text = empty ? string.Empty : $"{state.Durability}%";
        }

        public void SetSelected(bool selected)
        {
            if (_highlight != null)
                _highlight.enabled = selected;
        }

        public void OnBeginDrag(PointerEventData eventData) => DragSource = this;

        public void OnDrag(PointerEventData eventData)
        {
            if (transform is RectTransform rt)
                rt.position = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            DragSource = null;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (DragSource == null || DragSource == this) return;
            InventoryPresenter.Instance?.RequestSwap(DragSource.SlotIndex, SlotIndex);
        }
    }
}
