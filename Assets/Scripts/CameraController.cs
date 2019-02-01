using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour {
    public float rotationSpeed;
    public float translationSpeed;
	
	void Start () {
		
	}
	
	
	void Update () {

        float translation = Input.GetAxis("Vertical") * translationSpeed * Time.deltaTime;
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;

        transform.Rotate(0,rotation,0);
        transform.Translate(0, 0, translation);


	}
}
