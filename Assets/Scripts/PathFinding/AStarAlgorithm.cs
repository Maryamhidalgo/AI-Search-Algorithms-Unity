using Assets.Scripts.DataStructures;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts
{
    public class AStarAlgorithm
    {
        public const float MyConst = 3.0f;
        public static float MyValue = 0.0f;

        private static BoardManager BoardManager => GameManager.instance.BoardManager;
        private static CellInfo ExitCell => BoardManager.boardInfo.Exit;
        private static CellNode ExitCellNode => new CellNode(ExitCell);

        public static List<Vector2> FindPath(CellInfo startCellInfo, CellInfo targetCellInfo) //metodo que recibe la el nodo dnd esta el personaje y el nodo exit . startcallinfo should be the first  cell i get this.Cell, target shpuld be exit
        {
            // Convertimos las celdas en nodos (CellNode)

            var startNode = new CellNode(startCellInfo);
            var targetNode = new CellNode(targetCellInfo);

            var OpenNodes = new List<CellNode>() { startNode };  // Lista de nodos por explorar, A ado el 00.  lista que contiene los nodos que a n no han sido explorados, comenzando con el nodo de inicio (startNode).
            var ClosedNodes = new List<CellNode>();  // Lista de nodos explorados 



            while (OpenNodes.Any()) //mientras haya nodos por explorar
            {
                var current = OpenNodes.First(); //a ado el primero de la lista

                //Marcar el nodo como explorado y moverlo a ClosedNodes.
                ClosedNodes.Add(current);
                OpenNodes.Remove(current);

                var neighbours = current.Cell.WalkableNeighbours(BoardManager.boardInfo);


                if (current.GetDistance(ExitCellNode) <= 1.0f)
                {
                    return ReconstructPath(current, new CellNode(targetCellInfo));
                }


                for (int i = 0; i < neighbours.Length; i++) //si WalkableNeighbours devuelve un arreglo o lista
                {
                    var neighbor = neighbours[i]; // Acceder al vecino usando el  ndice

                    if (neighbor == null || !neighbor.Walkable) //si no hay celdas vecinas,  o si no son transitables, seguir con la siguiente celda 
                        continue;

                    var neighborNode = new CellNode(neighbor); // Crear un nodo para la celda vecina

                    var existsInClosedNodes = ClosedNodes.Any(cellNode => cellNode.Cell.GetPosition.Equals(neighborNode.Cell.GetPosition)); //verifica si est  en los nodos cerrados

                    if (existsInClosedNodes) continue;

                    var costToNeighbor = current.G + CellInfo.WalkCost; // g es el del padre m s el costo del vecino
                    neighborNode.G = costToNeighbor; //actualizo el costo G
                    neighborNode.SetH(neighborNode.GetDistance(targetNode)); //calculo H y la actualizo
                    neighborNode.SetParent(current); // asigno el nodo actual como el padre




                    var inOpenNodes = OpenNodes.FirstOrDefault(cellNode => cellNode.Cell.GetPosition.Equals(neighborNode.Cell.GetPosition)); //verifica si ya est  en OpenNodes
                    if (inOpenNodes == null)
                    {
                        OpenNodes.Add(neighborNode);
                    }
                    else if (costToNeighbor < inOpenNodes.G)
                    {
                        inOpenNodes.G = neighborNode.G;
                        inOpenNodes.Parent = neighborNode.Parent;
                    }

                }

                OpenNodes.Sort((a, b) => a.F.CompareTo(b.F)); // ordenar los nodos abiertos por F
            }
            return default;
        }


        private static List<Vector2> ReconstructPath(CellNode currentNode, CellNode goalNode)
        {
            var path = new List<Vector2>
            {
                goalNode.Cell.GetPosition
            };
            while (currentNode.Parent != null)
            {
                path.Add(currentNode.Cell.GetPosition);
                currentNode = currentNode.Parent;
            }


            path.Reverse();
            return path;
        }


    }
}