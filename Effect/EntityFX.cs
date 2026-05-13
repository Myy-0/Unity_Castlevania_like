using System.Collections;
using Cinemachine;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;

public class EntityFX : MonoBehaviour
{
    protected SpriteRenderer sr;
    protected Player player;

    [Header("Pop Up Text")]
    [SerializeField] private GameObject popUpTextPrefab;

   
 
    [Header("FlashFX")]
    [SerializeField] private Material hitMat;
    private Material originalMat;

    [Header("Ailment colors")]
    [SerializeField] private Color[] chillColor;
    [SerializeField] private Color[] igniteColor;
    [SerializeField] private Color[] shockColor;

    [Header("Ailment particles")]
    [SerializeField] private ParticleSystem igniteFx;
    [SerializeField] private ParticleSystem chillFx;
    [SerializeField] private ParticleSystem shockFx;

    [Header("HitFX")]
    [SerializeField] private GameObject hitfx;
    [SerializeField] private GameObject criticalHitfx;

    private GameObject myHealthBar;


    protected virtual void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        player = PlayerManager.Instance.player;
        originalMat = sr.material;

        myHealthBar = GetComponentInChildren<UI_HealthBar>().gameObject;
    }

    

    public void CreatePopUpText(string _text)
    {
        float randomX = Random.Range(-1, 1);
        float randomY = Random.Range(1.5f, 5);
        Vector3 positionOffset = new Vector3(randomX, randomY, 0);


        GameObject newText = Instantiate(popUpTextPrefab, transform.position + positionOffset, Quaternion.identity);

        newText.GetComponent<TextMeshPro>().text = _text;
    }

    public void MakeTransparent(bool _transparent)
    {
        if (_transparent)
        {
            myHealthBar.SetActive(false);
            sr.color = Color.clear;
        }
        else
        {
            myHealthBar.SetActive(true);
            sr.color = Color.white;
        }
    }





    public IEnumerator FlashFx()
    {
        Color currentColor = sr.color;

        sr.material = hitMat;
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);

        sr.material = originalMat;
        yield return new WaitForSeconds(0.05f);

        sr.material = hitMat;
        sr.color = Color.white;
        yield return new WaitForSeconds(0.05f);

        sr.material = originalMat;
    }

    private void RedColorBlink()
    {
        if (sr.color != Color.white)
        { sr.color = Color.white; }
        else { sr.color = Color.red; }
    }

    private void CancelColorChange()
    {
        CancelInvoke();
        sr.color = Color.white;

        igniteFx.Stop();
        chillFx.Stop();
        shockFx.Stop();
    }

    public void IgniteFXFor(float _second)
    {
        igniteFx.Play();

        InvokeRepeating("IgniteColorFX", 0, .3f);
        Invoke("CancelColorChange", _second);
    }

    public void ChillFXFor(float _second)
    {
        chillFx.Play();

        InvokeRepeating("ChillColorFX", 0, .3f);
        Invoke("CancelColorChange", _second);
    }

    public void ShockFXFor(float _second)
    {
        shockFx.Play();

        InvokeRepeating("ShockColorFX", 0, .3f);
        Invoke("CancelColorChange", _second);
    }

    private void IgniteColorFX()
    {
        if (sr.color != igniteColor[0])
            sr.color = igniteColor[0];
        else
            sr.color = igniteColor[1];
    }

    private void ChillColorFX()
    {
        if (sr.color != chillColor[0])
            sr.color = chillColor[0];
        else
            sr.color = chillColor[0];
    }

    private void ShockColorFX()
    {
        if (sr.color != shockColor[0])
            sr.color = shockColor[0];
        else
            sr.color = shockColor[1];
    }

    public void CreateHitFx(Transform _target,bool _critical)
    {
        if (hitfx == null)
            return;

        float zRotation = Random.Range(-70, 70);
        float xPosition = Random.Range(-.5f, .5f);
        float yPosition = Random.Range(-.5f, .5f);

        if (_critical)
        {
            GameObject critHitfx = Instantiate(criticalHitfx, _target.position + new Vector3( 0.5f * PlayerManager.Instance.player.facingDir, 0), Quaternion.identity);
            if(PlayerManager.Instance.player.facingDir < 0)
                critHitfx.transform.Rotate(new Vector3(0, 180 , zRotation));
            Destroy(critHitfx, .5f);
            return;
        }

        GameObject newHitfx = Instantiate(hitfx,_target.position + new Vector3(xPosition,yPosition),Quaternion.identity);
        newHitfx.transform.Rotate(new Vector3(0, 0, zRotation));
        
        Destroy(newHitfx, .5f);
    }


    
   
}