using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    // public Or private refrences
    // public float speed=3.5f;
    [SerializeField] //expose private variable in the inspector
    private float _speed = 5f; //use underscore for private variables
    [SerializeField]
    private GameObject _laserPrefab;
    [SerializeField]
    private float _fireRate = 0.15f;
    private float _canFire = -1f;

    [SerializeField]
    private int _lives = 3;
    private SpawnManager _spawnManager;
    // public float horizontalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //take the cuurent position of the player and print it to the console new position(0,0,0)
        transform.position = new Vector3(0, 0, 0);
        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();
        if (_spawnManager==null) {
            Debug.Log("The Spawn Manager"); 
        }
    }

    // Update is called once per frame
    void Update()
    {
        //get the vertical input from the player
        // transform.Translate(new Vector3(5, 0, 0)*0*3.5*real time);//not moving
        // transform.Translate(new Vector3(1, 0, 0)*horizontalInput*_speed*Time.deltaTime);//move the player to the right every second 5m/s
        // transform.Translate(new Vector3(0, 1, 0)*verticalInput*_speed*Time.deltaTime);//move the player to the right every second 5m/s
        // transform.Translate(Vector3.right * _speed *horizontalInput* Time.deltaTime);//move the player to the right every second 5m/s
        // transform.Translate(Vector3.up * _speed *verticalInput* Time.deltaTime);//move the player to the right every second 5m/s
        cal();
        if (Input.GetKeyDown(KeyCode.Space) && Time.time > _canFire)
        {
            FireLaser();
        }


    }
    void cal()
    {
        float horizontalInput = Input.GetAxis("Horizontal");//get the horizontal input from the player
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(horizontalInput, verticalInput, 0);
        transform.Translate(direction * _speed * Time.deltaTime);//move the player to the right every 
                                                                 // second 5m/s
                                                                 // if (transform.position.y >= 0) //if the player is above the top of the screen
                                                                 // {
                                                                 //     transform.position = new Vector3(transform.position.x, 0, 0); //set the player's position to the top of the screen
                                                                 // }
                                                                 // else if (transform.position.y <= -3.8f) //if the player is below the bottom of the screen
                                                                 // {
                                                                 //     transform.position = new Vector3(transform.position.x, -3.8f, 0); //set the player's position to the bottom of the screen
                                                                 // }
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -3.8f, 0), 0);

        if (transform.position.x > 11.3f) //if the player is beyond the right edge of the screen
        {
            transform.position = new Vector3(-11.3f, transform.position.y, 0); //teleport the player to the left edge of the screen
        }
        else if (transform.position.x < -11.3f) //if the player is beyond the left edge of the screen
        {
            transform.position = new Vector3(11.3f, transform.position.y, 0); //teleport the player to the right edge of the screen
        }
    }
    void FireLaser()
    {

        _canFire = Time.time + _fireRate;
        // Debug.Log("Space key was pressed.");
        Instantiate(_laserPrefab, transform.position + new Vector3(0, 1.05f, 0), Quaternion.identity);
    }

    public void Damage()
    {
        _lives--;

        // check if dead, destroy us
        if (_lives < 1)
        {
            _spawnManager.OnPlayerDeath();
            
            Destroy(this.gameObject);
        }
    }
}
