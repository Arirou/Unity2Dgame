using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] characterPrefabs;
    public Transform spawnPoint;

    private GameObject currentPlayer;

    void Start()
    {
        int selectedCharacter = PlayerPrefs.GetInt("SelectedCharacter", 0);
        currentPlayer = Instantiate(characterPrefabs[selectedCharacter], spawnPoint.position, Quaternion.identity);

        CameraFollow cameraFollow = Camera.main.GetComponent<CameraFollow>();

        if (cameraFollow != null)
        {
            cameraFollow.target = currentPlayer.transform;
        }
    }

    public GameObject GetPlayer()
    {
        return currentPlayer;
    }
}