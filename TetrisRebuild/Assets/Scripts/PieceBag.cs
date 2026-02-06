using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public struct PieceBag
{
    public Tetronimo[] tetronimos;
    public bool[] nextPiece;
    public bool[] lastPiece;
}
