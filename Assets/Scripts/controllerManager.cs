using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class controllerManager : MonoBehaviour {

    public bool lightsaberActivate;
    public bool isBeamActive;

    public GameObject lightsaber;
    public GameObject beam;
    public GameObject model;

    public GameObject[] healColliders;
    public bool[] healSequence;
    public int sequenceCount;

    public bool lowPower;
    public AudioSource[] audioSource;

    /// <summary>
    /// this script conrtols 
    /// 1) the controller + collision behaviors
    /// 2) the mounting and this mounting of the lightsaber to the belt
    /// 3) activating the rumble collision behavior for when player power is low
    /// 4) activating the shield behavior 
    /// 5) activating the lightning behavior
    /// </summary>

	void Start () {
		
	}
	
	void Update () {
        
        //audioSource[2].Play();

        //receiving msg from belt script about mounting or dismounting the lightsaber
        if (lightsaberActivate) {
            lightsaber.SetActive(true);
            model.SetActive(false);
        }
        else {
            lightsaber.SetActive(false);
            model.SetActive(true);
        }
        //receiving message from playerManager script about health
        if (lowPower) {
            /**Here you should add code for both controllers to rumble for a certain amount of time**/
        }

        //this part checks for the heal sequence collisions
        for (int i = 0; i<healSequence.Length; i++) {
            if (healSequence[i] == true) {
                sequenceCount++;
            }
        }
        if(sequenceCount == healSequence.Length) {
            GameObject.Find("Camera (eye)").GetComponent<PlayerManager>().healthCnt=200;
        }
    }


    /****if controller grip is pressed one of these functions should be called ****/
    public void LightsaberOn() {
        beam.SetActive(true);
        audioSource[0].Play();
    }
    public void LightsaberOff() {
        beam.SetActive(false);
        audioSource[1].Play();

    }
    private void OnTriggerEnter(Collider other) {

        if (other.name == "healCollider0") {
            healSequence[0] = true;
        }
        if (other.name == "healCollider1" && healSequence[0]) {
            healSequence[1] = true;
        }
        if (other.name == "healCollider2" && healSequence[2]) {
            healSequence[2] = true;
        }
    }

}
