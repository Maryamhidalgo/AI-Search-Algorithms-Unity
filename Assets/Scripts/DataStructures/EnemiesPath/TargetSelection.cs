using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSelection : MonoBehaviour
{
    public Transform[] targets; // Array público de posibles objetivos hacia los cuales el objeto debe dirigirse.
    public Transform target;
    private Transform currentTarget; // Variable privada que almacenará el objetivo más cercano.
    public float moveSpeed = 5f; // Velocidad de movimiento del objeto.

    private void Start()
    {
        // Encuentra el jugador en la escena
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform; // Asignar al jugador como objetivo
        }
    }

    void Update()
    {
        // Asignamos el objetivo más cercano a la variable currentTarget.
        currentTarget = FindClosestTarget();

        // Si existe un objetivo válido, mueve el objeto hacia él.
        if (currentTarget != null)
        {
            MoveTowardsTarget(currentTarget);
        }
    }

    // Método que encuentra el objetivo más cercano entre los disponibles en el array 'targets'.
    Transform FindClosestTarget()
    {
        // Inicializamos la variable closestTarget en null y la distancia más cercana en un valor alto (Mathf.Infinity).
        Transform closestTarget = null;
        float closestDistance = Mathf.Infinity;

        // Iteramos a través de todos los posibles objetivos (targets) y calculamos la distancia desde el objeto a cada uno.
        foreach (Transform target in targets)
        {
            if (target == null) continue; // Comprobamos si el target es null para evitar errores al intentar acceder a él.

            // Calculamos la distancia entre el objeto actual y el objetivo (target).
            float distance = Vector3.Distance(transform.position, target.position);

            // Si la distancia a este objetivo es menor que la distancia más cercana, actualizamos el objetivo.
            if (distance < closestDistance)
            {
                closestDistance = distance; // Actualizamos la distancia más corta.
                closestTarget = target; // Asignamos este target como el más cercano.
            }
        }

        // Retornamos el objetivo más cercano, o null si no se encontró ninguno válido.
        return closestTarget;
    }

    // Método que mueve el objeto hacia el objetivo especificado.
    void MoveTowardsTarget(Transform target)
    {
        // Usamos el método Vector3.MoveTowards para mover el objeto hacia la posición del objetivo de manera suave.
        transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
    }
}