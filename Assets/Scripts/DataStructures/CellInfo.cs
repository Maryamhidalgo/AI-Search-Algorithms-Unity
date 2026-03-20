using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Scripts.DataStructures
{
    public class CellInfo : ICloneable
    {
        public const float WalkCost = 1.0f;

        public PlaceableItem ItemInCell { get; set; } //propiedad pública que guarda el objeto que se encuentra en esa celda

        public int RowId { get; private set; }
        public int ColumnId { get; private set; }
        /*solo lectura(ya que set es privado) que almacenan la posición de la celda en el tablero(su fila y columna).*/

        public string CellId { get { return "" + this.ColumnId + "," + this.RowId; } } //combina la fila y la columna en un string 
        
        public bool Walkable { get; private set; } //indica si la celda es caminable o no

        public CellInfo(int col, int row)
        {
            this.Walkable = true;
            this.RowId = row;
            this.ColumnId = col;
            this.ItemInCell = null;
        }




        /*GetPosition es una propiedad de solo lectura que devuelve la posición de la celda como un Vector2
        . Este vector contiene las coordenadas de la celda basadas en sus índices de fila (RowId) y columna (ColumnId).*/
        public Vector2 GetPosition 
        {
            get
            {
                return new Vector2(this.ColumnId, this.RowId);
            }
        }


        //cambia la celda para que no sea caminable
        public void ChangeToNoWalkable()
        {
            this.Walkable = false;
        }

        public object Clone()
        {
            var result = new CellInfo(this.ColumnId, this.RowId)
            {
                Walkable = this.Walkable,
            };
            if (this.ItemInCell != null)
                ItemInCell = (PlaceableItem)this.ItemInCell.Clone(); //Si la celda tiene un ItemInCell (un objeto colocado en la celda), lo clona también.


            return result;
        }




        /*Si la celda es caminable, se coloca un floorTile (suelo); si no es caminable, se coloca un wallTile (muro).
        Los parámetros para crear el objeto son la posición de la celda (new Vector3(this.ColumnId, this.RowId, 0f)), 
        sin rotación (Quaternion.identity), y se asigna al transform del boardManager.
        Si la celda tiene un ItemInCell, también se crea un objeto para ese ítem dentro de la celda, y se le asignan algunas propiedades (Type y PlaceableItem).
        Finalmente, devuelve el GameObject creado para que pueda ser usado en la escena de Unity.*/

        public GameObject CreateGameObject(BoardManager boardManager)
        {
            var tile = boardManager.floorTile;
            if (!this.Walkable) tile = boardManager.wallTile;
            var go =  GameObject.Instantiate(tile, new Vector3(this.ColumnId, this.RowId, 0f),
                Quaternion.identity, boardManager.transform);
            if (ItemInCell != null)
            {
                var itGO = this.ItemInCell.CreateGameObject(boardManager, go.transform);
                itGO.GetComponent<ItemLogic>().Type = this.ItemInCell.Type;
                itGO.GetComponent<ItemLogic>().PlaceableItem = this.ItemInCell;

            }
            return go;
        }



        // devuelve los vecinos caminables de la celda actual

        public CellInfo[] WalkableNeighbours(BoardInfo board)
        {
            var neighbours = new CellInfo[4];
            //UP
            neighbours[0] = (this.RowId < (board.NumRows -1) && board.CellInfos[this.ColumnId, this.RowId + 1].Walkable)
                ? board.CellInfos[this.ColumnId, this.RowId + 1]
                : null;
            //Right
            neighbours[1] = (this.ColumnId < (board.NumColumns -1) && board.CellInfos[this.ColumnId+1, this.RowId].Walkable)
                ? board.CellInfos[this.ColumnId+1, this.RowId]
                : null;
            //Down
            neighbours[2] = (this.RowId > 0 && board.CellInfos[this.ColumnId, this.RowId - 1].Walkable)
                ? board.CellInfos[this.ColumnId, this.RowId - 1]
                : null;
            //Left
            neighbours[3] = (this.ColumnId > 0 && board.CellInfos[this.ColumnId - 1, this.RowId].Walkable)
                ? board.CellInfos[this.ColumnId - 1, this.RowId]
                : null;
            return neighbours;
        }
    }
}