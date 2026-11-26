using UnityEngine;
using UnityEngine.AI;

// Prueba de estres de NavMesh: F2 = 10 guardias, F3 = 50, F4 = 100 (en total).
public class GuardSpawner : MonoBehaviour
{
    [SerializeField] private GameObject guardTemplate; // el NPC_Guard de la escena
    [SerializeField] private float radio = 30f;

    private int total = 1; // el guardia original

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F2)) SpawnHasta(10);
        if (Input.GetKeyDown(KeyCode.F3)) SpawnHasta(50);
        if (Input.GetKeyDown(KeyCode.F4)) SpawnHasta(100);
    }

    private void SpawnHasta(int objetivo)
    {
        while (total < objetivo)
        {
            Vector2 c = Random.insideUnitCircle * radio;
            Vector3 p = transform.position + new Vector3(c.x, 0f, c.y);
            if (NavMesh.SamplePosition(p, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            {
                GameObject g = Instantiate(guardTemplate, hit.position, Quaternion.identity);
                g.name = "NPC_Guard_" + total;
                total++;
            }
        }
        Debug.Log("Guardias en escena: " + total);
    }
}