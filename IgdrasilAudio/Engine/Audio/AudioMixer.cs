namespace IgdrasilEngine.Engine.Audio;

public class AudioMixer : GameObject
{
    private float _volume;
    public float Volume
    {
        get => _volume;
        set
        {
            _volume = value;
            OnChanged?.Invoke();
        }
    }
    
    private float _pitch;
    public float Pitch
    {
        get => _pitch;
        set
        {
            _pitch = value;
            OnChanged?.Invoke();
        }
    }

    public event Action? OnChanged;
}