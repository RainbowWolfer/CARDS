using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class NodeTypeManager: MonoBehaviour {
		public static NodeTypeManager Instance;
		private void Awake() {
			Instance = this;
		}
		public GameObject _0_walkable;
		public GameObject _1_cube;


		public static GameObject Get(int id) {
			switch(id) {
				case 0: {
					return Instance._0_walkable;
				}
				default: {
					throw new Exception("id not found");
				}
			}
		}
	}
}
