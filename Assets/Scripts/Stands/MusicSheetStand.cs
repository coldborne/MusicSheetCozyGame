using UnityEngine;

public class MusicSheetStand : ItemStand<MusicSheet>
{
    [SerializeField] private MusicPiece[] _pieces;
    [SerializeField] private PieceOrder _order;

    private int _nextPieceIndex;

    protected override void Prepare(MusicSheet musicSheet)
    {
        if (_pieces.Length == 0)
            return;

        musicSheet.SetPiece(ChoosePiece());
    }

    private MusicPiece ChoosePiece()
    {
        if (_order == PieceOrder.Random)
            return _pieces[Random.Range(0, _pieces.Length)];

        MusicPiece piece = _pieces[_nextPieceIndex];
        _nextPieceIndex = (_nextPieceIndex + 1) % _pieces.Length;

        return piece;
    }
}
