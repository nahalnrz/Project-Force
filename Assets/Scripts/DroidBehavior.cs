using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroidBehavior : MonoBehaviour {

    public bool inPosition;

    public float rotationSpeed;
    private float timer;
    public float timeLimit;

    public int hitLimit;
    public int hitCounter;

    public GameObject Beam;
    private GameObject Nozzle;
    private GameObject player;

    private ParticleSystem parSys;

    void Start() {

        parSys = GetComponentInChildren<ParticleSystem>();
    }


    void Update() {

        timeLimit = Random.Range(0.5f,2f);


        // This section finds the player and always orients the droid in the direction of the player
        /***************!!!! this should change to player!!!*/
        player = GameObject.Find("Lightsaber_new");

        if (player)
        {
            Vector3 direction = player.transform.position - transform.position;
            Vector3 newDir = new Vector3(direction.x, 0, direction.z);
            transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, newDir, rotationSpeed * Time.deltaTime, 0.0f));
        }
        else {
            Debug.Log("Did not find player");
        }

        //test shot
        if (Input.GetKeyDown(KeyCode.Space)) {
            GameObject.Instantiate(Beam, transform.position, transform.rotation);
        }

        //Droids start shooting when they reach the appropriate distance from the player after being spawned
        if (inPosition) {
            timer += Time.deltaTime;
            if (timer > timeLimit) {
               GameObject DroidBeam =  GameObject.Instantiate(Beam, transform.position, transform.rotation);
                DroidBeam.transform.parent = this.transform;
                timer = 0;
            }
        }

        //This section checks if a droid has been hit more than hitLimit number of times
        if (hitCounter > hitLimit) {

            Destroy(this.gameObject);
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Beam") {
            hitCounter++;
        }
        if (hitCounter % 2 == 0)
        {
            parSys.Play();
        }
        else {
            parSys.Stop();
        }
    }



}

