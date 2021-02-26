using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CARDS {
	public class Grid: MonoBehaviour {
		public static Grid Instance;
		public GameObject singleGridNode;
		public Transform level;

		[Space(20)]
		public Transform moveRangeParent;
		public GameObject subMoveRangePrefab;
		public List<SubRange> subMoveRanges;

		[Space(20)]
		public Transform attackRangeParent;
		public GameObject subAttackRangePrefab;
		public List<SubRange> subAttackRanges;

		[Space(20)]
		public Transform effectRangeParent;
		public GameObject subEffectRangePrefab;
		public List<SubRange> subEffectRanges;

		[Space(20)]
		public bool showGrid;

		//public static int scale = 1;

		public static int width = 10;
		public static int height = 10;
		public static T Offset<T>() {
			object o = null;
			if(typeof(T) == typeof(Vector3)) {
				o = new Vector3(width, 0, height) * 0.5f;
			} else if(typeof(T) == typeof(Vector2Int)) {
				o = new Vector2Int(width, height) / 2;
			} else {
				throw new Exception("Unexpected Type");
			}
			return (T)o;
		}

		public static Dictionary<Vector2Int, Node> nodes = new Dictionary<Vector2Int, Node>();
		//public static Dictionary<Vector2Int, Plate> gridNodes = new Dictionary<Vector2Int, Plate>();//old stuff

		private void Awake() {
			Instance = this;
		}

		public static void UpdateNodes(Level level) {
			nodes.Clear();
			foreach(GridInfo item in level.plates) {
				Vector2Int i = new Vector2Int(item.x, item.y);
				nodes.Add(i, new Node(i, item));
			}
		}

		public static bool IsWalkable(Vector2Int coord) {
			foreach(ActiveObject item in Game.Instance.activeObjects) {
				if(item.pos == coord) {
					return false;
				}
			}
			int id = nodes[coord].ID;
			return (id != -1 && id < PrefabManager.OBSTACLESSTARTID) || id >= PrefabManager.ACTIVEOBJECTPLATEID;
		}
		public static List<Node> DrawPath(Vector2Int start, Vector2Int end) {
			ClearPreviousPath();
			if(start == end) {
				return new List<Node>();
			}
			//int cost = 0;
			List<Node> path = Pathfinding.FindPath(start, end, GetAllObstacles());
			if(path.Count >= 1) {
				path.RemoveAt(0);
			}
			foreach(Node item in path) {
				Transform t = Instantiate(Game.Instance.pathfindingGridPrefab, Game.Instance.pathfindingParent).transform;
				t.position = new Vector3(item.coord.x, 0, item.coord.y) - Offset<Vector3>();
			}
			//if(path.Count == 0) {
			//	return int.MaxValue;
			//}
			//return path[0].fCost;
			return path;
		}
		public static void ClearPreviousPath() {
			Transform t = Game.Instance.pathfindingParent;
			for(int i = 0; i < t.childCount; i++) {
				Destroy(t.GetChild(i).gameObject);
			}
		}

		public static Node[] GetRange(Vector2Int center, int range, bool sightBlock) {
			List<Node> result = new List<Node>();
			foreach(Node item in nodes.Values) {
				bool sight = !sightBlock || !CardsManager.IsSightBlocked(nodes[center], item, false);
				if(Vector2Int.Distance(center, item.coord) <= range && sight) {
					result.Add(item);
				}
			}
			return result.ToArray();
		}

		public static void ShowAttackRange(Vector2Int center, int range) {
			ClearAttackRange();
			Dictionary<Vector2Int, Node> d = Game.ConvertToDiectionary(GetRange(center, range, true));
			foreach(Node item in d.Values) {
				List<bool> bs = new List<bool>() { false, false, false, false };

				int i = 0;
				foreach(var vec in new Vector2Int[] { Vector2Int.left, Vector2Int.up, Vector2Int.right, Vector2Int.down }) {
					if(!d.ContainsKey(item.coord + vec)) {
						bs[i] = true;
					}
					i++;
				}
				if(bs.Contains(true)) {
					var sr = Instantiate(Instance.subAttackRangePrefab, Instance.attackRangeParent).GetComponent<SubRange>();
					sr.transform.position = Game.V2Int2V3(item.coord) - Offset<Vector3>();
					sr.coord = item.coord;

					sr.SetBorder(bs[0], bs[1], bs[2], bs[3]);
				}
			}
		}

		public static void ShowMoveRange(Vector2Int center, int range) {
			ClearMoveRange();
			Node[] ns = GetRange(center, range, true);

			foreach(Node n in ns) {
				if(n.coord == center) {
					continue;
				}
				var sr = Instantiate(Instance.subMoveRangePrefab, Instance.moveRangeParent).GetComponent<SubRange>();
				sr.transform.position = Game.V2Int2V3(n.coord) - Offset<Vector3>();
				sr.coord = n.coord;
				Instance.subMoveRanges.Add(sr);
			}

			foreach(SubRange item in Instance.subMoveRanges) {
				item.SetBorder(Instance.subMoveRanges.ToArray());
			}

		}

		public static Node[] ShowEffectRange(Vector2Int center, int range, bool sightBlock) {
			ClearEffectRange();
			//Debug.Log("Clear IN");
			Node[] ns = GetRange(center, range, sightBlock);
			Dictionary<Vector2Int, Node> d = Game.ConvertToDiectionary(ns);
			foreach(Node item in d.Values) {
				List<bool> bs = new List<bool>() { false, false, false, false };

				int i = 0;
				foreach(var vec in new Vector2Int[] { Vector2Int.left, Vector2Int.up, Vector2Int.right, Vector2Int.down }) {
					if(!d.ContainsKey(item.coord + vec)) {
						bs[i] = true;
					}
					i++;
				}
				if(bs.Contains(true)) {
					var sr = Instantiate(Instance.subEffectRangePrefab, Instance.effectRangeParent).GetComponent<SubRange>();
					sr.transform.position = Game.V2Int2V3(item.coord) - Offset<Vector3>();
					sr.coord = item.coord;

					sr.SetBorder(bs[0], bs[1], bs[2], bs[3]);
				}
			}
			return ns;
		}

		public static void ClearAttackRange() {
			for(int i = 0; i < Instance.attackRangeParent.childCount; i++) {
				Destroy(Instance.attackRangeParent.GetChild(i).gameObject);
			}
			Instance.subMoveRanges.Clear();
		}
		public static void ClearMoveRange() {
			for(int i = 0; i < Instance.moveRangeParent.childCount; i++) {
				Destroy(Instance.moveRangeParent.GetChild(i).gameObject);
			}
			Instance.subMoveRanges.Clear();
		}
		public static void ClearEffectRange() {
			//if(Instance.subEffectRanges.Count == 0) {
			//	return;
			//}
			for(int i = 0; i < Instance.effectRangeParent.childCount; i++) {
				Destroy(Instance.effectRangeParent.GetChild(i).gameObject);
			}
			Instance.subEffectRanges.Clear();
		}

		public static Node GetSurroundingsAvailable(Vector2Int center, int range, bool pathfind) {
			//ShowRange(center, range);
			Node[] ns = GetRange(center, range, false);

			Node next;
			List<Node> path = new List<Node>();
			do {
				next = ns[Random.Range(0, ns.Length)];
				if(pathfind) {
					path = Pathfinding.FindPath(center, next.coord, GetAllObstacles());
				}
			} while(!IsWalkable(next.coord) || (pathfind && path.Count <= 0));

			//if(pathfind) {
			//	List<Node> path;
			//	do {
			//		path = Pathfinding.FindPath(center, next.coord, GetAllObstacles());
			//		//????
			//	} while(path.Count <= 0);
			//}
			//Node next = nodes[center];
			//CardsManager.AvailablePlace();

			//int x = Mathf.Clamp(Random.Range(center.x - range, center.x + range), 0, width);

			//int y = Mathf.RoundToInt(Mathf.Sqrt(range ^ 2 - x ^ 2));

			//int x = Random.Range(-range, range);
			//int y = Mathf.RoundToInt(Mathf.Sqrt(range ^ 2 - x ^ 2));

			//foreach(Node item in nodes.Values) {
			//	if(Vector2Int.Distance(item.coord, center) <= range) {
			//		if(item.ID >= PrefabManager.OBSTACLESSTARTID) {

			//		}
			//	}
			//}

			//if(Game.GetActiveObject(center) != null) {

			//}

			//while(next.ID) {

			//}

			return next;
		}
		public static List<Node> GetAllObstacles() {
			List<Node> result = new List<Node>();
			foreach(Node item in nodes.Values) {
				if((item.ID >= PrefabManager.OBSTACLESSTARTID && item.ID < PrefabManager.ACTIVEOBJECTPLATEID) || item.ID == -1) {
					result.Add(item);
				}
			}

			foreach(ActiveObject item in Game.Instance.activeObjects) {
				if(nodes.ContainsKey(item.pos)) {
					result.Add(nodes[item.pos]);
				}
			}

			return result;
		}

		public static bool IsWithinBorder(Vector2Int pos) {
			return pos.x >= 0 && pos.y >= 0 && pos.x < width && pos.y < height;
		}
		//public void UpdateNodes() {
		//	for(int x = 0; x < width; x++) {
		//		for(int y = 0; y < height; y++) {
		//			nodes.Add(new Vector2Int(x, y), new Node(x, y));
		//		}
		//	}
		//}
		//public void DrawPlaneNodes() {
		//	for(int x = 0; x < width; x++) {
		//		for(int y = 0; y < height; y++) {
		//			SingleGridNode sgn = Instantiate(singleGridNode, new Vector3(x - width / 2, 0, y - height / 2), Quaternion.identity, parent).GetComponent<SingleGridNode>();
		//			sgn.name = "Node " + x + " : " + y;
		//			sgn.reference = nodes[new Vector2Int(x, y)];
		//			gridNodes[new Vector2Int(x, y)] = sgn;
		//		}
		//	}
		//}
		//public void AutoDetectObstacle() {
		//	foreach(GameObject item in GameObject.FindGameObjectsWithTag("Obstacle")) {
		//		Vector2Int coord = new Vector2Int((int)item.transform.position.x, (int)item.transform.position.z) + new Vector2Int(width / 2, height / 2);
		//		if(nodes.ContainsKey(coord)) {
		//			nodes[coord].nodeType = NodeType.Obstacle;
		//		}
		//	}
		//}

		private void OnDrawGizmos() {
			if(!showGrid) {
				return;
			}
			for(int x = 0; x < width; x++) {
				for(int y = 0; y < height; y++) {
					Gizmos.DrawWireCube(new Vector3(x - width / 2, 0.5f, y - height / 2), Vector3.one /** scale*/);
				}
			}
		}
	}
}
