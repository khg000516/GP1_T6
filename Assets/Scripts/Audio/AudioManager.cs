using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("BGM")]
    [SerializeField] private AudioClip mainStageBGM;
    [SerializeField] private AudioClip bossBGM;

    [Header("BGM Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float mainStageBGMVolume = 0.5f;
    [Range(0f, 1f)]
    [SerializeField] private float bossBGMVolume = 0.3f;

    [Header("Player Attack SFX")]
    [SerializeField] private AudioClip warriorAttackSFX;
    [SerializeField] private AudioClip archerAttackSFX;
    [SerializeField] private AudioClip mageAttackSFX;

    [Header("Other SFX")]
    [SerializeField] private AudioClip playerHitSFX;
    [SerializeField] private AudioClip buttonClickSFX;
    [SerializeField] private AudioClip gameClearSFX;
    [SerializeField] private AudioClip gameOverSFX;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    // BGM 재생
    private void PlayBGM(AudioClip clip, float volume)
    {
        if (clip == null || bgmSource == null)
            return;

        // BGM별 볼륨 적용
        bgmSource.volume = volume;

        if (bgmSource.clip == clip && bgmSource.isPlaying)
            return;

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // 효과음 재생
    private void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    // 메인 메뉴 BGM
    public void PlayMenuBGM()
    {
        PlayBGM(mainStageBGM, mainStageBGMVolume); ;
    }

    // 스테이지별 BGM
    public void PlayStageBGM(int stage)
    {
        if (stage == 4)
            PlayBGM(bossBGM, bossBGMVolume);
        else
            PlayBGM(mainStageBGM, mainStageBGMVolume);
    }

    // 캐릭터별 공격 효과음
    public void PlayCharacterAttack(string character)
    {
        switch (character)
        {
            case "Warrior":
                PlaySFX(warriorAttackSFX);
                break;

            case "Archer":
                PlaySFX(archerAttackSFX);
                break;

            case "Mage":
            case "Wizard":
                PlaySFX(mageAttackSFX);
                break;
        }
    }

    // 플레이어 피격
    public void PlayPlayerHit()
    {
        PlaySFX(playerHitSFX);
    }

    // 버튼 클릭
    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSFX);
    }

    // 게임 클리어
    public void PlayGameClear()
    {
        PlaySFX(gameClearSFX);
    }

    // 게임 오버
    public void PlayGameOver()
    {
        PlaySFX(gameOverSFX);
    }
}