using UnityEngine;

public class Chuva : MonoBehaviour
{
    public GameObject bola;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.E))
        {
            Instantiate(bola, new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,gameObject.transform.position.z),Quaternion.identity);
        }
    }
}
