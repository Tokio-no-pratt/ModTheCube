using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;


    public float coloR = 200;
    public float coloG = 2;
    public float coloB = 3;
    public float coloA = 4;
     
     private float horizontalImput;
     private float verticalImput;
     public float speed =10;
    void Start()
    {
        transform.position = new Vector3(0, 6, 1);
        transform.localScale = Vector3.one * 1.3f;
        
        Material material = Renderer.material;
        material.color = new Color (coloR, coloG, coloB, coloA);

        float RotateToMe = 35f;
        transform.Rotate(RotateToMe* Time.deltaTime, 0, 0);
        Debug.Log(RotateToMe);

        

    }
    
    void Update()
    {
     
        transform.Rotate(80.0f * Time.deltaTime, 30.0f * Time.deltaTime, 50.0f* Time.deltaTime);
        horizontalImput= Input.GetAxis("Horizontal");
        Transform.Translate (Vector3.right * horizontalImput * Time.deltaTime * speed);

         verticalImput= Input.GetAxis("Vertical");
        Transform.Translate (Vector3.right * verticalImput * Time.deltaTime * speed);


       
    }
}
