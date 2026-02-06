using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Puzzles { Assignment }

[Serializable]
public struct PuzzleData
{
    public Puzzles puzzleName;
    public Vector3Int[] cells;
}
