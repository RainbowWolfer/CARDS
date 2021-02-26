using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	[Serializable]
	public class Node {
		public GridInfo gridInfo;//only used for level build 
		public int ID;
		//[NonSerialized]
		public Vector2Int coord;
		public Vector2 actucalCoord => coord - new Vector2(Grid.width, Grid.height);
		//public NodeType nodeType = NodeType.Walkable;

		//[NonSerialized]
		public Color color = new Color(0.46f, 0.46f, 0.46f);

		#region Pathfinding
		public int gCost;
		public int hCost;
		public int fCost => gCost + hCost;
		public Node previousNode;//only uesd in pathfinding
		#endregion

		//public Node(int x, int y, GridInfo gridInfo, int id) {
		//	this.coord = new Vector2Int(x, y);
		//	//this.id = id;
		//}
		public Node(Vector2Int v2, GridInfo gridInfo) {
			this.coord = v2;
			//this.id = id;
			this.gridInfo = gridInfo;
			this.ID = gridInfo.id;
		}
		public override string ToString() {
			return "Node " + coord.x + " : " + coord.y;
		}
	}
	public enum NodeType {
		Walkable = 0, Obstacle = 1
	}
}
