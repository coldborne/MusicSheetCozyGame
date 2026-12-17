using UnityEngine;

[CreateAssetMenu(fileName = "MusicPiece", menuName = "Music Folders/Music Piece")]
public class MusicPiece : ScriptableObject
{
    [SerializeField] private string _title;
    [SerializeField] private Texture2D _page;

    public string Title => _title;
    public Texture2D Page => _page;
}
