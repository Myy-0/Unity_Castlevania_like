using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Animator anim;
    public string id;
    public bool activationStatus;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    [ContextMenu("Generate checkpoint id")]
    private void GenerateId()
    {
        id = System.Guid.NewGuid().ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Player>() != null)
        {
            ActivateCheckpoint();
        }
    }

    public void ActivateCheckpoint()
    {
        if(activationStatus != true)
            AudioManager.instance.PlaySFX(5,transform);
        activationStatus = true;
        if (anim != null)
            anim.SetBool("Active", true);
        else
            Debug.LogWarning($"Animator 缺失或已销毁，检查点: {gameObject.name}", gameObject);
    }
}
