using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class CutsceneController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject skipText;
    public Transform skipTextTransform;

    private void Start()
    {
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SkipCutscene();
        }

        AnimateSkipText();
    }

    void AnimateSkipText()
    {
        if (skipTextTransform == null) return;

        float scale = 1f + Mathf.Sin(Time.time * 2f) * 0.05f;
        skipTextTransform.localScale = new Vector3(scale, scale, scale);
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        LoadGameScene();
    }

    public void SkipCutscene()
    {
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Stop();
        }

        LoadGameScene();
    }

    void LoadGameScene()
    {
        SceneManager.LoadScene("Location1");
    }
}