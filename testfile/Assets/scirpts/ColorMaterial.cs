using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorMaterial : MonoBehaviour
{
    public Renderer cubeRenderer;
    public Material yellowMat;
    public Renderer sphereRenderer;
    // Start is called before the first frame update
    void Start()
    {
        TestSharedMaterial();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TestSharedMaterial()
    {
        cubeRenderer.sharedMaterial.color = Color.blue;
        //cubeRenderer.material.color = Color.white;
    }
}
