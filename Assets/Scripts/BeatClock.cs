using UnityEngine;

public class BeatClock : MonoBehaviour
{
    [Header("References")]
    public BeatMapData beatMap;
    public AudioSource audioSource;
    [Range(0.5f, 3f)] public float beatApproachTime = 1.5f;

    private int    _nextBeatIndex = 0;
    private int    _nextApproachIndex = 0;
    private double _songStartDsp;
    private bool   _isPlaying = false;

    public double SongTime => AudioSettings.dspTime - _songStartDsp;
    public double SongStartDsp => _songStartDsp;

    void Start()
    {
        StartSong();
    }

    public void StartSong()
    {
        if (beatMap == null || audioSource == null)
        {
            Debug.LogError("BeatClock requires a BeatMapData asset and an AudioSource.", this);
            enabled = false;
            return;
        }

        double startDelay = 0.1;
        _songStartDsp = AudioSettings.dspTime + startDelay;
        _nextBeatIndex = 0;
        _nextApproachIndex = 0;
        _isPlaying = true;

        audioSource.clip = beatMap.song;
        if (beatMap.song != null)
        {
            audioSource.PlayScheduled(_songStartDsp);
        }
    }

    void Update()
    {
        if (!_isPlaying) return;
        if (beatMap == null || beatMap.beats == null || beatMap.beats.Length == 0) return;

        double currentSongTime = SongTime;

        while (_nextApproachIndex < beatMap.beats.Length &&
               currentSongTime >= beatMap.beats[_nextApproachIndex] - beatApproachTime)
        {
            GameEvents.OnBeatApproaching?.Invoke(beatMap.beats[_nextApproachIndex]);
            _nextApproachIndex++;
        }

        while (_nextBeatIndex < beatMap.beats.Length &&
               currentSongTime >= beatMap.beats[_nextBeatIndex])
        {
            GameEvents.OnBeat?.Invoke(beatMap.beats[_nextBeatIndex]);
            _nextBeatIndex++;
        }
    }

    public double BeatToDspTime(float beatSongTime)
    {
        return _songStartDsp + beatSongTime;
    }
}