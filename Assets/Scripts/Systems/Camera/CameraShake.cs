using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("CameraShake")]
    [SerializeField] private CinemachineImpulseSource impulseSource;

    public void ShakeCamera()
    {
        impulseSource.GenerateImpulse();
    }
}
