using UnityEngine;

public class TutorialSequence : MonoBehaviour
{
    [Header("Panels")]
    public GameObject panelWelcome;
    public GameObject panelBlue;
    public GameObject panelRed;
    public GameObject panelFinal;

    [Header("Gameplay")]
    public GameObject rocket; // assign your rocket to enable at the end

    void Start()
    {
        // ensure initial state
        panelWelcome.SetActive(true);
        panelBlue.SetActive(false);
        panelRed.SetActive(false);
        panelFinal.SetActive(false);

        if (rocket != null) rocket.SetActive(false);
    }

    // Hook these into button OnClick events:
    public void ShowBlueBlockPanel()
    {
        panelWelcome.SetActive(false);
        panelBlue.SetActive(true);
    }

    public void ShowRedBlockPanel()
    {
        panelBlue.SetActive(false);
        panelRed.SetActive(true);
    }

    public void ShowFinalPanel()
    {
        panelRed.SetActive(false);
        panelFinal.SetActive(true);
    }

    public void StartGame()
    {
        panelFinal.SetActive(false);
        // enable rocket / gameplay
        if (rocket != null) rocket.SetActive(true);
        // optionally, enable camera follow or input scripts here
    }
}
