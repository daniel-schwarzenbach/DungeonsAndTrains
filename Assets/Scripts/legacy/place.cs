using UnityEngine;

public class place : MonoBehaviour
{
    public GameObject placetowards;
    public GameObject placetowards180;
    public GameObject placetowards90;
    public GameObject placetowards270;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = -25; i <= 25; i += 1) { double x = 7.71, y = -25.81; for (int k = 0; k <= 17; k += 1) { Vector3 vec = new Vector3(((float)i+Random.Range(0,100)*(float).002), (float)x, (float)y); Instantiate(placetowards, vec, placetowards.transform.rotation); x -= .41;y += .41; } }
        for (int i = -25; i <= 25; i += 1) { double x = 7.71, y = 25.81; for (int k = 0; k <= 17; k += 1) { Vector3 vec = new Vector3(((float)i + Random.Range(0, 100) * (float).002), (float)x, (float)y); Instantiate(placetowards, vec, placetowards180.transform.rotation); x -= .41; y -= .41; } }
        for (int i = -17; i <= 17; i += 1) { double x = 8.11, y = -34.81 ; for (int k = 0; k <= 17; k += 1) { Vector3 vec = new Vector3((float)y, (float)x, ((float)i + Random.Range(0, 100) * (float).002)); Instantiate(placetowards, vec, placetowards90.transform.rotation); x -= .41; y += .41; } }
        for (int i = -17; i <= 17; i += 1) { double x = 8.11, y =  34.81 ; for (int k = 0; k <= 17; k += 1) { Vector3 vec = new Vector3((float)y, (float)x, ((float)i + Random.Range(0, 100) * (float).002)); Instantiate(placetowards, vec, placetowards270.transform.rotation); x -= .41; y -= .41; } }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
