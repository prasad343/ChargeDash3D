using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace RocketSmash
{
    public class InGameUI : MonoBehaviour
    {
        // [SerializeField, Space]
        // private Player m_Player;
        [SerializeField, Space]
        private GameplayData m_GameplayData;
        [SerializeField, Space]
        private Contents m_Contents;
        [SerializeField, Space]
        private DataStorage m_DataStorage;

        [SerializeField]
        private Text Text_ScoreCounter;

        public Text Text_Tip_1;
        public Text Text_Tip_2;
        public static InGameUI Current;

        [HideInInspector]
        public int m_TempScore = 0;


        void Awake()
        {
            Current = this;

        }

        void Start()
        {
            //Cursor.visible = false;
           // Text_Tip_1.gameObject.SetActive(true);
            Text_Tip_2.gameObject.SetActive(false);
        }

        void Update()
        {

            if (m_TempScore < Player.m_Main.m_Score)
            {
                m_TempScore++;
            }

            Text_ScoreCounter.text = "Score : " + m_TempScore.ToString();
        }




        public void BtnPause()
        {
            //m_GameplayData.m_PowerIngameUIButton = false;
            //m_GameplayData.m_GameMode = 0;
            //GameControl.Current.PauseGame();
        }




    }
}
