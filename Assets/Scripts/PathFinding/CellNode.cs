using Assets.Scripts.DataStructures;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Diagnostics;
//using Unity.VisualScripting;
using System.IO;

namespace Assets.Scripts
{
    public class CellNode
    {
        public CellInfo Cell { get; private set; }  // Referencia a la celda asociada

        public CellNode Parent { get; set; } // Nodo padre en la ruta

        public float G { get; set; } // Costo desde el inicio hasta este nodo
        public float H { get; private set; } // Heurística (estimación al objetivo)
        public float F => G + H; // Costo total estimado


        public CellNode(CellInfo cell) // PREGUNTAR
        {
            this.Cell = cell;
            this.G = 1; // Inicializamos con un valor alto
            this.H = 0;
            this.Parent = null;
        }

        public void SetParent(CellNode parent)
        {
            Parent = parent;
        }

        public void SetG(float g)
        {
            G = g;
        }

        public void SetH(float h)
        {
            H = h;
        }

        public float GetDistance(CellNode other) //obtener G,
        {
            return Mathf.Abs(this.Cell.RowId - other.Cell.RowId) + Mathf.Abs(this.Cell.ColumnId - other.Cell.ColumnId);
        }
    }
}
