using UnityEngine;
using UnityEngine.Video;

public class VideoIntroManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public AudioSource ambientMusic; // Música de ambiente
    public GameObject rawImageObject; // Objeto que contiene el Raw Image

    private void Start()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }

        if (ambientMusic != null)
        {
            ambientMusic.Stop();
        }

        if (rawImageObject != null)
        {
            rawImageObject.SetActive(true);
        }

        // Prepara el video antes de reproducirlo
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video preparado. Reproduciendo...");
        videoPlayer.Play();
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        if (ambientMusic != null)
        {
            ambientMusic.Play();
        }

        if (rawImageObject != null)
        {
            Destroy(rawImageObject); // Destruye el objeto que contiene el Raw Image
        }

        Debug.Log("Video finalizado. Continuando con el nivel.");
    }
}
