using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Spawner : MonoBehaviour
{
    public Grid3D grid;
    public GameObject[] piecePrefabs;
    public Vector3Int spawnPos = new Vector3Int(3, 11, 3);
    public HoldManager holdManager;
    public NextDisplay nextDisplay;
    public Camera mainCamera;

    List<int> bag = new List<int>();
    List<int> upcomingQueue = new List<int>();

    void Start()
    {
        mainCamera = Camera.main;
        Time.timeScale = 1f;
        FillQueue();
        SpawnBlock();
    }

    List<int> GetAllowedPieceIndices()
    {
        List<int> allowedPieces = new List<int>();

        if (GameSettings.spawnI) allowedPieces.Add(0);
        if (GameSettings.spawnJ) allowedPieces.Add(1);
        if (GameSettings.spawnL) allowedPieces.Add(2);
        if (GameSettings.spawnO) allowedPieces.Add(3);
        if (GameSettings.spawnS) allowedPieces.Add(4);
        if (GameSettings.spawnT) allowedPieces.Add(5);
        if (GameSettings.spawnZ) allowedPieces.Add(6);

        if (allowedPieces.Count == 0)
        {
            for (int i = 0; i < piecePrefabs.Length; i++)
                allowedPieces.Add(i);
        }

        return allowedPieces;
    }

    void FillBag()
    {
        bag = GetAllowedPieceIndices();
        bag = bag.OrderBy(x => Random.value).ToList();
    }

    void FillQueue()
    {
        while (upcomingQueue.Count < 6)
        {
            if (bag.Count == 0) FillBag();
            upcomingQueue.Add(bag[0]);
            bag.RemoveAt(0);
        }
    }

    public List<int> GetNextPieceIndices(int count)
    {
        List<int> result = new List<int>();
        for (int i = 0; i < count && i < upcomingQueue.Count; i++)
            result.Add(upcomingQueue[i]);
        return result;
    }

    public void SpawnBlock()
    {
        FillQueue();

        int pieceIndex = upcomingQueue[0];
        upcomingQueue.RemoveAt(0);

        SpawnPrefab(piecePrefabs[pieceIndex], pieceIndex);

        FillQueue();
        UpdateNextDisplay();
    }

    public void SpawnSpecificBlock(int index)
    {
        SpawnPrefab(piecePrefabs[index], index);
        UpdateNextDisplay();
    }

    void SpawnPrefab(GameObject prefab, int index)
    {
        Vector3 worldPos = grid.GridToWorld(spawnPos);

        if (grid.IsOccupied(spawnPos))
        {
            ShowGameOver();
            Debug.Log("GAME OVER");
            return;
        }

        Quaternion spawnRotation = GetSnappedCameraRotation();
        GameObject newPiece = Instantiate(prefab, worldPos, spawnRotation);

        BlockMover mover = newPiece.GetComponent<BlockMover>();
        mover.grid = grid;
        mover.spawner = this;
        mover.holdManager = holdManager;
        mover.pieceIndex = index;
        mover.mainCamera = mainCamera;
    }

    void ShowGameOver()
    {
        ScoreManager sm = FindObjectOfType<ScoreManager>();
        GameSettings.finalScore = sm != null ? sm.score : 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }

    Quaternion GetSnappedCameraRotation()
    {
        Vector3 camForward = mainCamera.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 snappedDir;
        if (Mathf.Abs(camForward.x) > Mathf.Abs(camForward.z))
            snappedDir = new Vector3(Mathf.Sign(camForward.x), 0f, 0f);
        else
            snappedDir = new Vector3(0f, 0f, Mathf.Sign(camForward.z));

        return Quaternion.LookRotation(snappedDir, Vector3.up);
    }

    void UpdateNextDisplay()
    {
        if (nextDisplay != null)
            nextDisplay.UpdateDisplay(GetNextPieceIndices(5));
    }
}