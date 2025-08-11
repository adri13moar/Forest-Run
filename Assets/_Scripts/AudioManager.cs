using UnityEngine;

public class AudioManager : MonoBehaviour
{

    private AudioSource backGroundMusic;

    void Start()
    {
        backGroundMusic = GetComponent<AudioSource>();
    }

    public void stopBackgroundMusic()
    {
        backGroundMusic.Stop();
    }

}
