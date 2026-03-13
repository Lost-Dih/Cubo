using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;
    public float rotationSpeed = 1.2f;
    
    void Start()
    {
        transform.position = new Vector3(0, 0, 0);
        transform.localScale = Vector3.one * 1.0f;
        
        Material material = Renderer.material;
        
        material.color = Random.ColorHSV(0f, 1f, 0.5f, 1f);
    }
    
    void Update()
    {
        transform.Rotate(10.0f * rotationSpeed * Time.deltaTime, 0.0f, 0.0f);
    }
}
