using System.Collections;
using UnityEditor;
using UnityEngine;

public class EnemyDisparo : MonoBehaviour
{
    public Transform disparoPunto;
    public GameObject prefabLaser;
    public Transform player;
    public float velocidadLaser = 10;
    public float tiempoDisparo = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Disparo()
    {
        Vector3 direccion = (player.position - disparoPunto.position).normalized;
        GameObject laser = Instantiate(prefabLaser, disparoPunto.position, Quaternion.LookRotation(direccion));
        laser.GetComponent<Rigidbody>().linearVelocity = direccion * velocidadLaser;
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.CompareTag("Player"))
    //    { 
            
    //    }
    //}
    //IEnumerator ContadorDisparo
    //{
    //    //Contador de tiempoDisparo
    //    //Disparo();
    //}
}
