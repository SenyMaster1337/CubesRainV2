using System;
using UnityEngine;

namespace GamePrefabs
{
    public abstract class GamePrefab<T> : MonoBehaviour where T : MonoBehaviour
    {
        protected Renderer Renderer;
        protected Rigidbody Rigidbody;

        public event Action<T> ParametersReseted;

        private void Awake()
        {
            Renderer = GetComponent<Renderer>();
            Rigidbody = GetComponent<Rigidbody>();
        }

        public virtual void ResetParameters()
        {
            this.transform.rotation = Quaternion.identity;
            Rigidbody.velocity = Vector3.zero;
            Rigidbody.angularVelocity = Vector3.zero;
        }

        protected void InvokeResetParameters(T value)
        {
            ParametersReseted?.Invoke(value);
        }
    }
}