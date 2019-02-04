using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroidBehavior : MonoBehaviour {

    public bool inPosition;
    public bool dispatch;
    private bool isParticleOn;
    private bool isHalfLife;
    private bool isDestroyed;
    public bool[] state = {false,false,false,false,false};
    public bool isLightning;

    public float rotationSpeed;
    private float timer;
    public float timeLimit;
    public float particleLimit;
    private float particleTimer;
    public float speed = 1;

    //public float dist;
    //public float distLimit;
    //public float droidSpeed;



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

        timeLimit = Random.Range(3f, 6f);
        dispatch = GameObject.Find("Camera (eye)").GetComponent<PlayerManager>().dispatch;
        //player = GameObject.Find("Camera (eye)");
        player = GameObject.Find("Lightsaber_new");

        if (player) {
            Vector3 direction = player.transform.position - transform.position;
            Vector3 newDir = new Vector3(direction.x, 0, direction.z);
            transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, newDir, rotationSpeed * Time.deltaTime, 0.0f));
        }
        else {
            Debug.Log("Did not find player");
        }

        // here the droid would move towards the center space 
        //if (dispatch && state[1] || state[2] || state[3] || state[4]) {
        //    transform.position += transform.forward * speed * Time.deltaTime;
        //}
        if (dispatch) {
            transform.position += transform.forward * speed * Time.deltaTime;
            audioSource[3].Play();
        }

        //test movement
        if (Input.GetKey(KeyCode.Alpha2)) {
            transform.position += transform.forward * speed* Time.deltaTime;
        }

        //test shot
        if (Input.GetKeyDown(KeyCode.Space)) {
            GameObject.Instantiate(Beam, Nozzle.transform.position, transform.rotation);
            audioSource[0].Play();
        }
        //test Explosion
        if (Input.GetKeyDown(KeyCode.Alpha1)) {
            Explosion.SetActive(true);
            //Rigidbody rig = this.gameObject.AddComponent<Rigidbody>();
            //rig.useGravity = true;
            inPosition = false;
            isDestroyed = true;
            audioSource[2].Play();
            Destroy(this.gameObject,3);
        }
        //Here when the droids get the dispatch signal from the playerManager the ones that have been spawned will move towards the player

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
            this.gameObject.AddComponent<Rigidbody>().useGravity = true; 
            inPosition = false;
            isDestroyed = true;
            audioSource[2].Play();
            Destroy(this.gameObject,3);
        }
        if (isLightning) {
            this.gameObject.AddComponent<Rigidbody>().useGravity = true;
            inPosition = false;
            isDestroyed = true;
            audioSource[2].Play();
            Destroy(this.gameObject, 3);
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

        if (other.name == ("center")) {
            state[0] = true;
            inPosition = true;
            speed = 0;
            dispatch = false;
        }
        if (other.name == ("door1")) {
            state[1] = true;
        }
        if (other.name == ("door2")) {
            state[2] = true;
        }
        if (other.name == ("door3")) {
            state[3] = true;
        }
        if (other.name == ("door4")) {
            state[4] = true;
        }
        if (other.tag == "End") {
            audioSource[1].Play();
            parSys.Play();
            isParticleOn = true;
        }

    }

    private void OnTriggerExit(Collider other) {
        if (other.name == ("center")) {
            state[0] = false;
            inPosition = false;
        }
        if (other.name == ("door1")) {
            state[1] = false;

        }
        if (other.name == ("door2")) {
            state[2] = false;
        }
        if (other.name == ("door3")) {
            state[3] = false;
        }
        if (other.name == ("door4")) {
            state[4] = false;
        }
    }


}

