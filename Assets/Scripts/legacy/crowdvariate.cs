using UnityEngine;

public class crowdvariate : MonoBehaviour
{
    public Material neutral;
    public Material cheer;
    private bool rand;
    private int count;
    float inc;
	public Renderer rend;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		// randomize between neutral and cheering material
        rand = Random.Range(0, 2) > 0;
        if (rand) { GetComponent<Renderer>().material=neutral; } else {  GetComponent<Renderer>().material=cheer;}
        count = Random.Range(0, 20);
        inc = 1+(float).1;
		rend = GetComponent<Renderer>();
		// variate material color slightly
		Color baseColor = rend.material.color;
		float dx = Random.Range(-0.1f, 0.2f);
		float dy = Random.Range(-0.1f, 0.2f);
		float dz = Random.Range(-0.1f, 0.2f);
		Color newColor = new Color(baseColor.r - dx, baseColor.g - dy, baseColor.b - dz);
		rend.material.color = newColor;
    }

    // Update is called once per frame
    void Update() {
		// slight up and down movement to simulate crowd movement
        if (!rand) { 
			count += 1; 
			transform.Translate(Vector3.up*(float).01*(float).5*inc, Space.World); 
			if (count >10) { 
				transform.Translate(Vector3.up * -(float).01 * (float).5*2*inc, Space.World);
			} 
			if (count >=20) { 
				count = 0; inc = 1+Random.Range(0, 5) * (float).1; 
			} 
		}
    }
}
