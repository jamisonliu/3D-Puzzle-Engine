using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockMover : MonoBehaviour
{
    public Grid3D grid;
    public Spawner spawner;

    public float fallInterval = 0.6f;
    public float softDropInterval = 0.06f;

    // fall timer
    float fallTimer = 0f;

    public float lockDelay = 0.5f;

    // lock timer
    float lockTimer = 0f;

    // touching ground check
    bool touchingGround = false;

    public int maxGroundMoves = 10;

    // ground move count
    int groundMoveCount = 0;

    public HoldManager holdManager;
    public int pieceIndex;
    public Camera mainCamera;

    public ScoreManager scoreManager;

    // ghost piece object
    GameObject ghostPiece;

    // wall kick positions
    Vector3Int[] wallKickOffsets = new Vector3Int[]
    {
        new Vector3Int(0, 0, 0),

        new Vector3Int(1, 0, 0),
        new Vector3Int(-1, 0, 0),

        new Vector3Int(0, 0, 1),
        new Vector3Int(0, 0, -1),

        new Vector3Int(2, 0, 0),
        new Vector3Int(-2, 0, 0),

        new Vector3Int(0, 0, 2),
        new Vector3Int(0, 0, -2),

        new Vector3Int(1, 0, 1),
        new Vector3Int(1, 0, -1),
        new Vector3Int(-1, 0, 1),
        new Vector3Int(-1, 0, -1),

        new Vector3Int(0, 1, 0)
    };

    void Start()
    {
        // setup camera
        mainCamera = Camera.main;

        // find score manager
        if (scoreManager == null)
        {
            scoreManager = FindObjectOfType<ScoreManager>();
        }

        // snap to grid
        Vector3Int g = grid.WorldToGrid(transform.position);
        transform.position = grid.GridToWorld(g);

        // make ghost
        SpawnGhost();
    }

    void Update()
    {
        // stop controls in free cam
        if (GameState.isFreeCam) return;

        // move left
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            TryMove(GetCameraRelativeDir(Vector3.left));
        }

        // move right
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            TryMove(GetCameraRelativeDir(Vector3.right));
        }

        // move forward
        if (Input.GetKeyDown(KeyCode.W))
        {
            TryMove(GetCameraRelativeDir(Vector3.forward));
        }

        // move back
        if (Input.GetKeyDown(KeyCode.S))
        {
            TryMove(GetCameraRelativeDir(Vector3.back));
        }

        // rotate one way
        if (Input.GetKeyDown(KeyCode.Z))
        {
            TryRotate(GetCameraRelativeAxis(Vector3.forward), 90);
        }

        // rotate other way
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            TryRotate(GetCameraRelativeAxis(Vector3.forward), -90);
        }

        // hard drop
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (scoreManager != null)
            {
                scoreManager.AddHardDropScore();
            }

            HardDrop();
        }

        // 180 rotate
        if (Input.GetKeyDown(KeyCode.RightShift))
        {
            TryRotate(Vector3.forward, 180);
        }

        // hold piece
        if (Input.GetKeyDown(KeyCode.C) && !GameState.isFreeCam)
        {
            int result = holdManager.HoldPiece(pieceIndex);

            // already held
            if (result == -2)
            {
                return;
            }

            // hold was empty
            if (result == -1)
            {
                spawner.SpawnBlock();
            }
            else
            {
                spawner.SpawnSpecificBlock(result);
            }

            DestroyGhost();
            Destroy(gameObject);
            return;
        }

        // normal fall speed
        float currentInterval = fallInterval;

        // soft drop speed
        if (Input.GetKey(KeyCode.DownArrow))
        {
            currentInterval = softDropInterval;
        }

        // count time
        fallTimer += Time.deltaTime;

        // fall when timer is ready
        if (fallTimer >= currentInterval)
        {
            fallTimer = 0f;

            bool movedDown = TryMove(new Vector3Int(0, -1, 0));

            // soft drop score
            if (movedDown && Input.GetKey(KeyCode.DownArrow))
            {
                if (scoreManager != null)
                {
                    scoreManager.AddSoftDropScore();
                }
            }

            // hit ground
            if (movedDown == false)
            {
                if (touchingGround == false)
                {
                    touchingGround = true;
                    lockTimer = 0f;
                    groundMoveCount = 0;
                }
            }
            else
            {
                touchingGround = false;
                lockTimer = 0f;
                groundMoveCount = 0;
            }
        }

        // lock delay
        if (touchingGround == true)
        {
            if (groundMoveCount >= maxGroundMoves)
            {
                LockBlock();
                return;
            }

            lockTimer += Time.deltaTime;

            if (lockTimer >= lockDelay)
            {
                LockBlock();
            }
        }

        // update ghost
        UpdateGhost();
    }

    void SpawnGhost()
    {
        // create ghost holder
        ghostPiece = new GameObject("GhostPiece");

        foreach (Transform child in transform)
        {
            // make ghost cube
            GameObject ghostCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ghostCube.transform.parent = ghostPiece.transform;
            ghostCube.transform.localScale = child.localScale;

            // make transparent
            Renderer r = ghostCube.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = new Color(1f, 1f, 1f, 0.2f);
            r.material = mat;

            // remove collider
            Destroy(ghostCube.GetComponent<Collider>());
        }
    }

    void UpdateGhost()
    {
        // no ghost check
        if (ghostPiece == null) return;

        int drop = 0;

        // find drop distance
        while (true)
        {
            bool canDrop = true;

            foreach (Transform child in transform)
            {
                Vector3Int g = grid.WorldToGrid(child.position) + new Vector3Int(0, -(drop + 1), 0);

                if (!grid.IsInside(g) || grid.IsOccupied(g))
                {
                    canDrop = false;
                    break;
                }
            }

            if (!canDrop) break;

            drop++;
        }

        // hide if no drop
        ghostPiece.SetActive(drop > 0);

        int i = 0;

        // move ghost cubes
        foreach (Transform child in transform)
        {
            ghostPiece.transform.GetChild(i).position = child.position + Vector3.down * drop * grid.cellSize;
            i++;
        }
    }

    void DestroyGhost()
    {
        // delete ghost
        if (ghostPiece != null)
        {
            Destroy(ghostPiece);
        }
    }

    bool TryMove(Vector3Int dir)
    {
        // grid check
        if (grid == null)
        {
            return false;
        }

        // check each cube
        foreach (Transform child in transform)
        {
            Vector3Int current = grid.WorldToGrid(child.position);
            Vector3Int next = current + dir;

            if (grid.IsInside(next) == false)
            {
                return false;
            }

            if (grid.IsOccupied(next) == true)
            {
                return false;
            }
        }

        // move piece
        transform.position += (Vector3)dir * grid.cellSize;

        // count ground moves
        if (touchingGround == true)
        {
            groundMoveCount++;
        }

        // reset lock timer
        lockTimer = 0f;

        return true;
    }

    bool IsCurrentPositionValid()
    {
        // check current position
        foreach (Transform child in transform)
        {
            Vector3Int g = grid.WorldToGrid(child.position);

            if (grid.IsInside(g) == false || grid.IsOccupied(g) == true)
            {
                return false;
            }
        }

        return true;
    }

    bool TryRotate(Vector3 axis, float angle)
    {
        // save position
        Vector3 originalPosition = transform.position;

        // rotate piece
        transform.RotateAround(transform.position, axis, angle);

        // try wall kicks
        foreach (Vector3Int kick in wallKickOffsets)
        {
            transform.position = originalPosition + (Vector3)kick * grid.cellSize;

            if (IsCurrentPositionValid())
            {
                if (touchingGround == true)
                {
                    groundMoveCount++;
                }

                lockTimer = 0f;
                return true;
            }
        }

        // undo rotate
        transform.position = originalPosition;
        transform.RotateAround(transform.position, axis, -angle);

        return false;
    }

    void HardDrop()
    {
        // drop until blocked
        while (TryMove(new Vector3Int(0, -1, 0)))
        {
        }

        LockBlock();
    }

    void LockBlock()
    {
        // lock cubes into grid
        foreach (Transform child in transform)
        {
            Vector3Int pos = grid.WorldToGrid(child.position);

            if (grid.IsInside(pos))
            {
                child.position = grid.GridToWorld(pos);
                grid.cells[pos.x, pos.y, pos.z] = child;
            }
        }

        // reset hold
        holdManager.ResetUsed();

        // check clears
        grid.CheckForClears();

        // spawn next
        spawner.SpawnBlock();

        // cleanup
        DestroyGhost();
        Destroy(this);
    }

    Vector3 GetSnappedCamForward()
    {
        // get camera forward
        Vector3 camForward = mainCamera.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        // compare directions
        float dot_forward = Vector3.Dot(camForward, Vector3.forward);
        float dot_back = Vector3.Dot(camForward, Vector3.back);
        float dot_right = Vector3.Dot(camForward, Vector3.right);
        float dot_left = Vector3.Dot(camForward, Vector3.left);

        float biggest = Mathf.Max(dot_forward, dot_back, dot_right, dot_left);

        // return closest direction
        if (biggest == dot_forward) return Vector3.forward;
        if (biggest == dot_back) return Vector3.back;
        if (biggest == dot_right) return Vector3.right;

        return Vector3.left;
    }

    Vector3Int GetCameraRelativeDir(Vector3 inputDir)
    {
        // camera based movement
        Vector3 camForward = GetSnappedCamForward();
        Vector3 camRight = new Vector3(camForward.z, 0, -camForward.x);

        Vector3 worldDir = camRight * inputDir.x + camForward * inputDir.z;

        // return grid direction
        if (Mathf.Abs(worldDir.x) >= Mathf.Abs(worldDir.z))
        {
            return new Vector3Int((int)Mathf.Sign(worldDir.x), 0, 0);
        }
        else
        {
            return new Vector3Int(0, 0, (int)Mathf.Sign(worldDir.z));
        }
    }

    Vector3 GetCameraRelativeAxis(Vector3 localAxis)
    {
        // camera based rotate axis
        Vector3 camForward = GetSnappedCamForward();
        Vector3 camRight = new Vector3(camForward.z, 0, -camForward.x);

        Vector3 raw;

        if (localAxis == Vector3.forward || localAxis == Vector3.back)
        {
            raw = camForward * localAxis.z;
        }
        else if (localAxis == Vector3.right || localAxis == Vector3.left)
        {
            raw = camRight * localAxis.x;
        }
        else
        {
            raw = localAxis;
        }

        // snap axis
        if (Mathf.Abs(raw.x) >= Mathf.Abs(raw.z))
        {
            return new Vector3(Mathf.Sign(raw.x), 0, 0);
        }
        else
        {
            return new Vector3(0, 0, Mathf.Sign(raw.z));
        }
    }
}