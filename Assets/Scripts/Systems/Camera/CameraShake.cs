using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("CameraShake")]
    [SerializeField] private CinemachineImpulseSource impulseSource;

    public void ShakeCamera()
    {
        Debug.Log("Camera Shake Activado");
        impulseSource.GenerateImpulse();
    }
}
