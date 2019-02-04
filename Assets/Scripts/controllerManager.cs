using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class controllerManager : MonoBehaviour {

    public bool lightsaberActivate;
    public bool isBeamActive;

    public GameObject lightsaber;
    public GameObject beam;
    public GameObject model;
    public GameObject endPosition;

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

        //this part updates the isBeamActive boolean which is sent to beltScript and sets beam active if controller is gripped
        if (beam.activeSelf) {
            isBeamActive = true;
        }
        else {
            isBeamActive = false;
        }

        if (this.gameObject.GetComponent<SteamVR_TrackedController>().gripped) {
            if (isBeamActive) {
                LightsaberOn();
            }
            else {
                LightsaberOff();
            }
        }

        //receiving msg from belt script about mounting or dismounting the lightsaber
        if (lightsaberActivate) {
            lightsaber.SetActive(true);
            model.SetActive(false);
        }
        else {
            lightsaber.SetActive(false);
            model.SetActive(true);
        }

        /*This part has to be added for the collision based!!!*/
        //this part checks for the heal sequence collisions
        for (int i = 0; i<healSequence.Length; i++) {
            if (healSequence[i] == true) {
                sequenceCount++;
            }
        }
        if(sequenceCount == healSequence.Length) {
            GameObject.Find("Camera (eye)").GetComponent<PlayerManager>().healthCnt=200;
            GameObject.Find("lifeOrb").GetComponent<Renderer>().material.color = Color.cyan;
        }

        //this part controlls the lightning behavior of the controller
        if (this.gameObject.GetComponent<SteamVR_TrackedController>().padPressed) {
            RaycastHit hit;

            if (Physics.Raycast(new Ray(gameObject.transform.position, gameObject.transform.forward), out hit)) {

                endPosition.transform.position = hit.point;
//**Add the effect for the object being hit probably getting info from the hit of the laser pointer???**/                
            }
        }
    }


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
