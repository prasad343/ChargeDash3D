using UnityEngine;
using TMPro;
using System.Collections;

namespace RocketSmash
{
    public class TutorialManager : MonoBehaviour
    {
        [Header("UI References")]
        public TextMeshProUGUI tutorialText;
        public CanvasGroup tutorialCanvas;

        [Header("Audio References")]
        public AudioSource voiceAudio;
        public AudioClip welcomeVoice;
        public AudioClip blueBlockVoice;
        public AudioClip redBlockVoice;
        public AudioClip startVoice;

        private bool isTutorialActive = true;
        private Coroutine fadeCoroutine;

        void Start()
        {
            if (tutorialText == null || tutorialCanvas == null)
            {
                Debug.LogError("❌ TutorialManager: Missing UI references! Assign them in the Inspector.");
                return;
            }

            // Make sure the tutorial text is visible at the start
            tutorialCanvas.alpha = 1f;
            tutorialText.color = Color.white;

            bool isNewPlayer = PlayerPrefs.GetInt("HasPlayedBefore", 0) == 0;

            if (isNewPlayer)
            {
                Debug.Log("🆕 New Player Detected – showing tutorial!");
                StartCoroutine(PlayIntroSequence());
                PlayerPrefs.SetInt("HasPlayedBefore", 1);
            }
            else
            {
                Debug.Log("Returning Player – skipping tutorial.");
                HideTutorial();
            }
        }

        // 🧩 Automatic intro sequence
        private IEnumerator PlayIntroSequence()
        {
            // Step 1: Welcome message
            ShowMessage("Welcome to ChargeDash!\nLet's Learn how to play!");
            PlayVoice(welcomeVoice);
            yield return new WaitForSeconds(3f);

            // Step 2: Blue block tutorial
            ShowMessage("Blue blocks give +10 Energy!\nThey increase your potential difference");
            PlayVoice(blueBlockVoice);
            yield return new WaitForSeconds(3f);

            // Step 3: Red block tutorial
            ShowMessage("Red blocks drain –10 Energy!\nAvoid them to maintain your charge");
            PlayVoice(redBlockVoice);
            yield return new WaitForSeconds(3f);

            // Step 4: Game start message
            ShowMessage("Get ready to dash through the circuits!\nCollect blue, dodge red, and reach the wall");
            PlayVoice(startVoice);
            yield return new WaitForSeconds(3f);

            // Fade out and hide tutorial
            StartCoroutine(FadeOutAfterDelay());
        }

        // 💬 Display + optional fade
        public void ShowMessage(string message)
        {
            tutorialText.text = message;
            tutorialCanvas.alpha = 1f;

            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            fadeCoroutine = StartCoroutine(FadeOutAfterDelay());
        }

        private IEnumerator FadeOutAfterDelay()
        {
            yield return new WaitForSeconds(2.8f);

            float fadeDuration = 1f;
            float startAlpha = tutorialCanvas.alpha;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                tutorialCanvas.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
                yield return null;
            }

            tutorialCanvas.alpha = 0f;
        }

        // 🗣️ Play sound
        private void PlayVoice(AudioClip clip)
        {
            if (voiceAudio == null || clip == null) return;
            voiceAudio.Stop();
            voiceAudio.PlayOneShot(clip);
        }

        // ❌ Hide for returning players
        private void HideTutorial()
        {
            tutorialCanvas.alpha = 0f;
            isTutorialActive = false;
            gameObject.SetActive(false);
        }
    }
}
