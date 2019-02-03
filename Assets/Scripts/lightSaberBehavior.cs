using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lightSaberBehavior : MonoBehaviour {

    public bool isCollision;
    private bool playSound1 = true;
    private bool playSound2 = true;

    public AudioSource[] audioSource;

    /// <summary>
    /// Here I controll all the other sounds coming from light saber during clashes and whatnut
    /// sound 1: idle 
    /// sount 2: when a collision happens with a laser
    /// </summary>


    private void Start() {

    }
    void Update () {
  
// this part plays the correct sounds for lightsabe idle and moving behavior
        if (!isCollision && playSound1) {
            audioSource[0].Play();
            playSound1 = false;
            playSound2 = true;
        }
        else if (isCollision && playSound2) {
            audioSource[0].Stop();
            audioSource[1].Play();
            audioSource[2].Play();
            playSound2 = false;
            playSound1 = true;
        }


	}

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Beam")
        {
            isCollision = true;
        }
    }
    private void OnTriggerExit(Collider other) {
        if (other.tag == "Beam") {
            isCollision = false;
        }
    }

}
