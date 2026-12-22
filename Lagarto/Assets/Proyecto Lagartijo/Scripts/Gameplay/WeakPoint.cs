using UnityEngine;

public class WeakPoint : MonoBehaviour
{
    //Si está activa esta variable, al golpear este punto débil la lengua se recoge en vez de tirar del jugador
    public bool evitarMoverAlDerrotar = true;

    EnemyMovement enemy;
    bool golpeado;

    void Awake() //Obtiene el script de EnemyMovement (donde se almacena la lógica)
    {
        enemy = GetComponentInParent<EnemyMovement>();
    }

    public bool AlcanzadoPorLengua() //Si la lengua del player toca este weakPoint, esta variable se activará (pondrá true)
    {
        if (!enemy || golpeado) return false; //No devolverá nada si no hay enemigo
        golpeado = true;
        enemy.RegistrarGolpeWeakPoint(); //Registra el impacto y mata al enemigo cuando no queden weakpoints
        gameObject.SetActive(false);
        return evitarMoverAlDerrotar; //Devuelve si queremos que el player se enganche al enemigo
    }
}