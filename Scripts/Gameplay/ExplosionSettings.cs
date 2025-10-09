using UnityEngine;
using UnityEditor;
namespace RocketSmash
{
    [System.Serializable]
    public class ExplosionSettings : MonoBehaviour
    {
        [Range(100f, 2000f)]
        public float m_ExplosionForce = 500f;

        [Range(0.1f, 10f)]
        public float m_ExplosionRadius = 5f;

        [Range(0f, 5f)]
        public float m_Randomness = 2f;

        public static ExplosionSettings Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}