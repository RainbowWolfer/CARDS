using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class MedicalSupportEffect: Effect {
		private List<ActiveObject> effects;
		public void Initialize(Vector2Int pos, List<ActiveObject> effects) {
			this.effects = effects;
			transform.position = Game.V2Int2V3(pos) - Grid.Offset<Vector3>();
		}
		public void Health() {
			foreach(ActiveObject item in effects) {
				item.AddHealth(30);
			}
		}
	}
}
