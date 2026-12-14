
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform jugador;
    public float velocidad = 5f;

    public float limiteIzquierdo = -10f;
    public float limiteDerecho = 10f;
    public float limiteSuperior = 10f;
    public float limiteInferior = -10f;

    void LateUpdate()
    {
        if (jugador == null) return;

        Vector3 posicion = jugador.position;

        posicion.x = Mathf.Clamp(posicion.x, limiteIzquierdo, limiteDerecho);
        posicion.y = Mathf.Clamp(posicion.y, limiteInferior, limiteSuperior);

        Vector3 destino = new Vector3(posicion.x, posicion.y, transform.position.z);

        transform.position = Vector3.Lerp(
            transform.position,
            destino,
            velocidad * Time.deltaTime
        );
    }
}
