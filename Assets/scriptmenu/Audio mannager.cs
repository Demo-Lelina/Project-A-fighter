using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Audiomannager : MonoBehaviour
{
    [SerializeField] AudioSource musicSourece;
    [SerializeField] AudioSource sfxSource;
    public AudioClip background;
    public AudioClip Button;

    private void Start()
    {        
        musicSourece.clip = background;
        musicSourece.Play();   // เล่นเพลงพื้นหลัง
    }

    public void PlayButtonSound()
    {
        sfxSource.PlayOneShot(Button); // เล่นเสียงปุ่ม
    }
    public IEnumerator PlayButtonAndLoad()
    {
    sfxSource.PlayOneShot(Button);
    yield return new WaitForSeconds(Button.length);

    SceneManager.LoadScene("GameScene");
    }
    
}
