using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    private float startPos;
    public GameObject cam;
    public float parallaxEffect; //the speed of the background moves relative to the camera


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        //Calculates the distance background move based on cam movement
        float distance = cam.transform.position.x * parallaxEffect; 
        // 0 = move with the camera || 1 = wont move || 0.5 = half

        transform.position =  new Vector3(startPos + distance, transform.position.y, transform.position.z);
    }
}
