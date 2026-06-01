using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Infrastructure.Data;

namespace UI.InventoryPresenter
{
    public class InventoryGridView : MonoBehaviour
    {
        [SerializeField] private GridLayoutGroup _grid;
        [SerializeField] private InventorySlotView _slotPrefab;
        [SerializeField] private RectTransform _slotContainer;

        private readonly List<InventorySlotView> _slots = new();
        private readonly List<Vector2> _fixedAnchors = new();
        private readonly List<Vector2> _fixedSizes = new();

        public IReadOnlyList<InventorySlotView> Slots => _slots;

        public void BuildGrid(int count, InventoryConfigSO config)
        {
            foreach (InventorySlotView s in _slots)
                if (s != null) Destroy(s.gameObject);
            _slots.Clear();
            _fixedAnchors.Clear();
            _fixedSizes.Clear();

            if (_grid != null && config != null)
            {
                _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                _grid.constraintCount = Mathf.Max(4, Mathf.CeilToInt(Mathf.Sqrt(count)));
                _grid.enabled = true;
            }

            for (int i = 0; i < count; i++)
            {
                InventorySlotView slot = Instantiate(_slotPrefab, _slotContainer != null ? _slotContainer : transform);
                slot.Setup(i);
                _slots.Add(slot);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_slotContainer != null ? _slotContainer : (RectTransform)transform);

            foreach (InventorySlotView slot in _slots)
            {
                RectTransform rt = (RectTransform)slot.transform;
                _fixedAnchors.Add(rt.anchoredPosition);
                _fixedSizes.Add(rt.sizeDelta);
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = _fixedAnchors[^1];
                rt.sizeDelta = _fixedSizes[^1];
            }

            if (_grid != null)
                _grid.enabled = false;
        }
    }
}
