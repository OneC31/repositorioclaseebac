using UnityEngine;

public class Bola : MonoBehaviour
{
     bool isGameStarted=false;
     [SerializeField] public float velocidadBola = 15.15f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 posicionInicial = GameObject.FindGameObjectWithTag("Jugador").transform.position;
        posicionInicial.y +=3;
        this.transform.position = posicionInicial;
        this.transform.SetParent(GameObject.FindGameObjectWithTag("Jugador").transform);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)|| Input.GetButton("Fire1"))
         
         if (!isGameStarted)
         { 
            isGameStarted = true;
            this.transform.SetParent(null);
            this.GetComponent<Rigidbody>().linearVelocity = velocidadBola*Vector3.up;
         }
         {
                
            }
    }
}
