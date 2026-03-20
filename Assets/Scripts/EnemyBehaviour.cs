using System.Collections;
using System.Collections.Generic;
using Assets.Scripts;
using Assets.Scripts.DataStructures;
using UnityEngine;

namespace Assets.Scripts
{
 
    [RequireComponent(typeof(Locomotion))] //asegurarse de que el objeto al que se adjunta EnemyBehaviour tiene los componentes Locomotion y Rigidbody2D.
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyBehaviour : CharacterBehaviour //Hereda de CharacterBehaviour, lo que significa que EnemyBehaviour puede utilizar propiedades y métodos de CharacterBehaviour.
    {


        public CellInfo CurrentPosition() //Devuelve la celda (CellInfo) en la que está el enemigo dentro del BoardManager.
        {
            return BoardManager.boardInfo.CellInfos[(int)transform.position.x, (int)transform.position.y];
        }

        void Awake()
        {

            PathController = GetComponentInChildren<AbstractPathMind>(); //Busca un componente AbstractPathMind en los hijos del enemigo y lo asigna a PathController. maneja la IA de navegación del enemigo.
            PathController.SetCharacter(this); //Asigna este enemigo (this) al PathController para que pueda controlarlo.
            LocomotionController = GetComponent<Locomotion>();
            LocomotionController.SetCharacter(this); //Asigna este enemigo al LocomotionController, que probablemente maneja el movimiento.



        }

        void Update()
        {
            if (BoardManager == null) return;
            if (LocomotionController.MoveNeed) //Si el enemigo necesita moverse, entonces se ejecuta la lógica de movimiento.
            {


                LocomotionController.SetNewDirection(PathController.GetNextMove(BoardManager.boardInfo, //Obtiene la siguiente dirección de movimiento desde PathController y la establece en LocomotionController
                    LocomotionController.CurrentEndPosition(), null));//Si es así, obtiene la próxima dirección de PathController y la pasa a LocomotionController.
            }
        }




    }
}