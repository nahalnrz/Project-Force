using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lightSaberBehavior : MonoBehaviour {

    //public GameObject cam;
	void Start () {
		
	}
	

	void Update () {
		
	}

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Beam")
        {
            //Debug.Log("Hit lightSaber");
        }
    }
}
