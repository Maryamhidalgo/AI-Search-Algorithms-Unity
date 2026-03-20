using Assets.Scripts.DataStructures;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;


namespace Assets.Scripts
{
    public class BFSAlgorithm
    {

        private static BoardManager BoardManager => GameManager.instance.BoardManager;
        private static CellInfo ExitCell => BoardManager.boardInfo.Exit;
        private static CellNode ExitCellNode => new CellNode(ExitCell);

        public static List<Vector2> FindPath(CellInfo startCellInfo, CellInfo targetCellInfo) //metodo que recibe la el nodo dnd esta el personaje y el nodo exit . startcallinfo should be the first  cell i get this.Cell, target shpuld be exit
        {
          


           var startNode = new CellNode(startCellInfo);
           var targetNode = new CellNode(targetCellInfo);

            var queue = new List<CellNode>() { startNode }; // BFS usa una cola en lugar de una lista ordenada (voy añadiendo los q me quedan x explorar una vez explorados los quito)
            var visited = new List<CellNode>() { startNode }; //(añado todo los explorados)

              //visited.Add(startNode);

            while (queue.Any()) //mientras haya nodos por explorar
            {
                var current = queue.First();
               // visited.Add(startNode);
                //queue.Remove(current);
                queue.RemoveAt(0);

                if (current.GetDistance(targetNode) <= 1.0f)
                {
                   
                    return ReconstructPath(current, new CellNode(targetCellInfo));
                }

                
               
                 foreach (var neighbor in current.Cell.WalkableNeighbours(BoardManager.boardInfo))
                 {
                      if (neighbor == null || !neighbor.Walkable)
                          continue;

                     var neighborNode = new CellNode(neighbor);
                     var existinvisited = visited.Any(cellNode => cellNode.Cell.GetPosition.Equals(neighborNode.Cell.GetPosition)); //El método Any() en LINQ detiene la búsqueda en cuanto encuentra el primer elemento que satisface la condición. similar a un bucle con break cuando encuentra un resultado positivo.
                     if (existinvisited) continue;
                    //hacemos bucles completos para comrobar que no esta 
                     
                          queue.Add(neighborNode); // Añadir al final (simulando Enqueue)
                          visited.Add(neighborNode);
                          neighborNode.SetParent(current);
                     
                 }

               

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

    //Encuentra el camino más corto (en términos de número de pasos) desde la celda inicial hasta la meta.
    //Explora en anchura(nivel por nivel) para asegurar el camino más corto.
    //Evita visitar nodos ya explorados para no generar bucles.
}



