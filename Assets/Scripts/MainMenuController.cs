using UnityEngine;
using UnityEngine.SceneManagement; 
using UnityEngine.Audio; 
public class MainMenuController : MonoBehaviour
{
    public AudioMixer mainMixer; 
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void SetMusicVolume(float volume)
    {
        mainMixer.SetFloat("MusicVol", Mathf.Log10(volume) * 20);
    }

    public void SetSFXVolume(float volume)
    {
        mainMixer.SetFloat("SFXVol", Mathf.Log10(volume) * 20);
    }
}