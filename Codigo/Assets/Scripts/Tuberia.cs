using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tuberia : MonoBehaviour
{

    public Pajaro ScriptsPajaro;
    public Transform TransformDelPajaro;
    public bool HaSumadoPuntuacion = false;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(transform.position.x, Random.Range(-0.5f, 0.75f), transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {

        if (ScriptsPajaro.EstaMuerto == false && ScriptsPajaro.PartiaEmpesada)
        {
            transform.position = transform.position - new Vector3(0.8f * Time.deltaTime, 0, 0);

            if (transform.position.x <= -2.5)
            {
                transform.position = new Vector3(2.5f, Random.Range(-0.5f, 0.75f), transform.position.z);
                HaSumadoPuntuacion = false;
            }

        }

         
        if (TransformDelPajaro.position.x > transform.position.x && HaSumadoPuntuacion == false)
        {
            ScriptsPajaro.AumentarPuntuacion();
            HaSumadoPuntuacion = true;
        }

    }
}
