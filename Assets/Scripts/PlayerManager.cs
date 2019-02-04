using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour {

    public int healthCnt = 200;
    public int healLimit1;
    public int healLimit2;
    public int[] levelCounter = {0,0,0,0,0};

    private float timer;
    public float timeLimit;
    public float timeLimit1;
    private float shieldTimer;
    public float shieldLim;

    private bool isMounted;
    private bool lowPower;
    public bool level1;
    public bool level2;
    public bool level3;
    public bool dispatch;
    public bool isSpawned = false;
    public bool exist;
    public bool isShield;


    public GameObject controller_left;
    public GameObject controller_right;
    public GameObject[] levelObjects;
    public GameObject droidPrefab;
    public GameObject shield;
    public GameObject lifeOrb;

    int[] list1 = { 1, 2, 3 };
    int[] list2 = { 3, 1, 4 };
    int[] list3 = { 1, 2, 4 };
    int[] list4 = { 1, 3, 2 };
    int temp = 0;
    int temp1 = 0;
    int temp2 = 0;
    /// <summary>
    /// this script controls part of the health system and manages the controls the droid spawning behavior
    /// </summary>
	void Start () {
		
	}

    void Update()
    {

        if (level1) { 
            //level 1
            
            if (!isSpawned && checkState()) {
                if (levelCounter[0] == 0) {
                    int temp = randGen(0,0);
                    for (int i = 0; i < 2; i++) {
                        GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f*i, 0, 2f * i), levelObjects[temp].transform.rotation);
                    }
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp].transform.rotation);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp].transform.rotation);
                    isSpawned = true;
                    dispatch = false;
                }
                else if (levelCounter[0] == 1) {
                    int temp = randGen(0, 0);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp].transform.rotation);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp].transform.rotation);
                    for (int i = 0; i < 2; i++) {
                        GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f * i, 0, 2f * i), levelObjects[temp].transform.rotation);
                    }
                    isSpawned = true;
                    dispatch = false;
                }
            }
            if (isSpawned) {
                if (levelCounter[0] == 0) {
                    //dispatch = true;
                    timer += Time.deltaTime;
                    if (timer > timeLimit) {
                        dispatch = true;
                        timer = 0;
                    }
                }
            }
            if (levelCounter[0] == 2 && checkState()) {
                dispatch = false;
                timer += Time.deltaTime;
                if (timer > timeLimit1) {
                    isSpawned = false;
                    timer = 0;
                }
            }
            //if (CheckLevel1()) {
            //    isSpawned = true;
            //}
        }
        if (level2) {
            if (!isSpawned && checkState()) {
                if (levelCounter[0] == 0) {
                    int temp = randGen(0,0);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp].transform.rotation);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp].transform.rotation);
                    for (int i = 0; i < 2; i++) {
                        GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f * i, 0, 2f * i), levelObjects[temp].transform.rotation);
                    }
                    int temp1 = randGen(temp,0);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp].transform.rotation);
                    for (int i = 0; i < 2; i++) {
                        GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(2f * i, 0, 2f * i), levelObjects[temp].transform.rotation);
                    }
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp1].transform.rotation);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp1].transform.rotation);
                    isSpawned = true;
                    dispatch = false;
                }
                else if (levelCounter[0] == 2) {
                    int temp = randGen(0,0);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp].transform.rotation);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp].transform.rotation);
                    for (int i = 0; i < 2; i++) {
                        GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f * i, 0, 2f * i), levelObjects[temp].transform.rotation);
                    }
                    int temp1 = randGen(temp,0);
                    for (int i = 0; i < 2; i++) {
                        GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(2f * i, 0, 2f * i), levelObjects[temp].transform.rotation);
                    }
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp1].transform.rotation);
                    //GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp1].transform.rotation);
                    isSpawned = true;
                    dispatch = false;
                }
            }
            if (isSpawned) {
                if (levelCounter[0] <= 2) {
                    timer += Time.deltaTime;
                    if (timer > timeLimit) {
                        dispatch = true;
                        timer = 0;
                    }
                }
            }
            if (levelCounter[0] == 4 && checkState()) {
                dispatch = false;
                timer += Time.deltaTime;
                if (timer > timeLimit1) {
                    isSpawned = false;
                    timer = 0;
                }
            }

        }

        if (level3) {

            //int rand = Random.Range(1, 4);
            //switch (rand){
            //    case 1:
            //        temp = list1[0];
            //        temp1 = list1[1];
            //        temp2 = list1[2];
            //        break;
            //    case 2:
            //        temp = list2[0];
            //        temp1 = list2[0];
            //        temp2 = list2[2];
            //        break;
            //    case 3:
            //        temp = list3[0];
            //        temp1 = list3[1];
            //        temp2 = list3[2];
            //        break;
            //    case 4:
            //        temp = list4[0];
            //        temp1 = list4[1];
            //        temp2 = list4[2];
            //        break;
            //    default:
            //        temp = list4[0];
            //        temp1 = list4[1];
            //        temp2 = list4[2];
            //        break;
            //}
            if ((!isSpawned && checkState())) {
                if (levelCounter[0] == 0) {

                    int temp = randGen(0,0);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(-1.5f, 0, -1.5f), levelObjects[temp].transform.rotation);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(1.5f, 0, 1.5f), levelObjects[temp].transform.rotation);
                    int temp1 = randGen(temp, 0);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(-1.5f, 0, -1.5f), levelObjects[temp1].transform.rotation);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(1.5f, 0, 1.5f), levelObjects[temp1].transform.rotation);
                    int temp2 = randGen(temp1, temp);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp2].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp2].transform.rotation);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp2].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp2].transform.rotation);
                    Debug.Log(temp);
                    Debug.Log(temp1);
                    Debug.Log(temp2);
                    isSpawned = true;
                    dispatch = false;
                }
                else if (levelCounter[0] == 3) {
                    int temp = randGen(0, 0);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp].transform.rotation);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp].transform.rotation);
                    int temp1 = randGen(temp, 0);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(-2f, 0, -2f), levelObjects[temp1].transform.rotation);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp1].transform.position + new Vector3(2f, 0, 2f), levelObjects[temp1].transform.rotation);
                    int temp2 = randGen(temp1, temp);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp2].transform.position + new Vector3(-3f, 0, -3f), levelObjects[temp2].transform.rotation);
                    GameObject.Instantiate(droidPrefab, levelObjects[temp2].transform.position + new Vector3(3f, 0, 3f), levelObjects[temp2].transform.rotation);
                    isSpawned = true;
                    dispatch = false;
                }
            }
            if (isSpawned) {
                if (levelCounter[0] <= 3) {
                    timer += Time.deltaTime;
                    if (timer > timeLimit) {
                        dispatch = true;
                        timer = 0;
                    }

                }
            }
            if (levelCounter[0] == 6 && checkState()) {
                dispatch = false;
                isSpawned = false;
            }

        }

        //this part controlls the shield and heal effects
        if (healthCnt <= healLimit1) {
            lifeOrb.GetComponent<Renderer>().sharedMaterial.color = Color.yellow;
        }
        if (healthCnt <= healLimit2) {
            lifeOrb.GetComponent<Renderer>().sharedMaterial.color = Color.red;
        }
        if (healthCnt >= 150) {
            lifeOrb.GetComponent<Renderer>().sharedMaterial.color = Color.cyan;
        }

        isShield = lifeOrb.GetComponent<ShieldScript>().isShield;
        Debug.Log(isShield);
        if (shield.activeSelf) {
            //isShield = true;
            shieldTimer += Time.deltaTime;
            if (shieldTimer > shieldLim) {
                shield.SetActive(false);
            }
        }
        else {
            isShield = false;
        }
        if (isShield) {
            shield.SetActive(true);
            shield.GetComponent<AudioSource>().Play();
            shield.GetComponent<ParticleSystem>().Play();
        }
        else {
            shield.SetActive(false);
            shield.GetComponent<AudioSource>().Stop();
            shield.GetComponent<ParticleSystem>().Stop();
        }

    }

	
    private void OnTriggerEnter(Collider other)
    {
        // This statement should keep count how often the player gets hit by laser beams from the training droids	
        if (other.tag == "Beam") {
            healthCnt--;
        }
    }

    private int randGen(int repeat1, int repeat2) {
        int rand = Random.Range(1, 4);
        while (rand == repeat1 && rand == repeat2) {
            rand = Random.Range(1, 4);
        }
        return rand;
    }
   private bool checkState() {
        int cnt = 0;
        for (int i = 1; i < levelCounter.Length; i++) {
            if (levelCounter[i] == 0) {
                cnt++;
            }
        }
        if (cnt == levelCounter.Length - 1) {
            return true;
        }
        else {
            return false;
        }
    }
    private bool CheckLevel3() {
        int cnt = 0;
        for (int i = 1; i < levelCounter.Length; i++) {
            if (levelCounter[i] == 0) {
                cnt++;
            }
        }
        if (cnt == 1) {
            return true;
        }
        else {
            return false;
        }
    }
    private bool CheckLevel2() {
        int cnt = 0;
        for (int i = 1; i < levelCounter.Length; i++) {
            if (levelCounter[i] == 0) {
                cnt++;
            }
        }
        if (cnt == 2) {
            return true;
        }
        else {
            return false;
        }
    }
    private bool CheckLevel1() {
        int cnt = 0;
        for (int i = 1; i < levelCounter.Length; i++) {
            if (levelCounter[i] == 0) {
                cnt++;
            }
        }
        if (cnt == 3) {
            return true;
        }
        else {
            return false;
        }
    }
}
