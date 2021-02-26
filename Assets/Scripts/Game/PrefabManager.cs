using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class PrefabManager: MonoBehaviour {
		public static PrefabManager Instance;



		public const int ENEMYSTARTID = 3;
		public const int OBSTACLESSTARTID = 20;
		public const int ACTIVEOBJECTPLATEID = 40;
		private void Awake() {
			Instance = this;
		}
		public ObjectProperty defaultPlate_0;
		//public ObjectProperty defaultCube_1;
		//public ObjectProperty singalTower_2;
		//public ObjectProperty house01_3;

		public ObjectProperty friendlySpawnSection_1;
		public ObjectProperty exitPoint_2;

		public ObjectProperty normalEnemy_3;

		public ObjectProperty defaultCube_20;
		public ObjectProperty singalTower_21;
		public ObjectProperty house01_22;

		public ObjectProperty defenceFence_40;

		public static ObjectProperty GetObject(int id) {
			switch(id) {
				case -1:
					return null;
				case 0:
					return Instance.defaultPlate_0;
				case 1:
					return Instance.friendlySpawnSection_1;
				case 2:
					return Instance.exitPoint_2;
				case 3:
					return Instance.normalEnemy_3;
				case 20:
					return Instance.defaultCube_20;
				case 21:
					return Instance.singalTower_21;
				case 22:
					return Instance.house01_22;
				case 40:
					return Instance.defenceFence_40;
				default:
					return null;
			}
		}

		public static ObjectProperty[] GetAll() {
			List<ObjectProperty> result = new List<ObjectProperty> {
				Instance.friendlySpawnSection_1,
				Instance.exitPoint_2
			};
			int i = ENEMYSTARTID;
			ObjectProperty op = GetObject(i);
			while(op != null && i < OBSTACLESSTARTID) {
				result.Add(op);
				op = GetObject(++i);
			}
			int j = OBSTACLESSTARTID;
			op = GetObject(j);
			while(op != null && j < ACTIVEOBJECTPLATEID) {
				result.Add(op);
				op = GetObject(++j);
			}
			int k = ACTIVEOBJECTPLATEID;
			op = GetObject(k);
			while(op != null) {
				result.Add(op);
				op = GetObject(++k);
			}
			return result.ToArray();
		}

		public static int Count() => GetAll().Length;
	}
	[Serializable]
	public class ObjectProperty {
		public int id;
		public string displayName;
		[TextArea()]
		public string description;
		public GameObject gameObject;
		public Sprite sprite;
	}
}
