using Assets.Scripts;
using Assets.Scripts.DataStructures;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Assets.Scripts.SampleMind
{
    public class BFSMind : AbstractPathMind
    {
        private List<Vector2> _path;

        public override Locomotion.MoveDirection GetNextMove(BoardInfo boardInfo, CellInfo currentPos, CellInfo[] goal)
        {
            if (this._path == null || this._path.Any())
            {
                this._path = BFSAlgorithm.FindPath(currentPos, goal[0]);
            }

            var nextCellNode = this._path.First();
            this._path.RemoveAt(0);
            var nextCellNodePosition = nextCellNode;
            var currentNodePosition = currentPos.GetPosition;

            if (currentNodePosition + Vector2.up == nextCellNodePosition)
                return Locomotion.MoveDirection.Up;
            else if (currentNodePosition + Vector2.right == nextCellNodePosition)
                return Locomotion.MoveDirection.Right;
            else if (currentNodePosition + Vector2.left == nextCellNodePosition)
                return Locomotion.MoveDirection.Left;
            else
                return Locomotion.MoveDirection.Down;
        }
    }
}

