using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, ISaveManager {
    public static GameManager instance;
    [SerializeField] private CheckPoint[] checkPoints;
    [SerializeField] private string closestCheckpointID;
    private void Awake() {
        if (instance != null) {
            Destroy(instance.gameObject);
        }
        else {
            instance = this;
        }
        checkPoints = FindObjectsOfType<CheckPoint>();
    }
    private void Start() {
    }
    public void Update() {
        if (Input.GetKeyDown(KeyCode.P)) {
            RestartScene();
        }//test
    }

    public void RestartScene() {
        SaveManager.instance.SaveGame();
        SceneManager.UnloadSceneAsync("MainScene");
        StartCoroutine(ReloadGameScene());
    }

    IEnumerator ReloadGameScene() {
        while (SceneManager.GetSceneByName("MainScene").isLoaded)
            yield return null;
        AsyncOperation op = SceneManager.LoadSceneAsync("MainScene", LoadSceneMode.Additive);
        yield return op;
        SaveManager.instance.LoadGame();
        Debug.Log("Scene reloaded,load game");
    }

    public void LoadData(GameData _data) {
        foreach (KeyValuePair<string, bool> pair in _data.checkpoints) {
            foreach (CheckPoint checkPoint in checkPoints) {
                if (checkPoint.checkPointID == pair.Key && pair.Value == true) {
                    checkPoint.ActivateCheckpoint();
                }
            }
        }
        closestCheckpointID = _data.closestCheckpointID;
        Invoke("PlacePlayerAtClosestCheckpoint",.1f);
    }

    private void PlacePlayerAtClosestCheckpoint() {
        Debug.Log("Placing player at closest checkpoint: " + closestCheckpointID);
        foreach (CheckPoint checkPoint in checkPoints) {
            if (closestCheckpointID == checkPoint.checkPointID) {
                PlayerManager.instance.player.transform.position = checkPoint.transform.position;
            }
        }
    }

    public void SaveData(ref GameData _data) {
        _data.checkpoints.Clear();
        _data.closestCheckpointID = FindClosestCheckpoint().checkPointID;
        Debug.Log("Saving closest checkpoint: " + _data.closestCheckpointID);
        foreach (CheckPoint checkpoint in checkPoints) {
            _data.checkpoints.Add(checkpoint.checkPointID, checkpoint.activationStatus);
        }
    }
    private CheckPoint FindClosestCheckpoint() {
        float closestDistance = Mathf.Infinity;
        CheckPoint closestCheckpoint = null;
        foreach (CheckPoint checkPoint in checkPoints) {
            float distanceToCheckpoint = Vector2.Distance(PlayerManager.instance.player.transform.position, checkPoint.transform.position);
            if (distanceToCheckpoint < closestDistance && checkPoint.activationStatus == true) {
                closestDistance = distanceToCheckpoint;
                closestCheckpoint = checkPoint;
            }
        }
        return closestCheckpoint;
    }
}
