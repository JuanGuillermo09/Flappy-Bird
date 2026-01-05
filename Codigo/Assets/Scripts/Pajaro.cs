using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Pajaro : MonoBehaviour
{
    public Rigidbody2D RigidBody2DDelPajaro;
    public bool EstaMuerto = false;
    public bool PartiaEmpesada = false;
    public ControladorCanvas ControladorCanvas;
    public int Puntuacion = 0;
    public TextMeshProUGUI TextoPuntuacion, TextoPuntuacionMenuMuerte, TextoPuntuacionMaxima;
    public GameObject MedallaBronce, MedallaPlata, MedallaOro;

    // Start is called before the first frame update
    void Start()
    {
        RigidBody2DDelPajaro.gravityScale = 0;
    }

    public void AumentarPuntuacion()
    {
        Puntuacion += 1;
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {
            PartiaEmpesada = true;
            RigidBody2DDelPajaro.gravityScale = 1;

            if (EstaMuerto == false)
            {
                RigidBody2DDelPajaro.velocity = new Vector2(0, 2.5f);
                RigidBody2DDelPajaro.SetRotation(30);
                //transform.rotation = Quaternion.Euler(0, 0, 30);
                //RigidBody2DDelPajaro.AddForce(new Vector2(0, 200));
            }
            else
            {
                // Reiniciar la escena
                // UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            }

        }

        TextoPuntuacion.text = Puntuacion.ToString();

        if (RigidBody2DDelPajaro.velocity.y < 0)
        {
            RigidBody2DDelPajaro.SetRotation(RigidBody2DDelPajaro.rotation -300 * Time.deltaTime);
            RigidBody2DDelPajaro.SetRotation(Mathf.Clamp(RigidBody2DDelPajaro.rotation, -90, 30));
        }

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //if (collision.gameObject.tag == "Suelo" | collision.gameObject.tag == "Tuberia")
        //{
        //    EstaMuerto = true;
        //}

        if (EstaMuerto == false)
        {

            EstaMuerto = true;
            RigidBody2DDelPajaro.velocity = new Vector2(0, 0);
            ControladorCanvas.Invoke("EnseñarMenuMuerte", 1f);
            TextoPuntuacionMenuMuerte.text = Puntuacion.ToString();
            GuardarPuntuacionMaxima();
            if (Puntuacion > 3)
            {
                MedallaOro.SetActive(true);
            }
            else if (Puntuacion > 2)
            {
                MedallaPlata.SetActive(true);
            }
            else if (Puntuacion > 1)
            {
                MedallaBronce.SetActive(true);
            }
        }

    }

    public void GuardarPuntuacionMaxima()
    {

        if(Puntuacion > PlayerPrefs.GetInt("PuntuacionMaxima", 0))
        {
            PlayerPrefs.SetInt("PuntuacionMaxima", Puntuacion);
        }

        TextoPuntuacionMaxima.text = PlayerPrefs.GetInt("PuntuacionMaxima").ToString();
    }
}
