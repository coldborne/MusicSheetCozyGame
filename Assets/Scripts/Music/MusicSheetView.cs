using TMPro;
using UnityEngine;

[RequireComponent(typeof(MusicSheet))]
public class MusicSheetView : MonoBehaviour
{
    private static readonly int _baseMap = Shader.PropertyToID("_BaseMap");

    [SerializeField] private Renderer _paper;
    [SerializeField] private TMP_Text _title;

    private MusicSheet _musicSheet;
    private MaterialPropertyBlock _properties;

    private void Awake()
    {
        _musicSheet = GetComponent<MusicSheet>();
        _properties = new MaterialPropertyBlock();
    }

    private void OnEnable()
    {
        _musicSheet.PieceChanged += ShowPiece;
        ShowPiece();
    }

    private void OnDisable()
    {
        _musicSheet.PieceChanged -= ShowPiece;
    }

    private void ShowPiece()
    {
        MusicPiece piece = _musicSheet.Piece;

        if (piece == null)
            return;

        _title.text = piece.Title;

        if (piece.Page == null)
            return;

        _properties.SetTexture(_baseMap, piece.Page);
        _paper.SetPropertyBlock(_properties);
    }
}
