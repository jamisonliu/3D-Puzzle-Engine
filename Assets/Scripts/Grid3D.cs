using System.Collections.Generic;
using UnityEngine;

public class Grid3D : MonoBehaviour
{
    // grid size
    public int width = 6;
    public int height = 12;
    public int depth = 6;

    // cell settings
    public float cellSize = 1f;
    public Vector3 origin = Vector3.zero;

    // stores blocks in the grid
    public Transform[,,] cells;

    public ScoreManager scoreManager;

    void Awake()
    {
        // make grid array
        cells = new Transform[width, height, depth];
    }

    void Start()
    {
        // find score manager
        if (scoreManager == null)
        {
            scoreManager = FindObjectOfType<ScoreManager>();
        }
    }

    public Vector3Int WorldToGrid(Vector3 worldPos)
    {
        // world to grid
        Vector3 local = (worldPos - origin) / cellSize;

        return new Vector3Int(
            Mathf.FloorToInt(local.x),
            Mathf.FloorToInt(local.y),
            Mathf.FloorToInt(local.z)
        );
    }

    public Vector3 GridToWorld(Vector3Int g)
    {
        // grid to world
        return origin + new Vector3(
            (g.x + 0.5f) * cellSize,
            (g.y + 0.5f) * cellSize,
            (g.z + 0.5f) * cellSize
        );
    }

    public bool IsInside(Vector3Int g)
    {
        // check inside grid
        return g.x >= 0 && g.x < width &&
               g.y >= 0 && g.y < height &&
               g.z >= 0 && g.z < depth;
    }

    public bool IsOccupied(Vector3Int g)
    {
        // outside counts as blocked
        if (!IsInside(g))
        {
            return true;
        }

        // check if cell has block
        return cells[g.x, g.y, g.z] != null;
    }

    public void AddPieceToGrid(Transform pieceRoot)
    {
        // add landed piece
        foreach (Transform cube in pieceRoot)
        {
            Vector3Int g = WorldToGrid(cube.position);

            if (!IsInside(g))
            {
                continue;
            }

            cube.position = GridToWorld(g);
            cells[g.x, g.y, g.z] = cube;
        }
    }

    public bool IsLayerFull(int y)
    {
        // check full layer
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                if (cells[x, y, z] == null)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public bool IsXLineFull(int y, int z)
    {
        // check x line
        for (int x = 0; x < width; x++)
        {
            if (cells[x, y, z] == null)
            {
                return false;
            }
        }

        return true;
    }

    public bool IsZLineFull(int y, int x)
    {
        // check z line
        for (int z = 0; z < depth; z++)
        {
            if (cells[x, y, z] == null)
            {
                return false;
            }
        }

        return true;
    }

    public void ClearLayer(int y)
    {
        // clear full layer
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                if (cells[x, y, z] != null)
                {
                    Destroy(cells[x, y, z].gameObject);
                    cells[x, y, z] = null;
                }
            }
        }
    }

    public void ClearBlocks(HashSet<Vector3Int> blocksToClear)
    {
        // clear selected blocks
        foreach (Vector3Int g in blocksToClear)
        {
            if (!IsInside(g))
            {
                continue;
            }

            if (cells[g.x, g.y, g.z] != null)
            {
                Destroy(cells[g.x, g.y, g.z].gameObject);
                cells[g.x, g.y, g.z] = null;
            }
        }
    }

    public void ApplyGravity()
    {
        // drop blocks down
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                int nextY = 0;

                for (int y = 0; y < height; y++)
                {
                    Transform block = cells[x, y, z];

                    if (block == null)
                    {
                        continue;
                    }

                    cells[x, y, z] = null;
                    cells[x, nextY, z] = block;

                    block.position = GridToWorld(new Vector3Int(x, nextY, z));

                    nextY++;
                }
            }
        }
    }

    public void CheckForClears()
    {
        // count clears
        int clears = 0;

        bool keepChecking = true;

        // keep checking after gravity
        while (keepChecking)
        {
            keepChecking = false;

            if (GameSettings.clearMode == ClearMode.LayersOnly)
            {
                // layer clear mode
                for (int y = 0; y < height; y++)
                {
                    if (IsLayerFull(y))
                    {
                        ClearLayer(y);
                        clears++;
                        keepChecking = true;
                    }
                }
            }
            else if (GameSettings.clearMode == ClearMode.LinesOnly)
            {
                // line clear mode
                HashSet<Vector3Int> blocksToClear = new HashSet<Vector3Int>();

                // check x lines
                for (int y = 0; y < height; y++)
                {
                    for (int z = 0; z < depth; z++)
                    {
                        if (IsXLineFull(y, z))
                        {
                            for (int x = 0; x < width; x++)
                            {
                                blocksToClear.Add(new Vector3Int(x, y, z));
                            }

                            clears++;
                        }
                    }
                }

                // check z lines
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (IsZLineFull(y, x))
                        {
                            for (int z = 0; z < depth; z++)
                            {
                                blocksToClear.Add(new Vector3Int(x, y, z));
                            }

                            clears++;
                        }
                    }
                }

                // clear all lines found
                if (blocksToClear.Count > 0)
                {
                    ClearBlocks(blocksToClear);
                    keepChecking = true;
                }
            }

            // apply gravity after clear
            if (keepChecking)
            {
                ApplyGravity();
            }
        }

        // add score
        if (clears > 0 && scoreManager != null)
        {
            scoreManager.AddLayerClearScore(clears);
        }
    }
}