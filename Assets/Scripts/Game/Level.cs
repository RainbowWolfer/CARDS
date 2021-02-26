using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	//[CreateAssetMenu(fileName = "Level Name", menuName = "Levels/New Level Properties")]
	[Serializable]
	public class Level {
		public string name;
		public Date lastModifiedTime;
		public WinCondition winCondition;
		//public Dictionary<V2, GridInfo> plates;
		public List<GridInfo> plates;

		public static bool IsLevelEmpty(Level level) {
			return string.IsNullOrEmpty(level.name) || level.plates.Count == 0 || level.winCondition == null;
		}
		public GridInfo[] GetSpwanPoints() {
			List<GridInfo> result = new List<GridInfo>();
			foreach(GridInfo item in plates) {
				if(item.id == 1) {
					result.Add(item);
				}
			}
			return result.ToArray();
		}

		public GridInfo GetPlate(Vector2Int pos) {
			return plates.Find((p) => p.Position == pos);
		}
		public int GetPlateIndex(Vector2Int pos) {
			for(int i = 0; i < plates.Count; i++) {
				if(plates[i].Position == pos) {
					return i;
				}
			}
			throw new Exception(pos + " index not found");
		}
		public void SetPlateID(Vector2Int pos, int targetID) {
			//plates[GetPlateIndex(pos)].id = targetID;
			//Debug.Log("Previous" + GetPlate(pos).id);
			GetPlate(pos).id = targetID;
			//Debug.Log("After" + GetPlate(pos).id);
		}
		public void SetPlateOccupied(Vector2Int position, Vector2Int occupiedOrigin) {
			GridInfo gi = GetPlate(position);
			gi.occupiedoriginX = occupiedOrigin.x;
			gi.occupiedoriginY = occupiedOrigin.y;
		}
		//public void Set(V2 v2, int id) {
		//	GridInfo gi = plates[v2];
		//	gi.id = id;
		//}
		//public void Set(Vector2Int v, int id) {
		//	Set(new V2(v), id);
		//}
		public override string ToString() {
			return "Level " + name + " of " + plates.Count;
		}
	}
	[Serializable]
	public struct Date {
		public int year;
		public int month;
		public int day;
		public int hour;
		public int minute;
		public static readonly Date Current = new Date(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute);
		public Date(int year, int month, int day, int hour, int minute) {
			this.year = year;
			this.month = month;
			this.day = day;
			this.hour = hour;
			this.minute = minute;
		}
		public override string ToString() {
			return year + "." + month + "." + day + " " + hour + ":" + minute;
		}
	}

	[Serializable]
	public class GridInfo {
		public int id;

		public int x;
		public int y;

		public int occupiedoriginX;
		public int occupiedoriginY;

		public bool clockwise;

		public Vector2Int Position => new Vector2Int(x, y);
		public Vector2Int OccupiedOrigin => new Vector2Int(occupiedoriginX, occupiedoriginY);

		public GridInfo(int id, Vector2Int position, Vector2Int occupiedOrigin, bool clockwise) {
			this.id = id;
			this.x = position.x;
			this.y = position.y;
			this.occupiedoriginX = occupiedOrigin.x;
			this.occupiedoriginY = occupiedOrigin.y;
			this.clockwise = clockwise;
		}
	}
}
