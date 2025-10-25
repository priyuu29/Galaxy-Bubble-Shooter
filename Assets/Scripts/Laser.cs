using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float _speed = 8.0f; // Speed of the laser

    // Update is called once per frame
    void Update()
    {
        // translate the laser upwards
        // transform.Translate(Vector3.up * Time.deltaTime);
        transform.Translate(Vector3.up * _speed * Time.deltaTime);
        // if the laser goes off the screen, destroy it
        if (transform.position.y > 8f)
        {
            Destroy(this.gameObject);
        }
        
    }
}
