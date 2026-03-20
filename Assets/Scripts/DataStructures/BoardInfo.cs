using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scripts.DataStructures
{
    public class BoardInfo : ICloneable //BoardInfo: Clase que almacena la información del tablero. ICloneable: Permite clonar el estado del tablero.
    {
        public BoardInfo(int columns, int rows, BoardManager manager) //Constructor: Inicialización de la Clase
        {
            this.NumColumns = columns; //Inicializa las dimensiones del tablero (columns, rows).
            this.NumRows = rows;
            this.CellInfos = new CellInfo[columns, rows]; //matriz CellInfos para almacenar la información de cada celda.
            this.manager = manager; //Guarda una referencia al BoardManager (quien maneja la generación del mapa

        }
        
        private BoardManager manager; 
        public int NumColumns { get; private set; }
        public int NumRows { get; private set; }
        public CellInfo[,] CellInfos { get; set; }
        private CellNode firstNode;



        public List<EnemyBehaviour> Enemies // Obtiene todos los enemigos activos en la escena.
        {
            get { return GameObject.FindObjectsOfType<EnemyBehaviour>().ToList(); }
            set { }
        }

        public List<PlaceableItem> ItemsOnBoard //Devuelve una lista con todos los objetos colocados en el tablero
        {
            get
            {
                return (from CellInfo cell in this.CellInfos where cell.ItemInCell != null select cell.ItemInCell).ToList();
            }
        }

        public CellInfo Exit //Obtener la Celda de la Salida (GOAL)

        {
            get
            {
                return (from CellInfo cell in this.CellInfos where cell.ItemInCell != null && cell.ItemInCell.Type==PlaceableItem.ItemType.Goal select cell).First();
                // x cada celda de la lista CellInfo devulve una celda que no este vacia y cuyo tipo sea goal. Una vez aplicada la condición where, seleccionamos (select) la celda que cumple con los requisitos.Toma la primera celda que cumple con las condiciones y la devuelve como resultado.
            }
        }

        public CellInfo CellWithItem(string tag) //Buscar una Celda con un Objeto Específico
        {
            return (from CellInfo cell in this.CellInfos
                where cell.ItemInCell != null && cell.ItemInCell.Tag == tag
                select cell).First();
        }

        public List<CellInfo> EmptyCells //Obtener Lista de Celdas Vacías
        {
            get
            {
                return (from CellInfo cell in this.CellInfos where cell.ItemInCell == null select cell).ToList();
            }
        }

        private void CleanBoard() //Limpia el Tablero
        {
            this.CellInfos = new CellInfo[this.NumColumns, this.NumRows]; //Reinicia el tablero eliminando todos los objetos. Crea una nueva matriz de CellInfo para representar cada celda.
            //Instantiate Board and set boardHolder to its transform.
            //Loop along x axis, starting from -1 (to fill corner) with floor or outerwall edge tiles.
            for (var x = 0; x < this.NumColumns; x++)
            {
                //Loop along y axis, starting from -1 to place floor or outerwall tiles.
                for (var y = 0; y < this.NumRows; y++)
                {
                    this.CellInfos[x, y] = new CellInfo(x, y);
                }
            }
            
        }

        private void LayoutWallAtRandom(int minWalls, int maxWalls) //Genera muros en posiciones aleatorias.
        {
            var numWalls = UnityEngine.Random.Range(minWalls, maxWalls);
            while (numWalls > 0) // Reduce numWalls hasta llegar a 0 para asegurarse de que coloca la cantidad correcta.
            {
                var toTestCol = UnityEngine.Random.Range(0, this.CellInfos.GetLength(0));
                var toTestRow = UnityEngine.Random.Range(0, this.CellInfos.GetLength(1));
                if (!this.CellInfos[toTestCol, toTestRow].Walkable) continue; //Verifica que la celda sea transitable(Walkable).
                this.CellInfos[toTestCol, toTestRow].ChangeToNoWalkable();
                numWalls--;
            }
        }

        private void LayoutItemsAtRandom(int minLever, int maxLever)
        {
            var emptyCells = this.EmptyCells;
            var objectCount = Random.Range(minLever, Math.Min(maxLever, emptyCells.Count - 1));

            //Instantiate objects until the randomly chosen limit objectCount is reached
            for (var i = 0; i < objectCount; i++)
            {
                var cell = emptyCells[UnityEngine.Random.Range(0, emptyCells.Count)];

                var itemInfo = new PlaceableItem("Object_" + i, PlaceableItem.ItemType.Lever);

                GeneratePrerequisites(itemInfo);

                cell.ItemInCell = itemInfo;
                emptyCells = this.EmptyCells;
            }

        }

        private void LayoutEnemiesAtRandom(int numEnemies) //coloca aleatoriamente enemigos en el tablero
        {
            var emptyCells = this.EmptyCells;
            

            //Instantiate objects until the randomly chosen limit objectCount is reached
            for (var i = 0; i < numEnemies; i++)
            {
                var cell = emptyCells[UnityEngine.Random.Range(0, emptyCells.Count)];
                
                var itemInfo = new PlaceableItem("Enemy_" + i, PlaceableItem.ItemType.Enemy);
                var enemy = GameObject.Instantiate(manager.enemyTile,cell.GetPosition,//new Vector3(cell.GetPosition.x, cell.GetPosition.y, 0),
                    Quaternion.identity);
                enemy.name = "Enemy_" + i;
                enemy.GetComponent<EnemyBehaviour>().BoardManager = manager;
                var itemlogic = enemy.GetComponentInChildren<ItemLogic>();
                itemlogic.PlaceableItem = itemInfo;

                
                emptyCells = this.EmptyCells;
                GameManager.instance.ActiveEnemies.Add(enemy);
            }

        }

        private void LayoutGoalAtRandom(bool forPlanner) //coloca el objetivo del nivel en una celda vacía aleatoria.
        {
            var emptyCells = this.EmptyCells;
            var goalCell = emptyCells[Random.Range(0, emptyCells.Count)];
            goalCell.ItemInCell = new PlaceableItem("Goal", PlaceableItem.ItemType.Goal);
            if (forPlanner)
            {
                GeneratePrerequisites(goalCell.ItemInCell);
            }
        }
        private void GeneratePrerequisites(PlaceableItem item) //Define qué objetos deben activarse antes de acceder a otro.
        {
            var values = new HashSet<int>();
            var value = 0;
            var generatedObjects = this.ItemsOnBoard;

            do
            {
                value = UnityEngine.Random.Range(-1, generatedObjects.Count - 1);
                if (value >= 0)
                {
                    values.Add(value);
                }
            } while (value >= 0);
            foreach (var i in values)
            {
                item.Preconditions.Add(generatedObjects[i]);
            }
        }
        public void SetupBoard(int seed, bool forPlanner, BoardManager.Count wallCount, BoardManager.Count leverCount, int enemyCount) //Genera el Tablero
        {
            Random.InitState(seed); //Inicializa el tablero con una semilla aleatoria (seed).
            //Creates the outer walls and floor.
            CleanBoard(); //Limpia el tablero (CleanBoard()).


            //Instantiate a random number of wall tiles based on minimum and maximum, at randomized positions.
            LayoutWallAtRandom(wallCount.minimum, wallCount.maximum); //Coloca muros aleatorios 

            if (forPlanner)
            {
                //Instantiate a random number of food tiles based on minimum and maximum, at randomized positions.
                LayoutItemsAtRandom(leverCount.minimum, leverCount.maximum);
            }

           

            LayoutGoalAtRandom(forPlanner); //Coloca la salida (GOAL).
            if (enemyCount > 0)
            {
                LayoutEnemiesAtRandom(enemyCount);
            }
        }

        public object Clone() //Clona el Estado del Tablero
        {
            var info = new BoardInfo(this.NumColumns, this.NumRows, this.manager) { CellInfos = (CellInfo[,])this.CellInfos.Clone() };

            return info;
        }

        
        public GameObject CreateGameObject(BoardManager boardManager) // Este método crea un objeto de juego (GameObject) que representa el tablero en Unity. Cada celda(CellInfo) del tablero se convierte en un objeto dentro de Unity.
        {
             
            var board = new GameObject("Board");
            foreach (var cellInfo in this.CellInfos)
            {
                var cellGO = cellInfo.CreateGameObject(boardManager);
                cellGO.transform.parent = board.transform.parent;
            }
            this.firstNode = new CellNode(CellInfos[0, 0]); //PREGUNTAR
            return board;

             
        }
    }
}
