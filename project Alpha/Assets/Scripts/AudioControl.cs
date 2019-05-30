using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioControl : MonoBehaviour
{
    public AudioClip ButtonSound, WinSound, LoseSound, ChangeTurnSound, DealCardSound, DrinkPotionSound, EquipSound, FreezeSpellSound, FrozenSound, IceShotSound, ThreeIceShotSound, FiveIceShotSound, InvisibilitySound, ElementalSpawnSound, ElementalAttackSound, ElementalDeathSound;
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
                audioSource.PlayOneShot(audioControl.ButtonSound);
                break;
            case "WinSound":
                audioSource.PlayOneShot(audioControl.WinSound);
                break;
            case "LoseSound":
                audioSource.PlayOneShot(audioControl.LoseSound);
                break;
            case "ChangeTurnSound":
                audioSource.PlayOneShot(audioControl.ChangeTurnSound);
                break;
            case "DealCardSound":
                audioSource.PlayOneShot(audioControl.DealCardSound);
                break;
            case "DrinkPotionSound":
                audioSource.PlayOneShot(audioControl.DrinkPotionSound);
                break;
            case "EquipSound":
                audioSource.PlayOneShot(audioControl.EquipSound);
                break;
            case "FreezeSpellSound":
                audioSource.PlayOneShot(audioControl.FreezeSpellSound);
                break;
            case "FrozenSound":
                audioSource.PlayOneShot(audioControl.FrozenSound);
                break;
            case "IceShotSound":
                audioSource.PlayOneShot(audioControl.IceShotSound);
                break;
            case "ThreeIceShotSound":
                audioSource.PlayOneShot(audioControl.ThreeIceShotSound);
                break;
            case "FiveIceShotSound":
                audioSource.PlayOneShot(audioControl.FiveIceShotSound);
                break;
            case "InvisibilitySound":
                audioSource.PlayOneShot(audioControl.InvisibilitySound);
                break;
            case "ElementalSpawnSound":
                audioSource.PlayOneShot(audioControl.ElementalSpawnSound);
                break;
            case "ElementalAttackSound":
                audioSource.PlayOneShot(audioControl.ElementalAttackSound);
                break;
            case "ElementalDeathSound":
                audioSource.PlayOneShot(audioControl.ElementalDeathSound);
                break;
        }
    }
}
