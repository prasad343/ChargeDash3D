using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace RocketSmash
{
    public class Rocket : MonoBehaviour
    {
        public GameObject m_ExplodePrefab;
        public static Rocket Current;

        [HideInInspector]
        public List<Transform> m_SmallBlocks;

        [HideInInspector]
        public float m_MovementInput;

        [HideInInspector]
        public float m_Angle = 0;

        void Awake()
        {
            Current = this;
        }
        // Start is called before the first frame update
        void Start()
        {
            m_SmallBlocks = new List<Transform>();
            m_MovementInput = 0;
        }

        // Update is called once per frame
        void Update()
        {
            m_Angle += m_MovementInput * 120 * Time.deltaTime;
            m_Angle = Mathf.Clamp(m_Angle, -50, 50);
            transform.rotation = Quaternion.Euler(0, m_Angle, 0);

            Vector3 pos = transform.position + 10 * Time.deltaTime * transform.forward;
            pos.x = Mathf.Clamp(pos.x, -4.5f, 4.5f);
            transform.position = pos;
            m_MovementInput = 0;
        }

        void LateUpdate()
        {

            {
                //Explode();
            }
        }

        public void Explode()
        {
            Collider[] colls = Physics.OverlapSphere(transform.position, 3);
            foreach (Collider col in colls)
            {
                Player.m_Main.m_Score++;
                if (col.gameObject.tag == "SmallBlock")
                {
                    Rigidbody rb = col.gameObject.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.isKinematic = false;
                        Vector3 force = rb.transform.position - transform.position;
                        force.Normalize();
                        rb.linearVelocity = 10 * force;
                    }
                    //col.gameObject.SetActive(false);
                }
            }
            GameObject obj = Instantiate(m_ExplodePrefab);
            obj.transform.position = transform.position;
            Destroy(obj, 4);

            gameObject.SetActive(false);
        }
    }
}
