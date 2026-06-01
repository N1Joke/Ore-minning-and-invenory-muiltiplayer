using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Gameplay.Inventory.Items;

namespace Gameplay.Player
{
    public class PlayerAnimationView : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _pickaxePivot;
        [SerializeField] private string _speedParam = "Speed";
        [SerializeField] private string _useFlaskTrigger = "UseFlask";
        [SerializeField] private string _hitTrigger = "Hit";

        private CharacterController _controller;
        private int _speedHash;
        private int _useFlaskHash;
        private int _hitHash;

        private Vector3 _lastPosition;

        private void Awake()
        {
            _controller = GetComponentInParent<CharacterController>();
            _speedHash = Animator.StringToHash(_speedParam);
            _useFlaskHash = Animator.StringToHash(_useFlaskTrigger);
            _hitHash = Animator.StringToHash(_hitTrigger);
        }

        private void Update()
        {
            if (_animator == null) return;

            Vector3 currentPos = transform.root.position;
            Vector3 delta = currentPos - _lastPosition;
            delta.y = 0f;
            float speed = delta.magnitude / Time.deltaTime;
            _lastPosition = currentPos;

            _animator.SetFloat(_speedHash, speed);
        }

        public void PlayUse(ItemType type)
        {
            if (type == ItemType.Pickaxe && _pickaxePivot != null)
            {
                _animator.SetTrigger(_hitHash);
                SetLayer().Forget();
            }
            else if (type == ItemType.Flask)
            {
                _animator.SetTrigger(_useFlaskHash);
                SetLayer().Forget();
            }
        }

        public async UniTaskVoid SetLayer()
        {
            _animator.SetLayerWeight(1, 1);
            await UniTask.WaitForSeconds(1);
            _animator.SetLayerWeight(1, 0);
        }

    }
}
