using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class Player: MonoBehaviour {
		public static Player Instance;
		public static Vector3 lastKnownPosition;
		public Tank tank;

		public Coroutine coroutine_Move => tank.coroutine_Move;

		private void Awake() {
			Instance = this;
		}

		private void Update() {
			if(tank != null) {
				lastKnownPosition = tank.transform.position;
			}
		}

	}
}
