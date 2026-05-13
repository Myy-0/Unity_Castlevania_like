using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFX : EntityFX
{
    [Header("Screen shake FX")]
    private CinemachineImpulseSource screenShake;
    [SerializeField] private float shakeMultiplier;
    public Vector3 shakeSwordImpact;
    public Vector3 shakeHighDamage;


    [Header("After image fx")]
    [SerializeField] private float afterImageCooldown;
    private float afterImageTimer;
    [SerializeField] private GameObject afterImagePrefab;
    [SerializeField] private float colorLooseRate;

    [Space]
    [SerializeField] private ParticleSystem dustFX;

    protected override void Start()
    {
        base.Start();
        screenShake = GetComponent<CinemachineImpulseSource>();

    }
    private void Update()
    {
        afterImageTimer -= Time.deltaTime;
    }


    public void ScreenShake(Vector3 _shakePower)
    {
        screenShake.m_DefaultVelocity = new Vector3(_shakePower.x * player.facingDir, _shakePower.y) * shakeMultiplier;
        screenShake.GenerateImpulse();
    }

    public void CreateAfterImage()
    {
        if (afterImageTimer < 0)
        {
            afterImageTimer = afterImageCooldown;
            GameObject newAfterImage = Instantiate(afterImagePrefab, transform.position, transform.rotation);

            newAfterImage.GetComponent<AfterImageFX>().SetupAfterImage(colorLooseRate, sr.sprite);
        }
    }

    public void PlayDustFX()
    {
        if (dustFX != null)
            dustFX.Play();
    }


    #region Blackhole Change
    public void MakeTransparent(bool _transparent)
    {
        StopAllCoroutines();
        StartCoroutine(FadeCoroutine(_transparent));
    }

    private IEnumerator FadeCoroutine(bool fadeToTransparent)
    {
        if (fadeToTransparent)
        {
            while (sr.color.a > 0.01f)
            {
                sr.color = new Color(1, 1, 1, sr.color.a - Time.deltaTime * 4);
                yield return null;
            }
            sr.color = Color.clear;
        }
        else
        {
            while (sr.color.a < 0.99f)
            {
                sr.color = new Color(1, 1, 1, sr.color.a + Time.deltaTime * 4);
                yield return null;
            }
            sr.color = Color.white;
        }
    }

    #endregion
}
