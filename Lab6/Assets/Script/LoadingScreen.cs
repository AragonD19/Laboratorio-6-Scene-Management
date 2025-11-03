using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private Image rotatingIcon;

    void Update()
    {
        if (rotatingIcon != null)
            rotatingIcon.transform.Rotate(Vector3.forward * 200 * Time.deltaTime);
    }
}
