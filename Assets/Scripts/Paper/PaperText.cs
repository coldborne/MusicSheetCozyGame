using TMPro;
using UnityEngine;

[DefaultExecutionOrder(1)]
[RequireComponent(typeof(TMP_Text))]
public class PaperText : MonoBehaviour
{
    [SerializeField] private PaperFlutter _flutter;

    private TMP_Text _text;
    private bool _isFlat = true;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void LateUpdate()
    {
        if (_isFlat && _flutter.IsFlat)
            return;

        foreach (TMP_MeshInfo meshInfo in _text.textInfo.meshInfo)
            Bend(meshInfo.vertices);

        _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        _isFlat = _flutter.IsFlat;
    }

    private void Bend(Vector3[] vertices)
    {
        if (vertices == null)
            return;

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 restPoint = new Vector3(vertices[i].x, vertices[i].y, 0f);
            vertices[i].z = -_flutter.GetHeight(transform.TransformPoint(restPoint));
        }
    }
}
