using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Paneles de UI")]
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject gameOverPanel;

    [Header("Elementos de UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    public GameObject[] corazones; 

    [Header("Audio del Sistema")]
    public AudioSource sfxSource; 
    public AudioSource musicSource; 
    public AudioClip botonSFX;    
    public AudioClip clickObjetoSFX;
    public AudioClip derrotaMusic; 
    
    // NUEVA RANURA: Aquí pondrás el sonido de cuando caen al piso
    public AudioClip caidaSFX; 

    public int score;
    private int vidas;
    public bool isGameActive;
    private string textoBaseGameOver;
    private AudioClip musicaFondoOriginal; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        if (finalScoreText != null) 
        {
            textoBaseGameOver = finalScoreText.text; 
        }

        if (musicSource != null)
        {
            musicaFondoOriginal = musicSource.clip;
        }

        IrPantallaInicio();
    }

    public void IrPantallaInicio()
    {
        ReproducirSFXBoton();
        isGameActive = false;
        
        startPanel.SetActive(true);
        gamePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        LimpiarPantalla();
        
        RestaurarMusicaNormal(); 
    }

    public void IniciarJuego()
    {
        ReproducirSFXBoton();
        isGameActive = true;
        score = 0;
        vidas = 3; 
        
        ActualizarScore();
        RestaurarVidas(); 
        RestaurarMusicaNormal(); 

        startPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        gamePanel.SetActive(true);
    }

    private void GameOver()
    {
        isGameActive = false;
        LimpiarPantalla();

        if (musicSource != null && derrotaMusic != null)
        {
            musicSource.clip = derrotaMusic;
            musicSource.Play();
        }

        gamePanel.SetActive(false);
        gameOverPanel.SetActive(true);

        if (finalScoreText != null) 
        {
            finalScoreText.text = textoBaseGameOver + " " + score;
        }
    }

    private void RestaurarMusicaNormal()
    {
        if (musicSource != null && musicaFondoOriginal != null)
        {
            if (musicSource.clip != musicaFondoOriginal)
            {
                musicSource.clip = musicaFondoOriginal;
                musicSource.Play();
            }
            else if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
    }

    public void SumarPuntos(int puntos)
    {
        if (!isGameActive) return;
        score += puntos;
        ActualizarScore();
    }

    public void RestarVida()
    {
        if (!isGameActive) return;
        vidas--; 
        if (vidas >= 0 && vidas < corazones.Length) corazones[vidas].SetActive(false);
        if (vidas <= 0) GameOver();
    }

    public void SumarVida()
    {
        if (!isGameActive) return;
        if (vidas < corazones.Length)
        {
            corazones[vidas].SetActive(true); 
            vidas++; 
        }
    }

    private void ActualizarScore()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    private void RestaurarVidas()
    {
        foreach (GameObject corazon in corazones)
        {
            if (corazon != null) corazon.SetActive(true);
        }
    }

    private void LimpiarPantalla()
    {
        GameObject[] objetosRestantes = GameObject.FindGameObjectsWithTag("Target");
        foreach(GameObject obj in objetosRestantes) Destroy(obj); 
    }

    public void ReproducirSFXBoton()
    {
        if (sfxSource != null && botonSFX != null) sfxSource.PlayOneShot(botonSFX);
    }

    public void ReproducirSonido(AudioClip clip)
    {
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
    }

    // --- NUEVA FUNCIÓN: Para reproducir el sonido de caída ---
    public void ReproducirSonidoCaida()
    {
        if (sfxSource != null && caidaSFX != null)
        {
            sfxSource.PlayOneShot(caidaSFX);
        }
    }
}