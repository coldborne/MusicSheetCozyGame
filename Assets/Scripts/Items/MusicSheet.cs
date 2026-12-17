using System;
using UnityEngine;

public class MusicSheet : PaperItem
{
    [SerializeField] private MusicPiece _piece;

    public event Action PieceChanged;

    public MusicPiece Piece => _piece;

    public void SetPiece(MusicPiece piece)
    {
        _piece = piece;
        PieceChanged?.Invoke();
    }
}
