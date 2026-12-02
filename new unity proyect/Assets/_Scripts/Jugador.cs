using UnityEngine;

public class Jugador : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] public int limiteX =24;
    [SerializeField] public float velocidadPaddle = 10.15f;
    Vector3 mousePos2D;
    Vector3 mousePos3D;
    //Transform transform;
    
    void Start()
    {
       // transform = this.gameObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
      //  mousePos2D = Input.mousePosition;
      //  mousePos3D.z = -Camera.main.transform.position.z;
       // mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);


      /*  if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector3.up * velocidadPaddle * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector3.down * velocidadPaddle * Time.deltaTime);
        }*/

        transform.Translate(Input.GetAxis("Horizontal") * Vector3.down * velocidadPaddle * Time.deltaTime);
        Vector3 pos = transform.position;
        //pos.x = mousePos3D.x;
        if (pos.x < -limiteX)
        {
            pos.x = -limiteX;
        }
        else if (pos.x > limiteX)
        {
            pos.x = limiteX;
        }
        transform.position = pos;
        
    }
}
