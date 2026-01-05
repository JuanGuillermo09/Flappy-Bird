using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Suelo : MonoBehaviour
{

    public Transform TramsformDelOtroSuelo;
    public Pajaro ScriptsPajaro;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (ScriptsPajaro.EstaMuerto == false && ScriptsPajaro.PartiaEmpesada)
        {

            transform.position = transform.position - new Vector3(0.8f * Time.deltaTime, 0, 0);

            if (transform.position.x <= -5)
            {
                transform.position = new Vector3(TramsformDelOtroSuelo.position.x + 5f, TramsformDelOtroSuelo.position.y, transform.position.z);
            }
        }


    }
}
