using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    [SerializeField] private AudioSource menuMusic, combatMusic;
    [SerializeField] private GameObject audioBit;
    public static GameSettings instance { get; private set; }
    private float menuMult = 1, combatMult = 0.5f;
    public float buttonHoverSize = 1.5f, musicVolume;
    public AudioClip hoverSound, typingSound, clickDownSound, clickUpSound, shootSound, towerPlace, towerPick;

    public GameObject[] towers;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
        } else
        {
            instance = this;
            menuMusic.Play();
            combatMusic.Play();
            combatMusic.volume = 0;
        }
    }
    public void CombatMusic(int wave)
    {
        return;
        StartCoroutine(FadeInCombatMusic(8 - 0.15f * wave));
    }
    public void StopCombatMusic()
    {
        return;
        StartCoroutine(FadeOutCombatMusic(5));
    }
    private IEnumerator FadeInCombatMusic(float duration)
    {
        combatMusic.pitch = 0.9f;
        for (int i = 0; i < 50; i++)
        {
            combatMusic.pitch += (1f - 0.9f) / 50;
            combatMusic.volume += combatMult * musicVolume * 0.02f;
            menuMusic.volume -= menuMult * musicVolume * 0.02f;
            yield return new WaitForSeconds(duration / 50f);
        }
        yield return 0;
        combatMusic.pitch = 1f;
        combatMusic.volume = combatMult * musicVolume;
        menuMusic.volume = 0;
    }
    private IEnumerator FadeOutCombatMusic(float duration)
    {
        for (int i = 0; i < 50; i++)
        {
            combatMusic.volume -= combatMult * musicVolume * 0.02f;
            menuMusic.volume += menuMult * musicVolume * 0.02f;
            yield return new WaitForSeconds(duration / 50f);
        }
        yield return 0;
        combatMusic.volume = 0;
        menuMusic.volume = menuMult * musicVolume;
    }
    public AudioSource PlaySound(AudioClip sound, float pitchVariation)
    {
        GameObject ob = Instantiate(audioBit);
        AudioSource audio = ob.GetComponent<AudioSource>();
        audio.clip = sound;
        audio.Play();
        audio.pitch *= Random.Range(1 - pitchVariation, 1 + pitchVariation);
        return audio;
    }
    public void PlaySingleSound(AudioClip sound, float pitchVariation)
    {

    }
}
