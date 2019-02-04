using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class door1Script : MonoBehaviour {


    public int door1_Count = 0;
    public GameObject player;

    void Update() {

    }

    private void OnTriggerEnter(Collider other) {
        if (other.tag == ("Droid")) {
            door1_Count++;
            player.GetComponent<PlayerManager>().levelCounter[1] = door1_Count;
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.tag == ("Droid")) {
            door1_Count--;
            player.GetComponent<PlayerManager>().levelCounter[1] = door1_Count;
        }
    }
}
