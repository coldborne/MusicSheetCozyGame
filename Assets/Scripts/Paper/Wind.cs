using UnityEngine;

[CreateAssetMenu(fileName = "Wind", menuName = "Music Folders/Wind")]
public class Wind : ScriptableObject
{
    private const float NoiseCenter = 0.5f;
    private const float NoiseRowOffset = 37f;

    [SerializeField] private Vector3 _direction = new Vector3(1f, 0f, 0.3f);
    [SerializeField, Min(0f)] private float _strength = 0.8f;
    [SerializeField, Min(0f)] private float _turbulence = 1.2f;
    [SerializeField, Min(0f)] private float _changeSpeed = 0.8f;
    [SerializeField, Min(0f)] private float _noiseScale = 0.5f;

    public Vector3 GetVelocity(Vector3 position)
    {
        float time = Time.time * _changeSpeed;
        float column = time + position.x * _noiseScale;
        float row = position.z * _noiseScale;

        Vector3 swirl = new Vector3(
            GetNoise(column, row),
            GetNoise(column, row + NoiseRowOffset),
            GetNoise(column, row + NoiseRowOffset * 2f));

        return _direction.normalized * _strength + swirl * _turbulence;
    }

    private float GetNoise(float column, float row)
    {
        return (Mathf.PerlinNoise(column, row) - NoiseCenter) * 2f;
    }
}
