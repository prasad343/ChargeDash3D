using System.Collections.Generic;
using UnityEngine;

namespace RocketSmash
{
    public class Rocket : MonoBehaviour
    {
        [Header("Rocket Settings")]
        public float moveSpeed = 40f;            // Adjust for smooth visible motion
        public float rotationSpeed = 120f;
        public GameObject m_ExplodePrefab;

        [Header("Tutorial Reference")]
        public TutorialManager tutorialManager;  // Drag your TutorialManager object here in Inspector

        public static Rocket Current;

        private bool isLaunched = false;
        private bool hasExploded = false;

        // Hidden (legacy) fields, kept for compatibility
        [HideInInspector] public List<Transform> m_SmallBlocks = new();
        [HideInInspector] public float m_MovementInput;
        [HideInInspector] public float m_Angle = 0;

        void Awake()
        {
            Current = this;
        }

        void Start()
        {
            m_MovementInput = 0;
            Debug.Log("🧩 Rocket ready! Press SPACE to launch.");
        }

        void Update()
        {
            // Launch rocket
            if (!isLaunched && Input.GetKeyDown(KeyCode.Space))
            {
                isLaunched = true;
                Debug.Log("🚀 Rocket launched!");
            }

            // Move if launched and not exploded
            if (isLaunched && !hasExploded)
            {
                MoveRocket();
            }
        }

        private void MoveRocket()
        {
            // Forward motion
            transform.position += transform.forward * moveSpeed * Time.deltaTime;

            // Optional tilt/rotation
            m_Angle += m_MovementInput * rotationSpeed * Time.deltaTime;
            m_Angle = Mathf.Clamp(m_Angle, -50, 50);
            transform.rotation = Quaternion.Euler(0, m_Angle, 0);

            // Clamp within screen bounds
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -4.5f, 4.5f);
            transform.position = pos;

            m_MovementInput = 0;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hasExploded) return; // prevent multiple triggers

            string tag = collision.gameObject.tag;

            switch (tag)
            {
                case "BlueBlock":
                    HandleBlueBlock(collision.gameObject);
                    break;

                case "RedBlock":
                    HandleRedBlock(collision.gameObject);
                    break;

                case "FinalWall":
                    Debug.Log("🏁 Reached Final Wall!");
                    Explode();
                    break;
            }
        }

        private void HandleBlueBlock(GameObject block)
        {
            Debug.Log("💙 Rocket hit BLUE Block!");
            if (tutorialManager != null)
            {
                tutorialManager.ShowMessage("You hit a Blue Block!"); // Use ShowMessage instead
            }
            else
            {
                Debug.LogWarning("⚠️ TutorialManager not assigned in Rocket! (BlueBlock)");
            }

            Destroy(block);
        }

        private void HandleRedBlock(GameObject block)
        {
            Debug.Log("❤️ Rocket hit RED Block!");
            if (tutorialManager != null)
            {
                tutorialManager.ShowMessage("You hit a Red Block!"); // Use ShowMessage instead
            }
            else
            {
                Debug.LogWarning("⚠️ TutorialManager not assigned in Rocket! (RedBlock)");
            }

            Destroy(block);
        }

        public void Explode()
        {
            if (hasExploded) return;
            hasExploded = true;

            // Explosion radius
            Collider[] colls = Physics.OverlapSphere(transform.position, 3f);

            foreach (Collider col in colls)
            {
                Player.m_Main.m_Score++;

                if (col.CompareTag("SmallBlock"))
                {
                    Rigidbody rb = col.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.isKinematic = false;
                        rb.linearVelocity = (col.transform.position - transform.position).normalized * 10f;
                    }
                }
            }

            // Instantiate explosion effect
            if (m_ExplodePrefab != null)
            {
                GameObject explosion = Instantiate(m_ExplodePrefab, transform.position, Quaternion.identity);
                Destroy(explosion, 4f);
            }

            Debug.Log("💥 Rocket exploded!");
            gameObject.SetActive(false);
        }
    }
}
