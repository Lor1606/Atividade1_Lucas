using UnityEngine;

public class Controle : MonoBehaviour
{
    Rigidbody rb;
    public float speed = 4f;
    public float pulo = 500f;
    public GameObject plano;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float H = Input.GetAxis("Horizontal");
        float V = Input.GetAxis("Vertical");
        float J = Input.GetAxis("Jump");
        float xPlanoPosition = plano.transform.position.x;
        float xPlanoScale = plano.transform.localScale.x;
        float maxPositionX = xPlanoScale;
        Debug.Log("Valor:" + maxPositionX.ToString());
        Debug.Log("Valor movimento:" + H.ToString());
        Vector3 playerPosition = gameObject.transform.position;

        Vector3 planePosition = plano.transform.position;

        Vector3 planeScale = plano.transform.localScale;

        if (transform.position.x <= maxPositionX  && transform.position.x >= -maxPositionX)
        {
            transform.Translate(H * Time.deltaTime * speed, 0,0);
        }
        if(transform.position.z <= 9.5 && transform.position.z >= -9.5)
        {
            transform.Translate(0, 0, V * Time.deltaTime * speed);
        }
        rb.AddForce(0,J*pulo * Time.deltaTime,0,ForceMode.Impulse);
    }
}
