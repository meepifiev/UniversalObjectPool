using System;
using Game.Scripts.PoolSystem;
using UnityEngine;

namespace UniversalObjectPool.Scripts.Example
{
    public class Enemy : MonoBehaviour, IPoolable
    {
        [SerializeField] [Min(0)] private int _rotateSpeed;
        
        public event Action<IPoolable> Released;

        private void Update()
        {
            transform.Rotate(Vector3.up, _rotateSpeed * Time.deltaTime);
        }

        public void Release()
        {
            Released?.Invoke(this);
        }
    }
}