using Assets.Scripts.DataStructures;
using UnityEngine;

namespace Assets.Scripts
{
    public abstract class AbstractPathMind: MonoBehaviour
    {
        protected CharacterBehaviour character;

        public abstract Locomotion.MoveDirection GetNextMove(BoardInfo boardInfo, CellInfo currentPos, CellInfo[] goals); //decidirá la dirección de movimiento en función de la información del tablero (BoardInfo), la posición actual (CellInfo) y los objetivos (goals).

        public void SetCharacter(CharacterBehaviour characterBehaviour) //asignar un objeto CharacterBehaviour a la variable character.
        {
            this.character = characterBehaviour;
        }
    }
}
