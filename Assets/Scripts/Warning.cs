using System;
using System.Collections;
using UnityEngine;

public class Warning : MonoBehaviour
{
    private float lifeTime;

    public event Action<Warning> OnDone;

    public void Play(float time)
    {
        lifeTime = time;
        StartCoroutine(WarningRoutine());
    }

    private IEnumerator WarningRoutine()
    {
        yield return new WaitForSeconds(lifeTime);

        OnDone?.Invoke(this);

        Stop();
    }

    private void Stop()
    {
        OnDone = null;
    }
}
