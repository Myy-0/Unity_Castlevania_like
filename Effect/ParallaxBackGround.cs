using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackGround : MonoBehaviour
{
    private GameObject cam;

    [SerializeField] private float parallaxEffect;

    private float xPosition;
    private float yPosition;

    private float length;
     
    void Start()
    {
        cam = GameObject.Find("Main Camera");

        length = GetComponent<SpriteRenderer>().bounds.size.x;
        xPosition = transform.position.x;
    }

    
    void Update()
    {
        float distanceToCamera = cam.transform.position.x * (1 - parallaxEffect);
        float distanceToMove = cam.transform.position.x * parallaxEffect;


        transform.position = new Vector3(xPosition + distanceToMove, cam.transform.position.y );
    
        if(distanceToCamera > xPosition + length )
            xPosition += length;
        if(distanceToCamera < xPosition - length )
            xPosition -= length;
    }
}
