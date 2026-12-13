using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class CameraShake : MonoBehaviour
{

    public static CameraShake instance {  get; private set; }

    private CinemachineBasicMultiChannelPerlin _cineBasic;

    private float _shakeTimer;

    private float _shakeTimerTotal;
    private float _staringInstenity;

    private void Awake()
    {
        instance = this;
        _cineBasic = GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    private IEnumerator CameraShakeCoroutine(float instensity, float time, float delay)
    {
        yield return new WaitForSeconds(delay);
        _cineBasic.AmplitudeGain = instensity;
        _shakeTimer = time;
        _shakeTimerTotal = time;
        _staringInstenity = instensity;
    }

    public void ShakeCamera(float instensity, float time, float delay = 0f)
    {
        StartCoroutine(CameraShakeCoroutine(instensity, time, delay));
    }

    private void Update()
    {
        if(_shakeTimer> 0f)
        {
            _shakeTimer -= Time.deltaTime;
            if(_shakeTimer <= 0f)
            {
                _cineBasic.AmplitudeGain
                    = Mathf.Lerp(_staringInstenity, 0f, 1 - (_shakeTimer / _shakeTimerTotal));

            }
        }
    }


}
