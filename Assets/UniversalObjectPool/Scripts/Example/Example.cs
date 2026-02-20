using System;
using System.Collections.Generic;
using Game.Scripts.PoolSystem;
using UnityEngine;

namespace UniversalObjectPool.Scripts.Example
{
    public class Example : MonoBehaviour
    { 
        private readonly List<Enemy> _activeEnemies = new();
        
        [SerializeField] private PoolableSpawner<Bullet> _bulletSpawner;
        [SerializeField] private PoolableSpawner<Enemy> _enemySpawner;
        
         private InputReader _inputReader;
         
        private void Awake()
        {
            _inputReader = GetComponent<InputReader>();
        }

        private void Start()
        {
            _bulletSpawner.Initialize();
            _enemySpawner.Initialize();
        }

        private void OnEnable()
        {
            _inputReader.LeftClick += OnLeftClick;
            _inputReader.RightClick += OnRightClick;
            _inputReader.Space += OnSpace;
        }

        private void OnDisable()
        {
            _inputReader.LeftClick -= OnLeftClick;
            _inputReader.RightClick -= OnRightClick;
            _inputReader.Space -= OnSpace;
        }

        private void OnLeftClick()
        {
            _bulletSpawner.Spawn(Vector3.zero);
        }

        private void OnRightClick()
        {
            Enemy enemy = _enemySpawner.Spawn(Vector3.one);
            
            if (enemy != null)
                _activeEnemies.Add(enemy);
        }

        private void OnSpace()
        {
            if (_activeEnemies.Count == 0)
                return;

            int lastIndex = _activeEnemies.Count - 1;
            Enemy lastEnemy = _activeEnemies[lastIndex];
            _activeEnemies.RemoveAt(lastIndex);

            if (lastEnemy != null && lastEnemy.gameObject.activeSelf)
                lastEnemy.Release(); 
        }
    }
}