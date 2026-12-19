using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCageBuilder : MonoBehaviour
{
    public Grid3D grid;
    public Camera mainCamera;

    public float normalAlpha = 0.3f;
    public float fadedAlpha = 0.05f;

    // side materials
    Material frontMat;
    Material backMat;
    Material leftMat;
    Material rightMat;
    Material topMat;
    Material bottomMat;

    void Start()
    {
        // make materials
        frontMat = MakeMat();
        backMat = MakeMat();
        leftMat = MakeMat();
        rightMat = MakeMat();
        topMat = MakeMat();
        bottomMat = MakeMat();

        // build cage
        BuildFrontFace();
        BuildBackFace();
        BuildLeftFace();
        BuildRightFace();
        BuildBottomFace();
    }

    Material MakeMat()
    {
        // white transparent material
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = new Color(1f, 1f, 1f, normalAlpha);
        return mat;
    }

    void Line(Material mat, Vector3 start, Vector3 end)
    {
        // make line
        GameObject lineObject = new GameObject("Line");
        lineObject.transform.parent = transform;

        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.material = mat;
        line.startWidth = 0.05f;
        line.endWidth = 0.05f;
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
    }

    Vector3 GridLinePoint(float x, float y, float z)
    {
        // grid to world
        return grid.origin + new Vector3(x, y, z) * grid.cellSize;
    }

    void BuildFrontFace()
    {
        // build front
        float z = 0f;

        for (int x = 0; x <= grid.width; x++)
        {
            Line(frontMat, GridLinePoint(x, 0, z), GridLinePoint(x, grid.height, z));
        }

        for (int y = 0; y <= grid.height; y++)
        {
            Line(frontMat, GridLinePoint(0, y, z), GridLinePoint(grid.width, y, z));
        }
    }

    void BuildBackFace()
    {
        // build back
        float z = grid.depth;

        for (int x = 0; x <= grid.width; x++)
        {
            Line(backMat, GridLinePoint(x, 0, z), GridLinePoint(x, grid.height, z));
        }

        for (int y = 0; y <= grid.height; y++)
        {
            Line(backMat, GridLinePoint(0, y, z), GridLinePoint(grid.width, y, z));
        }
    }

    void BuildLeftFace()
    {
        // build left
        float x = 0f;

        for (int z = 0; z <= grid.depth; z++)
        {
            Line(leftMat, GridLinePoint(x, 0, z), GridLinePoint(x, grid.height, z));
        }

        for (int y = 0; y <= grid.height; y++)
        {
            Line(leftMat, GridLinePoint(x, y, 0), GridLinePoint(x, y, grid.depth));
        }
    }

    void BuildRightFace()
    {
        // build right
        float x = grid.width;

        for (int z = 0; z <= grid.depth; z++)
        {
            Line(rightMat, GridLinePoint(x, 0, z), GridLinePoint(x, grid.height, z));
        }

        for (int y = 0; y <= grid.height; y++)
        {
            Line(rightMat, GridLinePoint(x, y, 0), GridLinePoint(x, y, grid.depth));
        }
    }

    void BuildBottomFace()
    {
        // build bottom
        float y = 0f;

        for (int x = 0; x <= grid.width; x++)
        {
            Line(bottomMat, GridLinePoint(x, y, 0), GridLinePoint(x, y, grid.depth));
        }

        for (int z = 0; z <= grid.depth; z++)
        {
            Line(bottomMat, GridLinePoint(0, y, z), GridLinePoint(grid.width, y, z));
        }
    }

    void Update()
    {
        // check refs
        if (mainCamera == null || grid == null) return;

        // grid center
        Vector3 center = grid.origin + new Vector3(
            grid.width * grid.cellSize * 0.5f,
            grid.height * grid.cellSize * 0.5f,
            grid.depth * grid.cellSize * 0.5f
        );

        // camera direction
        Vector3 camDir = (mainCamera.transform.position - center).normalized;

        // front fade
        if (camDir.z < -0.2f)
        {
            Color c = frontMat.color;
            c.a = fadedAlpha;
            frontMat.color = c;
        }
        else
        {
            Color c = frontMat.color;
            c.a = normalAlpha;
            frontMat.color = c;
        }

        // back fade
        if (camDir.z > 0.2f)
        {
            Color c = backMat.color;
            c.a = fadedAlpha;
            backMat.color = c;
        }
        else
        {
            Color c = backMat.color;
            c.a = normalAlpha;
            backMat.color = c;
        }

        // left fade
        if (camDir.x < -0.2f)
        {
            Color c = leftMat.color;
            c.a = fadedAlpha;
            leftMat.color = c;
        }
        else
        {
            Color c = leftMat.color;
            c.a = normalAlpha;
            leftMat.color = c;
        }

        // right fade
        if (camDir.x > 0.2f)
        {
            Color c = rightMat.color;
            c.a = fadedAlpha;
            rightMat.color = c;
        }
        else
        {
            Color c = rightMat.color;
            c.a = normalAlpha;
            rightMat.color = c;
        }

        // top fade
        if (camDir.y > 0.2f)
        {
            Color c = topMat.color;
            c.a = fadedAlpha;
            topMat.color = c;
        }
        else
        {
            Color c = topMat.color;
            c.a = normalAlpha;
            topMat.color = c;
        }

        // bottom fade
        if (camDir.y < -0.2f)
        {
            Color c = bottomMat.color;
            c.a = fadedAlpha;
            bottomMat.color = c;
        }
        else
        {
            Color c = bottomMat.color;
            c.a = normalAlpha;
            bottomMat.color = c;
        }
    }
}