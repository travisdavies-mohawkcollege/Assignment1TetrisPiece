using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Board : MonoBehaviour
{
    public TetronimoData[] tetronimos;
    //Made my puzzle a struct to allow for easy expansion of puzzles later.
    public PuzzleData[] puzzles;
    public PieceBag[] bags;
    public Piece prefabPiece;
    Piece activePiece;
    public Piece block;
    public Tilemap tilemap;
    public Vector2Int boardSize;
    public Vector2Int startPosition;
    public TetrisManager tetrisManager;
    Dictionary<Vector3Int, Piece> pieces = new Dictionary<Vector3Int, Piece>();
    public float dropInterval = 0.5f;
    float dropTime = 0.0f;
    public bool gameStarted = false;
    public bool puzzleMode;
    public int pieceToSpawn = 0;


    int left
    {
        get { return -boardSize.x /2;}
    }
    int right
    {
        get {return boardSize.x /2;}
    }
    int top
    {
        get { return boardSize.y /2 ; }
    }
    int bottom
    {
        get { return -boardSize.y/ 2;}
    }

    private void Start()
    {
        gameStarted = false;
    }
    private void Update()
    {
        if (!gameStarted) return;
        if (tetrisManager.gameOver) return;
        dropTime += Time.deltaTime;
        if(dropTime >= dropInterval)
        {
            dropTime = 0.0f;
            Clear(activePiece);
            bool moveResult = activePiece.Move(Vector2Int.down);
            Set(activePiece);

            if(!moveResult)
            {
                activePiece.frozen = true;
                CheckBoard();
                Debug.Log(puzzleMode);
                //Choose random piece or puzzle bag piece.
                if(puzzleMode)
                {
                    SpawnPuzzleBagPiece();
                }
                else
                {
                    SpawnPiece();
                }
                    
            }
        }
    }

    //Spawn random Piece
    public void SpawnPiece()
    {
        activePiece = Instantiate(prefabPiece);
        Tetronimo t = (Tetronimo) Random.Range(0, tetronimos.Length);
        activePiece.Initialize(this, t);
        CheckEndGame();
        Set(activePiece);
    }



    //Spawn piece from puzzle bag.
    public void SpawnPuzzleBagPiece()
    {
        if(pieceToSpawn >= 7)
        {
            tetrisManager.SetGameOver(true);
            Debug.Log("Puzzle ended");
        }
        else
        {
            activePiece = Instantiate(prefabPiece);
            Tetronimo t = bags[0].tetronimos[pieceToSpawn];
            activePiece.Initialize(this, t);
            CheckEndGame();
            Set(activePiece);
            pieceToSpawn++;
        }
            
    }

    void SetTile(Vector3Int cellPosition, Piece piece)
    {
        if (piece == null)
        {
            tilemap.SetTile(cellPosition, null);
            pieces.Remove(cellPosition);
        }
        else
        {
            tilemap.SetTile(cellPosition, piece.data.tile);
            pieces[cellPosition] = piece;
        }
    }

    public void Set(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPos = (Vector3Int)(piece.cells[i] + piece.position);
            SetTile(cellPos, piece);
        }
    }

    public void Clear(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPos = (Vector3Int)(piece.cells[i] + piece.position);
            SetTile(cellPos, null);
        }
    }

    public bool IsPositionValid(Piece piece, Vector2Int position)
    {
        for(int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + position);

            if (cellPosition.x < left || cellPosition.x >= right || cellPosition.y < bottom || cellPosition.y >= top) return false;
            if (tilemap.HasTile(cellPosition)) return false;
        }
        return true;
    }

    bool IsLineFull(int y)
    {
        for(int x = left; x < right; x++)
        {
            Vector3Int cellPosition = new Vector3Int(x, y);
            if(!tilemap.HasTile(cellPosition)) return false;
        }
        return true;
    }

    void DestroyLine(int y)
    {
        for(int x = left; x < right; x++)
        {
            Vector3Int cellPosition = new Vector3Int(x, y);
            if (pieces.ContainsKey(cellPosition))
            {
                Piece piece = pieces[cellPosition];
                piece.ReduceActiveCount();
                SetTile(cellPosition, null);
            }
            
        }
    }

    void ShiftRowsDown(int clearedRow)
    {
        for (int y = clearedRow + 1; y < top; y++)
        {
            for ( int x = left; x < right; x++)
            {
                Vector3Int cellPosition = new Vector3Int(x, y);
                if(pieces.ContainsKey(cellPosition))
                {
                    Piece currentPiece = pieces[cellPosition];
                    SetTile(cellPosition, null);
                    cellPosition.y -= 1;
                    SetTile(cellPosition, currentPiece);
                }
                
            }
        }
    }

    public void CheckBoard()
    {
        List<int> destroyedLines = new List<int>();
        for(int y = bottom; y < top; y++)
        {
            if(IsLineFull(y))
            {
                DestroyLine(y);
                destroyedLines.Add(y);
            }
        }

        int rowsShiftedDown = 0;
        foreach (int y in destroyedLines)
        {
            ShiftRowsDown(y - rowsShiftedDown);
            rowsShiftedDown++;
        }

        int score = tetrisManager.CalculateScore(destroyedLines.Count);

        tetrisManager.ChangeScore(score);
    }

    public void CheckEndGame()
    {
        if (!IsPositionValid(activePiece, activePiece.position))
        {
            tetrisManager.SetGameOver(true);
        }
    }

    public void UpdateGameOver()
    {
        if(!tetrisManager.gameOver)
        {
            ResetBoard();
        }
    }

    public void ResetBoard()
    {
        Piece[] foundPieces = FindObjectsByType<Piece>(FindObjectsSortMode.None);
        foreach (Piece piece in foundPieces) Destroy(piece.gameObject);
        activePiece = null;
        tilemap.ClearAllTiles();
        pieces.Clear();
        puzzleMode = false;
        //SpawnPuzzle();
        SpawnPiece(); 
    }


    //Setup for puzzle rather than tetris. Theoratically expandable for more puzzles.
    public void ResetBoardWithPuzzle()
    {
        Piece[] foundPieces = FindObjectsByType<Piece>(FindObjectsSortMode.None);
        foreach (Piece piece in foundPieces) Destroy(piece.gameObject);
        activePiece = null;
        tilemap.ClearAllTiles();
        pieces.Clear();
        puzzleMode = true;
        pieceToSpawn = 0;
        SpawnPuzzle();
        SpawnPuzzleBagPiece(); 
    }


    //Goes through the Vector3Ints in the puzzle and places them with an offset to put them on the board.
    public void SpawnPuzzle()
    {
        Vector3Int offset = new Vector3Int(-6, -11, 0);
        //Debug.Log(puzzles[0].cells.Length);
        foreach (Vector3Int cells in puzzles[0].cells)
        {
            Vector3Int tilePos = cells + offset;
            Vector2Int pos = new Vector2Int(tilePos.x, tilePos.y);
            SetTile(tilePos, block);
            //Debug.Log(cells);
        }
        gameStarted = true;
    }
}
