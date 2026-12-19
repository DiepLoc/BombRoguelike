using UnityEngine;

[CreateAssetMenu(
    fileName = "AudioData",
    menuName = "Game/Audio Data"
)]
public class AudioData : ScriptableObject
{
    public AudioTypes type;
    public AudioClip[] clips;
    public MinMaxFloat volume;
    public MinMaxFloat pitch;
    public bool isLoop;
}
