using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

[System.Serializable]
public class ScorePayload
{
    public string player_name;
    public int score;
    public int energy;
}

public class SaveScoreAPI : MonoBehaviour
{
    private string apiUrl = "http://192.168.1.12:8000/save-score";

    public void SendScore(string name, int score, int energy)
    {
        ScorePayload payload = new ScorePayload
        {
            player_name = name,
            score = score,
            energy = energy
        };

        string jsonData = JsonUtility.ToJson(payload);

        StartCoroutine(PostRequest(apiUrl, jsonData));
    }

    IEnumerator PostRequest(string url, string json)
    {
        UnityWebRequest request = new UnityWebRequest(url, "POST");

        byte[] jsonBytes = System.Text.Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(jsonBytes);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Score saved successfully → " + request.downloadHandler.text);
        }
        else
        {
            Debug.LogError("ERROR while saving score: " + request.error);
        }
    }
}
