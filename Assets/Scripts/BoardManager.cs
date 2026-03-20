using System;
using System.Collections.Generic;
using System.Linq;
//Utilizados para manejar listas y otras estructuras.
using Assets.Scripts.DataStructures; //Contiene estructuras de datos como BoardInfo y CellInfo.
using UnityEngine;
//Allows us to use Lists.
using Random = UnityEngine.Random; //Tells Random to use the Unity Engine random number generator.

// generar el mapa en Unity de forma procedural


namespace Assets.Scripts
{
    public class BoardManager : MonoBehaviour
    {
        // Using Serializable allows us to embed a class with sub properties in the inspector.
        [Serializable]
        public class Count //Clase auxiliar que define un rango de valores (mínimo y máximo).
        {
            public int minimum; //Minimum value for our Count class.
            public int maximum; //Maximum value for our Count class.


            //Assignment constructor.
            public Count(int min, int max)
            {
                minimum = min;
                maximum = max;
            }
        }


        public int columns = 10; //Number of columns in our game board.
        public int rows = 10; //Number of rows in our game board.
        public Count wallCount = new Count(5, 9); //Lower and upper limit for our random number of walls per level. // muros y palancas se generan aleatoriamente dentro del rango definido
        public Count leverCount = new Count(3, 6); //Lower and upper limit for our random number of food items per level. // muros y palancas se generan aleatoriamente dentro del rango definido

        public GameObject exit; //Prefab to spawn for exit.
        public GameObject floorTile; //Array of floor prefabs.
        public GameObject wallTile; //Array of wall prefabs.
        public GameObject leverTile; //Array of lever prefabs.
        public GameObject enemyTile; //Enemy Tile
        public GameObject outerWallTile; //Array of outer tile prefabs.

        private Transform boardHolder; //A variable to store a reference to the transform of our Board object. Referencia al Transform del tablero.
        public BoardInfo boardInfo; //Objeto que contiene información detallada del tablero (posición de elementos, obstáculos, etc.).

        public const float TileSize = 1.0f; // Define el tamaño de cada celda del tablero (por defecto 1.0f unidades en Unity).


        public void SetupScene(int seed, bool forPlanner, int enemyCount) //Inicializa el tablero con los valores definidos
        {
            this.boardInfo = new BoardInfo(columns, rows, this); //Crea un objeto BoardInfo, que manejará los detalles del tablero.
            this.boardInfo.SetupBoard(seed, forPlanner, this.wallCount, this.leverCount, enemyCount); //lama a SetupBoard(), que se encarga de colocar muros, palancas y enemigos en el mapa
        }


        public void GenerateMap() //Llama a CreateGameObject(this) en boardInfo, lo que 
        {
            this.boardInfo.CreateGameObject(this); //instanciará todos los elementos del tablero en la escena
        }
    }


}