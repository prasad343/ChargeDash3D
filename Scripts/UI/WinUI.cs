using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RocketSmash
{
    public class WinUI : MonoBehaviour
    {
        [SerializeField, Space]
        private GameplayData m_GameplayData;

        [Header("UI References")]
        public Text m_ScoreText;
        public Text m_EnergyText;

        [Header("API")]
        public string playerName = "Siddhi"; // You can change this or make input UI later

        void Start()
        {
            // --- Calculate Score ---
            int finalScore = (Player.m_Main != null) ? Player.m_Main.m_Score : 0;
            m_ScoreText.text = "🏆 Score : " + finalScore;

            // --- Calculate Energy ---
            int finalEnergy = 0;

            if (BatteryUI.Instance != null)
            {
                finalEnergy = BatteryUI.Instance.totalEnergy;
            }
            else if (Player.m_Main != null)
            {
                finalEnergy = Player.m_Main.m_CurrentEnergy;
            }

            m_EnergyText.text = "⚡ Energy : " + finalEnergy;

            // --- Send to Backend API ---
            SaveToAPI(finalScore, finalEnergy);
        }

        private void SaveToAPI(int score, int energy)
        {
            SaveScoreAPI api = FindAnyObjectByType<SaveScoreAPI>();

            if (api != null)
            {
                api.SendScore(playerName, score, energy);
                Debug.Log("📡 Sending score to API...");
            }
            else
            {
                Debug.LogError("❌ SaveScoreAPI object not found in scene!");
            }
        }

        public void Continue()
        {
            // Restart scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
