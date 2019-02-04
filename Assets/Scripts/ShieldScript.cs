using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldScript : MonoBehaviour {
    private GameObject Shield;
    public bool isShield;

	void Start () {
        Shield = GameObject.Find("Camera (eye)");
	}
	

	void Update () {
		
	}
    private void OnTriggerEnter(Collider other) {
        if (other.name == "Cube") {
            isShield = true;
        }

    }
    private void OnTriggerExit(Collider other) {
        if (other.name == "Cube") {
            isShield = false;
        }

    }
}
