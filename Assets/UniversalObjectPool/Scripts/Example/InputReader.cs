using System;
using UnityEngine;

namespace UniversalObjectPool.Scripts.Example
{
    public class InputReader : MonoBehaviour
    {
        private const int LeftMouseButton = 0;
        private const int RightMouseButton = 1;
        private const KeyCode SpaceKey = KeyCode.Space;
        
        public event Action LeftClick;
        public event Action RightClick;
        public event Action Space;

        private void Update()
        {
            if (Input.GetMouseButtonDown(LeftMouseButton))
                LeftClick?.Invoke();

            if (Input.GetMouseButtonDown(RightMouseButton))
                RightClick?.Invoke();

            if (Input.GetKeyDown(SpaceKey))
                Space?.Invoke();
        }
    }
}