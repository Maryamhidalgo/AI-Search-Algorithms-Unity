using Assets.Scripts.DataStructures; //contiene estructuras de datos como el BoardInfo o CellInfo
using UnityEngine;
//controlar el movimiento del personaje utilizando pathfinding y locomoción

namespace Assets.Scripts
{
    [RequireComponent(typeof(Locomotion))] //Asegura que el objeto tenga un componente Locomotion
    public class CharacterBehaviour: MonoBehaviour
    {
        
        protected Locomotion LocomotionController; //Controla el movimiento del personaje.
        protected AbstractPathMind PathController; 
        public BoardManager BoardManager { get; set; } //Referencia al gestor del mapa (donde se generan obstáculos y objetivos).
        protected CellInfo currentTarget; //Celda objetivo a la que se dirige el personaje.

        void Awake()
        {

            PathController = GetComponentInChildren<AbstractPathMind>(); //busca un componente AbstractPathMind dentro del personaje , Este componente se encarga del cálculo del camino
            PathController.SetCharacter(this); //Asigna este personaje al PathController
            LocomotionController = GetComponent<Locomotion>(); //Obtiene el componente Locomotion, que controla el movimiento.
            LocomotionController.SetCharacter(this); //Asigna este personaje al LocomotionController.



        }

        void Update()
        {
            if (BoardManager == null) return; //Si el BoardManager no está asignado, no hace nada.
            if (LocomotionController.MoveNeed) //Si el personaje necesita moverse:
            {

                var boardClone = (BoardInfo)BoardManager.boardInfo.Clone(); //Clona la información del tablero (BoardInfo).
                LocomotionController.SetNewDirection(PathController.GetNextMove(boardClone,LocomotionController.CurrentEndPosition(),new [] {this.currentTarget})); //Obtiene la siguiente dirección de movimiento  PathController.GetNextMove(). y Actualiza la dirección del personaje con LocomotionController.SetNewDirection().
            }
        }

       

        public void SetCurrentTarget(CellInfo newTargetCell) //Permite cambiar el objetivo del personaje.
        {
            this.currentTarget = newTargetCell; //Recibe una celda objetivo (CellInfo) y la guarda en currentTarget.
        }
    }
}

