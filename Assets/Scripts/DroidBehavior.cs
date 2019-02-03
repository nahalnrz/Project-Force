using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroidBehavior : MonoBehaviour {

    public bool inPosition;
    public bool dispatch;
    private bool isParticleOn;

    public float rotationSpeed;
    private float timer;
    public float timeLimit;
    public float particleLimit;
    private float particleTimer;
    public float dist;
    public float distLimit;
    public float droidSpeed;



    public int hitLimit;
    public int hitCounter;

    public GameObject Beam;
    public GameObject Nozzle;
    private GameObject player;
    public GameObject Explosion;

    private ParticleSystem parSys;
    public AudioSource[] audioSource;

    void Start() {

        parSys = GetComponentInChildren<ParticleSystem>();        
    }


    void Update() {

        timeLimit = Random.Range(3f,6f);

        player = GameObject.Find("Camera (eye)");

        if (player)
        {
            Vector3 direction = player.transform.position - transform.position;
            Vector3 newDir = new Vector3(direction.x, 0, direction.z);
            transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, newDir, rotationSpeed * Time.deltaTime, 0.0f));
        }
        else {
            Debug.Log("Did not find player");
        }
        //this part controlls the translation of the droid so it moves towards the player and stops at a certain distance

        dist = Vector3.Distance(transform.position,player.transform.position);

        

        //test shot
        if (Input.GetKeyDown(KeyCode.Space)) {
            GameObject.Instantiate(Beam, Nozzle.transform.position, transform.rotation);
            audioSource[0].Play();
        }
        //test Explosion
        if (Input.GetKeyDown(KeyCode.Alpha1)) {
            Explosion.SetActive(true);
            inPosition = false;
            this.gameObject.AddComponent<Rigidbody>().useGravity = true;
            audioSource[2].Play();
            Destroy(this.gameObject,3);
        }

        //Droids start shooting when they reach the appropriate distance from the player after being spawned
        if (inPosition) {
            timer += Time.deltaTime;
            if (timer > timeLimit) {
               GameObject DroidBeam =  GameObject.Instantiate(Beam, Nozzle.transform.position, transform.rotation);
                audioSource[0].Play();
                DroidBeam.transform.parent = this.transform;
               timer = 0;
            }
        }

        //This section checks if a droid has been hit more than hitLimit number of times
        if (hitCounter > hitLimit) {
            Explosion.SetActive(true);
            inPosition = false;
            this.gameObject.AddComponent<Rigidbody>().useGravity = true;
            audioSource[2].Play();
            Destroy(this.gameObject,3);
        }

        //This part turns the particle system off after some time
        if (isParticleOn) {
            particleTimer += Time.deltaTime;
            if (particleTimer > particleLimit) {
                parSys.Stop();
                particleTimer = 0;
            }
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Beam") {
            hitCounter++;
            audioSource[1].Play();
            parSys.Play();
            isParticleOn = true;
        }
    }




}

