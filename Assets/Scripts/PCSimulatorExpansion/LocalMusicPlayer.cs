using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

/// <summary>Loads a user-selected local audio file through the bundled NativeFilePicker plugin.</summary>
[RequireComponent(typeof(AudioSource))]
public class LocalMusicPlayer : MonoBehaviour
{
    [SerializeField] private Text trackLabel;
    private AudioSource source;
    private Coroutine loading;
    private void Awake() { source = GetComponent<AudioSource>(); }
    public void PickAndPlay()
    {
        NativeFilePicker.PickFile(path =>
        {
            if (string.IsNullOrEmpty(path)) return;
            if (loading != null) StopCoroutine(loading);
            loading = StartCoroutine(Load(path));
        }, "audio/*", ".mp3", ".wav", ".ogg", ".m4a");
    }
    private IEnumerator Load(string path)
    {
        string uri = path.Contains("://") ? path : "file://" + path;
        using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.UNKNOWN))
        {
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                if (trackLabel != null) trackLabel.text = "Не удалось открыть аудио";
                loading = null;
                yield break;
            }
            AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
            source.Stop();
            source.clip = clip;
            source.Play();
            if (trackLabel != null) trackLabel.text = System.IO.Path.GetFileName(path);
        }
        loading = null;
    }
    public void Play() { if (source.clip != null) source.Play(); }
    public void Pause() { source.Pause(); }
    public void Stop() { source.Stop(); }
    public void SetVolume(float value) { source.volume = Mathf.Clamp01(value); }
}
