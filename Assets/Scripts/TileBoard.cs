using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.UI;

public class TileBoard : MonoBehaviour
{
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private TileState[] tileStates;

    private TileGrid grid;
    public List<Tile> tiles;
    public List<Transform> tilesT;
    private bool waiting;

    public AudioSource success;
    public AudioSource fail;

    private void Awake()
    {
        grid = GetComponentInChildren<TileGrid>();
        tiles = new List<Tile>(16);
        tilesT = new List<Transform>(16);
    }

    private void Start()
    {
        //GameManager.Instance.NewGame();
    }

    private void FixedUpdate()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            GetTopRowCells();
        }
    }


    IEnumerator repeatCheck()
    {
        yield return new WaitForSeconds(1f);
        

    }

    public void ClearBoard()
    {
        foreach (var cell in grid.cells) {
            cell.tile = null;
        }

        foreach (var tile in tiles) {
            Destroy(tile.gameObject);
        }

        tiles.Clear();

        foreach (var tile in tilesT)
        {
            Destroy(tile.gameObject);
        }

        tilesT.Clear();
    }

    public void CreateTile()
    {
        Tile tile = Instantiate(tilePrefab, grid.transform);
        tile.SetState(tileStates[0]);
        tile.Spawn(grid.GetRandomEmptyCell());
        tiles.Add(tile);
        tilesT.Add(tile.transform);
    }

    public void CreateTileNew()
    {
        Tile tile = Instantiate(tilePrefab, grid.transform);
        tile.SetState(tileStates[0]);
        tile.Spawn(grid.GetRandomEmptyCellNew());
        tiles.Add(tile);
        tilesT.Add(tile.transform);
    }

    public void CreateTileNewRow(int x)
    {
        int temp = Random.Range(0, 9);
        Tile tile = Instantiate(tilePrefab, grid.transform);
        tile.SetState(tileStates[temp]);
        tile.Spawn(grid.cells[x]);
        tiles.Add(tile);
        tilesT.Add(tile.transform);
    }

    //public void CreateTileC()
    //{
    //    if()
    //    {
    //        Tile tile = Instantiate(tilePrefab, grid.transform);
    //        tile.SetState(tileStates[0]);
    //        tile.Spawn(grid.GetRandomEmptyCell());
    //        tiles.Add(tile);
    //        tilesT.Add(tile.transform);
    //    }

    //}

    private void Update()
    {
        if (!waiting)
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) {
                Move(Vector2Int.up, 0, 1, 1, 1);
            } else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) {
                Move(Vector2Int.left, 1, 1, 0, 1);
            } else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) {
                Move(Vector2Int.down, 0, 1, grid.Height - 2, -1);
            } else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) {
                Move(Vector2Int.right, grid.Width - 2, -1, 0, 1);
            }
        }
    }

    private void Move(Vector2Int direction, int startX, int incrementX, int startY, int incrementY)
    {
        bool changed = false;

        for (int x = startX; x >= 0 && x < grid.Width; x += incrementX)
        {
            for (int y = startY; y >= 0 && y < grid.Height; y += incrementY)
            {
                TileCell cell = grid.GetCell(x, y);

                if (cell.Occupied) {
                    changed |= MoveTile(cell.tile, direction);
                }
            }
        }

        if (changed) {
            StartCoroutine(WaitForChanges());
        }
    }

    private bool MoveTile(Tile tile, Vector2Int direction)
    {
        TileCell newCell = null;
        TileCell adjacent = grid.GetAdjacentCell(tile.cell, direction);

        while (adjacent != null)
        {
            if (adjacent.Occupied)
            {
                if (CanMerge(tile, adjacent.tile))
                {
                    MergeTiles(tile, adjacent.tile);
                    return true;
                }

                break;
            }

            newCell = adjacent;
            adjacent = grid.GetAdjacentCell(adjacent, direction);
        }

        if (newCell != null)
        {
            tile.MoveTo(newCell);
            return true;
        }

        return false;
    }

    private bool CanMerge(Tile a, Tile b)
    {
        return a.state == b.state && !b.locked;
    }

    public void MergeTiles(Tile a, Tile b)
    {
        tiles.Remove(a);
        tilesT.Remove(a.transform);
        a.Merge(b.cell);

        int index = Mathf.Clamp(IndexOf(b.state) + 1, 0, tileStates.Length - 1);
        TileState newState = tileStates[index];

        b.SetState(newState);
        GameManager.Instance.IncreaseScore(newState.number);
    }

    private int IndexOf(TileState state)
    {
        for (int i = 0; i < tileStates.Length; i++)
        {
            if (state == tileStates[i]) {
                return i;
            }
        }

        return -1;
    }

    private IEnumerator WaitForChanges()
    {
        waiting = true;

        yield return new WaitForSeconds(0.1f);

        waiting = false;

        foreach (var tile in tiles) {
            tile.locked = false;
        }

        if (tiles.Count != grid.Size) {
            //CreateTile();
        }

        if (CheckForGameOver()) {
            GameManager.Instance.GameOver();
        }
    }

    public bool CheckForGameOver()
    {
        if (tiles.Count != grid.Size) {
            return false;
        }

        foreach (var tile in tiles)
        {
            TileCell up = grid.GetAdjacentCell(tile.cell, Vector2Int.up);
            TileCell down = grid.GetAdjacentCell(tile.cell, Vector2Int.down);
            TileCell left = grid.GetAdjacentCell(tile.cell, Vector2Int.left);
            TileCell right = grid.GetAdjacentCell(tile.cell, Vector2Int.right);

            if (up != null && CanMerge(tile, up.tile)) {
                return false;
            }

            if (down != null && CanMerge(tile, down.tile)) {
                return false;
            }

            if (left != null && CanMerge(tile, left.tile)) {
                return false;
            }

            if (right != null && CanMerge(tile, right.tile)) {
                return false;
            }
        }

        return true;
    }


    public void AddNewRow()
    {

        fail.Play();
        for (int i = 0; i < grid.columns; i++)
        {
            if (grid.allCells[i].GetComponent<TileCell>().Occupied)
            {
                GameManager.Instance.GameOver2();
            }
        }
        // Shift existing tiles upward
        foreach (var tile in tiles)
        {
            if (tile != null)
            {
                TileCell aboveCell = grid.GetAdjacentCell(tile.cell, Vector2Int.up);
                if (aboveCell != null && !aboveCell.Occupied)
                {
                    tile.MoveTo(aboveCell);
                }
            }
        }

        // Create a new row of tiles
        for (int x = grid.cells.Length-1; x > grid.cells.Length-6; x--)
        {
            CreateTileNewRow(x);
        }

        // calling identifier funciton
        StartCoroutine(grid.tempC());
    }




    // Function to get the top row cells
    public  void GetTopRowCells()
    {
        List<TileCell> topRowCells = new List<TileCell>();

        // Iterate through each column and find the top cell in that column
        for (int x = 0; x < grid.Width; x++)
        {
            TileCell topCell = GetTopCellInColumn(x);
            if (topCell != null)
            {
                topRowCells.Add(topCell);
                //Debug.Log(topCell.transform.position + " " + topCell.transform.parent + " ");
            }
        }

        //return topRowCells.ToArray();
    }

    // Helper function to get the top cell in a column
    private TileCell GetTopCellInColumn(int column)
    {
        for (int y = grid.Height - 1; y >= 0; y--)
        {
            TileCell cell = grid.GetCell(column, y);
            if (cell != null && cell.Occupied)
            {
                return cell;
            }
        }

        return null; // No occupied cell found in the column
    }

}
