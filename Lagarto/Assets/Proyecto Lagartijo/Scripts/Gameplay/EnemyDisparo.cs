using System.Collections;
using UnityEditor;
using UnityEngine;

public class EnemyDisparo : MonoBehaviour
{
    public Transform disparoPunto;
    public GameObject prefabLaser;
    public GameObject player;
    public float velocidadLaser = 3;
    public float tiempoDisparo = 2;
    private Coroutine rutinaDisparo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        player = GameObject.Find("Player");
    }
    public void Disparo()
    {
        Debug.Log("SHOOT");
        Vector3 direccion = (player.transform.position - disparoPunto.position).normalized;
        GameObject laser = Instantiate(prefabLaser, disparoPunto.position, Quaternion.LookRotation(direccion));
        laser.GetComponent<Rigidbody>().linearVelocity = direccion * velocidadLaser;

        Debug.Log(player.transform.position);
        Debug.Log(direccion);
    }
private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            rutinaDisparo = StartCoroutine(ContadorDisparo());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (rutinaDisparo != null)
            {
                StopCoroutine(rutinaDisparo);
                rutinaDisparo = null;
            }
        }
    }

    IEnumerator ContadorDisparo()
    {
        while (true)
        {
            Disparo();

            yield return new WaitForSeconds(tiempoDisparo);
        }
    }
}
