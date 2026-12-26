using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TileGrid : MonoBehaviour
{
    public TileRow[] rows { get; private set; }
    public TileCell[] cells { get; private set; }

    public int columns = 5;
    public int rowsi = 8;
    public Transform[] allCells;

    public int Size => cells.Length;
    public int Height => rows.Length;
    public int Width => Size / Height;
    public int checkNum;

    private void Awake()
    {
        rows = GetComponentsInChildren<TileRow>();
        cells = GetComponentsInChildren<TileCell>();

        for (int i = 0; i < cells.Length; i++) {
            cells[i].coordinates = new Vector2Int(i % Width, i / Width);
        }
    }

    private void Start()
    {
        StartCoroutine(tempCC());
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(tempC());
        }
    }
    public IEnumerator tempCC()
    {
        yield return new WaitForSeconds(0.2f);
        StartCoroutine(tempC());
    }

    public IEnumerator tempCCC()
    {
        yield return new WaitForSeconds(0.4f);
        StartCoroutine(tempC());
    }

    public IEnumerator tempC()
    {
        yield return new WaitForSeconds(0.1f);
        List<Transform> tempList1 = gameObject.transform.parent.GetComponent<TileBoard>().tilesT;

        for (int j=0; j<tempList1.Count; j++)
        {
            tempList1[j].GetComponent<DraggableItem>().topElement = false;
        }

        List<Transform> tempList = topMostElement2(8, allCells);
        for (int i = 0; i < tempList.Count; i++)
        {
            tempList[i].GetComponent<DraggableItem>().topElement = true;
        }
    }

    private List<Transform> topMostElement2(int numColumns, Transform[] transformsArray)
    {
        List<Transform> topMostElements = new List<Transform>();

        bool validRowCheck = false;
        bool[] checkRow = new bool[columns];

        for (int row = 0; row < rowsi; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                int index = col + row * columns;
                if (!validRowCheck)
                {
                    if (allCells[index].GetComponent<TileCell>().Occupied)
                    {
                        validRowCheck = true;
                        checkRow[col] = true;
                        topMostElements.Add(allCells[index].GetComponent<TileCell>().tile.transform);
                    }                    
                }
                else
                {
                    if (allCells[index].GetComponent<TileCell>().Occupied)
                    {
                        if (checkRow[col])
                        {
                            continue;
                        }
                        checkRow[col] = true;
                        topMostElements.Add(allCells[index].GetComponent<TileCell>().tile.transform);
                    }                    
                }
            }
        }
        return topMostElements;
    }


    private Transform checkEqual(Transform given, List<Transform> arr)
    {
        for (int i = 0; i < arr.Count; i++)
        {
            if (arr[i] == given)
            {
                return arr[i];
            }
        }
        return null;
    }


    public TileCell GetCell(Vector2Int coordinates)
    {
        return GetCell(coordinates.x, coordinates.y);
    }

    public TileCell GetCell(int x, int y)
    {
        if (x >= 0 && x < Width && y >= 0 && y < Height) {
            return rows[y].cells[x];
        } else {
            return null;
        }
    }

    public TileCell GetAdjacentCell(TileCell cell, Vector2Int direction)
    {
        Vector2Int coordinates = cell.coordinates;
        coordinates.x += direction.x;
        coordinates.y -= direction.y;

        return GetCell(coordinates);
    }

    public TileCell GetRandomEmptyCell()
    {
        int index = Random.Range(0, cells.Length);

            int startingIndex = index;

            while (cells[index].Occupied)
            {
                index++;

                if (index >= cells.Length)
                {
                    index = 0;
                }

                // all cells are occupied
                if (index == startingIndex)
                {
                    return null;
                }
            }   

        return cells[index];
    }


    public TileCell GetRandomEmptyCellNew()
    {
        int index = Random.Range(0, cells.Length);

        int startingIndex = index;

        while (IsCellOccupied(cells[index], this.gameObject.transform.parent.GetComponent<TileBoard>().tiles))
        {
            index++;

            if (index >= cells.Length)
            {
                index = 0;
            }

            // All cells are occupied
            if (index == startingIndex)
            {
                return null;
            }
        }
        return cells[index];
    }

    private bool IsCellOccupied(TileCell cell, List<Tile> tiles)
    {
        foreach (Tile tile in tiles)
        {
            if (tile != null && cell != null && tile.gameObject.transform.position == cell.transform.position)
            {
                // Cell is occupied
                return true;
            }
        }

        // Cell is not occupied
        return false;
    }

}
