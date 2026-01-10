using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace RocketSmash
{
    public class Player : MonoBehaviour
    {
        public GameObject m_RocketPrefab;
        public GameObject m_FireEffectPrefab;
        [HideInInspector]
        public Rocket m_CurrentRocket;

        [HideInInspector]
        public bool m_RocketFired;

        public Transform m_FirePoint;
        public Transform m_CameraTransform;
        [HideInInspector]
        public bool m_CameraChaseRocket = true;

        public static Player m_Main;
        [HideInInspector]
        public int m_Score = 0;
        internal int m_CurrentEnergy;

        private void Awake()
        {
            m_Main = this;
        }
        // Start is called before the first frame update
        void Start()
        {
            m_CameraChaseRocket = true;
            m_Score = 0;
        }

        // Update is called once per frame
        void Update()
        {
            if (!m_RocketFired)
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    //  InGameUI.Current.Text_Tip_1.gameObject.SetActive(false);
                    //  InGameUI.Current.Text_Tip_2.gameObject.SetActive(true);
                    m_RocketFired = true;

                    GameObject obj = Instantiate(m_RocketPrefab);
                    obj.transform.position = m_FirePoint.position;
                    obj.transform.rotation = Quaternion.identity;
                    m_CurrentRocket = obj.GetComponent<Rocket>();

                    obj = Instantiate(m_FireEffectPrefab);
                    obj.transform.position = m_FirePoint.position;
                    Destroy(obj, 4);
                }
            }
            else
            {
                if (m_CurrentRocket != null)
                {
                    float dir = 0;

                    if (Input.GetKey(KeyCode.LeftArrow))
                    {
                        dir = -1;
                    }
                    else if (Input.GetKey(KeyCode.RightArrow))
                    {
                        dir = 1;
                    }

                    m_CurrentRocket.m_MovementInput = dir;
                }
                else
                {
                    m_RocketFired = false;
                }
            }
        }

        public void StopCamera()
        {
            m_CameraChaseRocket = false;
        }

        void LateUpdate()
        {
            if (m_CameraChaseRocket)
            {
                if (m_RocketFired && m_CurrentRocket != null)
                {
                    Vector3 pos = m_CurrentRocket.transform.position;
                    pos.x = .5f * pos.x;
                    m_CameraTransform.position = Vector3.Lerp(m_CameraTransform.position, pos + new Vector3(0, 4, -6), 5 * Time.deltaTime);
                    m_CameraTransform.rotation = Quaternion.Euler(20, 0, 0);

                }
            }
        }
    }
}