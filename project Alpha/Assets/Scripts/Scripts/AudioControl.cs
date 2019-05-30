using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioControl : MonoBehaviour
{
    public AudioClip soundName;
    private static AudioSource audioSource;
    private static AudioControl audioControl;
    private float vol;

    private void Awake()
    {
        if (!PlayerPrefs.HasKey("SoundVol"))
        {
            vol = 0.5f;
        }
        else vol = PlayerPrefs.GetFloat("SoundVol");
        audioControl = this;
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = vol; //Set volume in the game
    }

    public void SetVol(float vol)
    {
        this.vol = vol;
        PlayerPrefs.SetFloat("SoundVol", this.vol);
        audioSource.volume = vol;
    }

    public static void PlaySound(string name)
    {
        switch (name)
        {
            case "ButtonSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "WinSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "LoseSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "ChangeTurnSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "DealCardSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "DrinkPotionSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "EquipSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "FreezeSpellSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "FrozenSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "IceShotSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "ThreeIceShotSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "FiveIceShotSound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
            case "InvisibilitySound":
                audioSource.PlayOneShot(audioControl.soundName);
                break;
        }
    }
}
