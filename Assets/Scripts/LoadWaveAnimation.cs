using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LoadWaveAnimation : MonoBehaviour
{
    [SerializeField] private float expandSpeed;
    public Volume volume;
    void Start()
    {
        volume = FindAnyObjectByType<Volume>();
        StartCoroutine(StartUp());
    }

    private IEnumerator StartUp()
    {
        Bloom bloom;
        while (!volume.profile.TryGet(out bloom))
        {
            yield return new WaitForNextFrameUnit();
        }
        yield return new WaitForSeconds(0.5f);
        while (transform.localScale.x < 35)
        {
            bloom.intensity.value = 4 * Mathf.Sin(Time.time * 45) + 4f;
            transform.localScale += Vector3.one * expandSpeed * Time.deltaTime;
            yield return new WaitForNextFrameUnit();
        }
        bloom.intensity.value = 1;
    }
}
