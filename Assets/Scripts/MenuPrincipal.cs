using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;

public class MenuPrincipal : MonoBehaviour
{
    public TextMeshProUGUI textoHistoria;
    public TextMeshProUGUI textoIniciar;
    public AudioClip sonidoAmbiente;

    private AudioSource audioSource;
    private bool listoParaIniciar = false;
    private bool iniciando = false;

    string historia = "Las minas de Bolivia guardan secretos que los vivos no deben conocer.\n\n" +
                      "El Tio — dueno de las profundidades — exige respeto.\n\n" +
                      "Un grupo de mineros ignoro el ritual sagrado.\n" +
                      "Ninguno salio.\n\n" +
                      "Tu eres el ultimo. Atrapado en las profundidades.\n" +
                      "Encuentra las ofrendas. Llegalas al altar.\n" +
                      "O quedate con ellos... para siempre.";

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if (sonidoAmbiente != null)
        {
            audioSource.clip = sonidoAmbiente;
            audioSource.loop = true;
            audioSource.volume = 0.5f;
            audioSource.Play();
        }

        textoHistoria.text = "";
        textoIniciar.gameObject.SetActive(false);
        StartCoroutine(MostrarHistoria());
    }

    void Update()
    {
        if (!listoParaIniciar || iniciando) return;
        if (Keyboard.current.anyKey.wasPressedThisFrame)
            StartCoroutine(IniciarJuego());
    }

    IEnumerator MostrarHistoria()
    {
        yield return new WaitForSeconds(1f);

        foreach (char letra in historia)
        {
            textoHistoria.text += letra;
            yield return new WaitForSeconds(0.03f);
        }

        yield return new WaitForSeconds(1f);
        textoIniciar.gameObject.SetActive(true);
        StartCoroutine(ParpadearTexto());
        listoParaIniciar = true;
    }

    IEnumerator ParpadearTexto()
    {
        while (true)
        {
            textoIniciar.alpha = 1f;
            yield return new WaitForSeconds(0.8f);
            textoIniciar.alpha = 0f;
            yield return new WaitForSeconds(0.4f);
        }
    }

    IEnumerator IniciarJuego()
    {
        iniciando = true;
        audioSource.Stop();
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("Mina_Principal");
    }
}