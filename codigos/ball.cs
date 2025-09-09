using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ball : MonoBehaviour
{
    public GameObject yo;
    [Header("descuentos")]
    public GameObject quince, veinte, veinteycinco, treintaycinco;

    [Header("Niveles")]
    public GameObject lv1, lv2, lv3, lv4, final;

    [Header("Premios")]
    public GameObject quin, vein, veinci, treinci, carb;

    [Header("Resultados")]
    public Text[] cantidades;
    private int n=0;
    private int m=0;
    private int o=0;
    private int p=0;

    // Se inicia la posición de la bola y se establece el 0 en el contador de premios
    void Start()
    {
        transform.position = new Vector3((Random.Range(-1.5f, 1.5f)), 4f, 100f);
        cantidades[0].text = ""+n;
        cantidades[1].text = ""+m;
        cantidades[2].text = ""+o;
        cantidades[3].text = ""+p;
    }    

    // Cada que colisione con una de las 3 opciones del juegue va a cambiar de descuento o mostrar el premio
    void OnTriggerEnter2D(Collider2D other)
    {
        // si no cae en el descuento si no que cae en agujero negro pasa a otro descuento

        if(other.CompareTag("sig"))
        {
            quince.SetActive(false);
            veinte.SetActive(true);
            transform.position = new Vector3((Random.Range(-1.5f, 1.5f)), 6f, 100f);
            lv1.SetActive(false);
            lv2.SetActive(true);
            carb.SetActive(false);
        }
        if(other.CompareTag("sig2"))
        {
            veinteycinco.SetActive(true);
            veinte.SetActive(false);
            transform.position = new Vector3((Random.Range(-1.5f, 1.5f)), 6f, 100f);
            lv2.SetActive(false);
            lv3.SetActive(true);
            carb.SetActive(false);
        }
        if(other.CompareTag("sig3"))
        {
            treintaycinco.SetActive(true);
            veinteycinco.SetActive(false);
            transform.position = new Vector3((Random.Range(-1.5f, 1.5f)), 6f, 100f);
            lv3.SetActive(false);
            lv4.SetActive(true);
            carb.SetActive(false);
        }

        // si cae en el agujero negro estando activo el 35%, el usuario pierde (Se muestra un carbon haciendo
        // alusión a que se porto mal y por eso no gano XD)
        if(other.CompareTag("sig4"))
        {
            treintaycinco.SetActive(false);
            transform.position = new Vector3((Random.Range(-1.5f, 1.5f)), 6f, 100f);
            lv4.SetActive(false);
            final.SetActive(true);
            carb.SetActive(true);
            yo.SetActive(false);
        }
        else{
            carb.SetActive(false);
        }

        // Si cae en un descuento se muestra este como premio y se pasa a la pantalla de registro de premios

        if(other.CompareTag("quince"))
        {
            n += 1;
            final.SetActive(true);
            quin.SetActive(true);
            yo.SetActive(false);
            carb.SetActive(false);
            cantidades[0].text = ""+n;
        }
        if(other.CompareTag("veinte"))
        {
            m += 1;
            final.SetActive(true);
            vein.SetActive(true);
            yo.SetActive(false);
            carb.SetActive(false);
            cantidades[1].text = ""+m;
        }  
        if(other.CompareTag("veintecinco"))
        {
            o += 1;
            final.SetActive(true);
            veinci.SetActive(true);
            yo.SetActive(false);
            carb.SetActive(false);
            cantidades[2].text = ""+o;
        }  
        if(other.CompareTag("treintecinco"))
        {
            p +=1;
            final.SetActive(true);
            treinci.SetActive(true);
            yo.SetActive(false);
            carb.SetActive(false);
            cantidades[3].text = ""+p;
        }  
    }

    // Se reinicia el juego

    public void reinicio()
    {
        transform.position = new Vector3((Random.Range(-1.5f, 1.5f)), 4f, 100f);
        lv1.SetActive(true);
        lv2.SetActive(false);
        lv3.SetActive(false);
        lv4.SetActive(false);
        quince.SetActive(true);
        veinte.SetActive(false);
        veinteycinco.SetActive(false);
        treintaycinco.SetActive(false);
        final.SetActive(false);
    }
}
