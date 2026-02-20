using System;
using Game.Scripts.PoolSystem;
using UnityEngine;

namespace UniversalObjectPool.Scripts.Example
{
    [RequireComponent(typeof(Rigidbody))]
    public class Bullet : MonoBehaviour, IPoolable
    {
        [SerializeField] [Min(0)] private float _speed;
        
        private Rigidbody _rigidbody;
        
        public event Action<IPoolable> Released;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            _rigidbody.velocity = transform.forward * _speed;
        }

        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.TryGetComponent(out Wall _) == false) 
                return;
            
            Release();
        }

        public void Release()
        {
            Released?.Invoke(this);
            
            _rigidbody.velocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }
    }
}