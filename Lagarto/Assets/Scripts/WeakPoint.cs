using UnityEngine;

public class WeakPoint : MonoBehaviour
{
    //Si está activa esta variable, al golpear este punto débil la lengua se recoge en vez de tirar del jugador
    public bool evitarMoverAlDerrotar = true;

    EnemyMovement enemy;

    void Awake() //Obtiene el script de EnemyMovement (donde se almacena la lógica)
    {
        enemy = GetComponentInParent<EnemyMovement>();
    }

    public bool AlcanzadoPorLengua() //Si la lengua del player toca este weakPoint, esta variable se activará (pondrá true)
    {
        if (!enemy) return false; //No devolverá nada si no hay enemigo
        enemy.Derrotar(); //Mata al enemigo
        return evitarMoverAlDerrotar; //Devuelve si queremos que el player se enganche al enemigo
    }
}
