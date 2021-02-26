using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public static class Pathfinding {
		public const int MOVE_DIAGONAL_COST = 14;
		public const int MOVE_STRAIGHT_COST = 10;

		private static List<Node> openList;
		private static List<Node> closedList;

		public static List<Node> FindPath(Vector2Int start, Vector2Int end, List<Node> obstacles) {
			Node startNode = Grid.nodes[start];
			Node endNode = Grid.nodes[end];

			openList = new List<Node>() { startNode };
			closedList = obstacles;
			//foreach(Node node in Grid.nodes.Values) {
			//	if(node.nodeType == NodeType.Obstacle) {
			//		closedList.Add(node);
			//	}
			//}

			for(int x = 0; x < Grid.width; x++) {
				for(int y = 0; y < Grid.height; y++) {
					Node node = Grid.nodes[new Vector2Int(x, y)];
					node.gCost = int.MaxValue;
					node.previousNode = null;
				}
			}

			startNode.gCost = 0;
			startNode.hCost = CalculateDistanceCost(startNode, endNode);

			while(openList.Count > 0) {
				Node currentNode = GetLowestFCostNode(openList);
				if(currentNode == endNode) {
					//end
					return CalculatePath(endNode);
				}
				openList.Remove(currentNode);
				closedList.Add(currentNode);

				foreach(Node node in GetNeighbours(currentNode)) {
					int diag = CheckDiagonalNodes(currentNode, node);
					//0->default 1->lu 2->ld 3->rd 4->ru
					if(diag == 1) {
						if(CheckObstacle(currentNode, Vector2Int.left) || CheckObstacle(currentNode, Vector2Int.up)) {
							//Debug.Log("continue in left up");
							continue;
						}
					} else if(diag == 2) {
						if(CheckObstacle(currentNode, Vector2Int.left) || CheckObstacle(currentNode, Vector2Int.down)) {
							//Debug.Log("continue in left down");
							continue;
						}
					} else if(diag == 3) {
						if(CheckObstacle(currentNode, Vector2Int.right) || CheckObstacle(currentNode, Vector2Int.down)) {
							//Debug.Log("continue in right down");
							continue;
						}
					} else if(diag == 4) {
						if(CheckObstacle(currentNode, Vector2Int.right) || CheckObstacle(currentNode, Vector2Int.up)) {
							//Debug.Log("continue in right up");
							continue;
						}
					} else {
						//Debug.Log("0");
					}
					if(closedList.Contains(node)) {
						continue;
					}
					int tentativeGCost = currentNode.gCost + CalculateDistanceCost(currentNode, node);
					if(tentativeGCost < node.gCost) {
						node.previousNode = currentNode;
						node.gCost = tentativeGCost;
						node.hCost = CalculateDistanceCost(node, endNode);

						if(!openList.Contains(node)) {
							openList.Add(node);
						}
					}
				}
			}
			return new List<Node>();
		}
		private static List<Node> CalculatePath(Node endNode) {
			List<Node> path = new List<Node>() { endNode };
			Node current = endNode;
			while(current.previousNode != null) {
				path.Add(current.previousNode);
				current = current.previousNode;
			}
			path.Reverse();
			return path;
		}
		private static bool CheckObstacle(Node from, Vector2Int to) {
			Vector2Int v = from.coord + to;
			if(v.x < 0 || v.x >= Grid.width || v.y < 0 || v.y >= Grid.height) {
				return false;
			}
			return !Grid.IsWalkable(v);
		}

		private static int CheckDiagonalNodes(Node from, Node to) {//0->default 1->lu 2->ld 3->rd 4->ru
			if(from.coord + new Vector2Int(-1, 1) == to.coord) {
				return 1;
			}
			if(from.coord + new Vector2Int(-1, -1) == to.coord) {
				return 2;
			}
			if(from.coord + new Vector2Int(1, -1) == to.coord) {
				return 3;
			}
			if(from.coord + new Vector2Int(1, 1) == to.coord) {
				return 4;
			}
			return 0;
		}
		private static List<Node> GetNeighbours(Node current) {
			List<Node> list = new List<Node>();
			if(current.coord.x >= 1) {
				list.Add(Grid.nodes[current.coord + new Vector2Int(-1, 0)]);

				//if(Grid.nodes[current.coord + new Vector2Int(-1, 0)].gridInfo.id != 0) {

				//}
				if(current.coord.y >= 1) {
					list.Add(Grid.nodes[current.coord + new Vector2Int(-1, -1)]);
				}
				if(current.coord.y < Grid.height - 1) {
					list.Add(Grid.nodes[current.coord + new Vector2Int(-1, 1)]);
				}
			}
			if(current.coord.x < Grid.width - 1) {
				list.Add(Grid.nodes[current.coord + new Vector2Int(1, 0)]);
				if(current.coord.y >= 1) {
					list.Add(Grid.nodes[current.coord + new Vector2Int(1, -1)]);
				}
				if(current.coord.y < Grid.height - 1) {
					list.Add(Grid.nodes[current.coord + new Vector2Int(1, 1)]);
				}
			}
			if(current.coord.y >= 1) {
				list.Add(Grid.nodes[current.coord + new Vector2Int(0, -1)]);
			}
			if(current.coord.y < Grid.height - 1) {
				list.Add(Grid.nodes[current.coord + new Vector2Int(0, 1)]);
			}
			return list;
		}
		private static Node GetLowestFCostNode(List<Node> nodes) {
			Node lowest = nodes[0];
			foreach(Node item in nodes) {
				if(item.fCost < lowest.fCost) {
					lowest = item;
				}
			}
			return lowest;
		}
		private static int CalculateDistanceCost(Node a, Node b) {
			int xDistance = Mathf.Abs(a.coord.x - b.coord.x);
			int yDistance = Mathf.Abs(a.coord.y - b.coord.y);
			int remaining = Mathf.Abs(xDistance - yDistance);
			return MOVE_DIAGONAL_COST * Mathf.Min(xDistance, yDistance) + MOVE_STRAIGHT_COST * remaining;
		}
	}
}
