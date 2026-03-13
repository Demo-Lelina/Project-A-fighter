using UnityEngine;

public class Audio_MainGame : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    public AudioClip background;
    public AudioClip jump;
    public AudioClip attack;
    public AudioClip hit;
    public AudioClip fall;

    void Start()
    {
        musicSource.clip = background;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void JumpSound()
    {
        sfxSource.PlayOneShot(jump);
    }

    public void AttackSound()
    {
        sfxSource.PlayOneShot(attack);
    }

    public void HitSound()
    {
        sfxSource.PlayOneShot(hit);
    }

    public void FallSound()
    {
        sfxSource.PlayOneShot(fall);
    }
}