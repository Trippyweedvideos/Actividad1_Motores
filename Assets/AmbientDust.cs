
using UnityEngine;

public class AmbientDust : MonoBehaviour
{
    public Transform camara;

    void LateUpdate()
    {
        if (camara != null)
        {
            transform.position = new Vector3(
                camara.position.x,
                camara.position.y,
                0
            );
        }
    }
}
