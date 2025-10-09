using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RocketSmash
{
    public class WinUI : MonoBehaviour
    {
        [SerializeField, Space]
        private GameplayData m_GameplayData;

        public Text m_ScoreText;
        void Start()
        {
            m_ScoreText.text = "Score : " + Player.m_Main.m_Score.ToString();
        }

        void Update()
        {
        }

        public void Continue()
        {

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

}