using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Copos : MonoBehaviour
{
     [SerializeField] GameObject prefabCopos;
     [SerializeField] float segSpawn = 1.5f;
     [SerializeField] float limitIzquierdo;
     [SerializeField] float limitDerecho;

     // Start is called before the first frame update
     void Start()
     {
         StartCoroutine(enemySpawn());
     }

     IEnumerator enemySpawn()
     {
        while (true)
        {
            var lanzamiento = Random.Range(limitIzquierdo, limitDerecho);
            var posicion = new Vector3(lanzamiento, transform.position.y, transform.position.z);
            GameObject enemigo = Instantiate(prefabCopos, posicion, Quaternion.identity);
            yield return new WaitForSeconds(segSpawn);
            Destroy(enemigo, 5f);
        }
     }

     public void respawn()
     {
        StartCoroutine(enemySpawn());
     }

}
