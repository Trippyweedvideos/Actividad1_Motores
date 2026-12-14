
using UnityEngine;

public class InteraccionImagen : MonoBehaviour
{
    [SerializeField] private GameObject imagen;

    private bool jugadorDentro = false;

    private void Start()
    {
        imagen.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorDentro = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorDentro = false;
            imagen.SetActive(false);
        }
    }

    private void Update()
    {
        if (jugadorDentro && Input.GetKeyDown(KeyCode.E))
        {
            imagen.SetActive(!imagen.activeSelf);
        }
    }
}
