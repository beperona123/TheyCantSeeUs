using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ColisaoComPlayer : MonoBehaviour
{
    public AudioSource clickSound;
    public GameObject endOfTheWorldPanel;
    public GameObject player;

    private Animator endOfTheWorldAnimator;
    private bool hasTriggered = false;

    private void Start()
    {
        // Obtém o componente Animator do painel End of the World
        endOfTheWorldAnimator = endOfTheWorldPanel.GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasTriggered && other.CompareTag("Pushable"))
        {
            // Ativa o objeto de som "Click"
            clickSound.Play();

            // Inicia uma contagem de tempo de 4 segundos para ativar o painel
            Invoke("ActivateEndOfTheWorld", 4f);

            // Desativa o objeto com a tag "Player"
            player.SetActive(false);

            hasTriggered = true;
        }
    }

    private void ActivateEndOfTheWorld()
    {
        // Ativa o painel "End of the World"
        endOfTheWorldPanel.SetActive(true);

        // Inicia a animação de fade in no painel
        endOfTheWorldAnimator.SetTrigger("FadeIn");

    }
}