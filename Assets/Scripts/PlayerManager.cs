using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour {

    public int healthCnt = 200;
    public int healLimit;

    private bool isMounted;
    private bool lowPower;
    public bool level1;
    public bool level2;
    public bool level3;

    public GameObject controller_left;
    public GameObject controller_right;
    public GameObject[] levelObjects;
    public GameObject droidPrefab;

    private Vector3 offset;

    /// <summary>
    /// this script controls part of the health system and manages the controls the droid spawning behavior
    /// </summary>
	void Start () {
		
	}

    void Update()
    {
        
        if (!GameObject.Find("AttackDroid(Clone)")){

            if (level1) {
                int temp = randGen(0);
                GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(0.3f,0,-0.3f), levelObjects[temp].transform.rotation);
                GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(-0.3f, 0, 0.3f), levelObjects[temp].transform.rotation);
            }
            if (level2) { }
            if (level3) { }
        }


        if (healthCnt < healLimit) {
            lowPower = true;
            controller_left.GetComponent<controllerManager>().lowPower = true;
            controller_right.GetComponent<controllerManager>().lowPower = true;
        }

    }

	
    private void OnTriggerEnter(Collider other)
    {
        // This statement should keep count how often the player gets hit by laser beams from the training droids	
        if (other.tag == "Beam") {
            healthCnt--;
        }
    }
    private int randGen(int repeat) {
        int rand = Random.Range(1,4);
        while (rand == repeat) {
            rand = Random.Range(1, 4);
        }
        return rand;


    }


}
