using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace RocketSmash
{
    public class GameControl : MonoBehaviour
    {

        public static GameControl Current;

        [HideInInspector]
        public int m_RocketCount = 10;

        public Camera m_GameplayCamera;

        [HideInInspector]
        public bool Pause = false;
        [HideInInspector]
        public int LevelScore = 0;

        [HideInInspector]
        public int m_GameState = 0;

        [SerializeField, Space]
        private GameplayData m_GameplayData;
        [SerializeField, Space]
        private Contents m_Contents;
        void Awake()
        {
            Current = this;
        }
        // Use this for initialization
        void Start()
        {

            m_GameState = 0;
        }

        // Update is called once per frame
        void Update()
        {
            switch (m_GameState)
            {
                case 0:

                    break;
            }
        }

        public void HandleLose()
        {
            StartCoroutine(Co_HandleLose());
        }

        IEnumerator Co_HandleLose()
        {
            m_GameState = 2;
            yield return new WaitForSeconds(1);

            UISystem.RemoveUI("game-ui");
            UISystem.ShowUI("lose-ui");

        }

        public void HandleWin()
        {
            StartCoroutine(Co_HandleWin());
        }

        IEnumerator Co_HandleWin()
        {
            m_GameState = 1;
            yield return new WaitForSeconds(1);
            UISystem.RemoveUI("game-ui");
            yield return new WaitForSeconds(2);
            UISystem.ShowUI("win-ui");


        }

    }
}