// Full BlockWall.cs (drop-in replacement)
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RocketSmash
{
    public enum WallType { Blue, Red }

    public class BlockWall : MonoBehaviour
    {
        [HideInInspector]
        public bool m_ActivatedBlocks = false;
        public bool m_IsFinalBlock = false;

        [Header("Energy Settings")]
        public WallType wallType = WallType.Blue; // set in Inspector
        public int energyPerTarget = 10;          // energy gained/lost per block hit
        public int maxEnergy = 200;               // cap for battery display

        void Start()
        {
            m_ActivatedBlocks = false;
        }

        void Update()
        {
            if (!m_ActivatedBlocks)
            {
                if (Player.m_Main.m_CurrentRocket != null)
                {
                    float distance = Mathf.Abs(transform.position.z - Player.m_Main.m_CurrentRocket.transform.position.z);
                    if (distance <= 1)
                    {
                        if (m_IsFinalBlock)
                        {
                            Player.m_Main.m_CurrentRocket.Explode();
                            Player.m_Main.StopCamera();

                            // Final summary: derive a final totalEnergy from current score (optional)
                            int targetsDestroyed = Player.m_Main.m_Score;
                            int totalEnergy = targetsDestroyed * energyPerTarget;
                            totalEnergy = Mathf.Clamp(totalEnergy, -maxEnergy, maxEnergy);

                            if (BatteryUI.Instance != null)
                            {
                                // Force the final values into the UI and show final screen
                                BatteryUI.Instance.UpdateBattery(totalEnergy, maxEnergy, targetsDestroyed);
                                BatteryUI.Instance.ShowFinalBattery();
                            }

                            GameControl.Current.HandleWin();
                        }
                        else
                        {
                            EnableBlocks();
                            ApplyEnergy(); // apply red/blue energy change for this wall
                        }

                        m_ActivatedBlocks = true;
                    }
                }
            }
        }

        public void EnableBlocks()
        {
            if (ExplosionSettings.Instance == null) return; // Safety check

            Rigidbody[] m_Blocks = GetComponentsInChildren<Rigidbody>();
            Vector3 explosionPosition = transform.position;

            float explosionForce = ExplosionSettings.Instance.m_ExplosionForce;
            float explosionRadius = ExplosionSettings.Instance.m_ExplosionRadius;
            float randomness = ExplosionSettings.Instance.m_Randomness;

            foreach (Rigidbody block in m_Blocks)
            {
                block.isKinematic = false;
                Vector3 randomDirection = Random.insideUnitSphere * randomness;
                block.AddExplosionForce(explosionForce, explosionPosition + randomDirection, explosionRadius, 1.0f, ForceMode.Impulse);
            }

            Player.m_Main.m_Score += m_Blocks.Length;
        }

        // ---- Implemented ApplyEnergy (no NotImplementedException) ----
        void ApplyEnergy()
        {
            // energy change is positive for blue walls, negative for red
            int change = (wallType == WallType.Blue) ? +energyPerTarget : -energyPerTarget;

            // Send change to UI manager (if present)
            if (BatteryUI.Instance != null)
            {
                BatteryUI.Instance.UpdateEnergy(change);
            }
            else
            {
                // Safe fallback : log if the UI manager isn't in the scene
                //Debug.LogWarning($"BatteryUI.Instance is null. Energy change {change} not applied to UI. Make sure BatteryUI is present in scene.");
            }

            // Optional: you could also track a game-global energy variable on Player or GameControl if needed.
        }
    }
}
