using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.VFX;

namespace CARDS {
	public class OffmapSmokeEffect: Effect {
		public Animator anim;

		public Transform mortar1;
		public Transform mortar2;
		public Transform mortar3;

		public VisualEffect smoke1;
		public VisualEffect smoke2;
		public VisualEffect smoke3;


		private List<ActiveObject> effects;
		public void Initialize(Vector2Int pos, List<ActiveObject> effects) {
			this.effects = effects;
			transform.position = Game.V2Int2V3(pos) - Grid.Offset<Vector3>();
			foreach(ActiveObject item in effects) {
				item.AddBuff(BuffType.SmokeCovered, 2);
			}
		}

		public void GenerateSmoke() {
			foreach(ActiveObject item in effects) {
				BuffObjectsManager.AddBuffObject(BuffObjectsManager.Instance.mortarSmoke, item.transform, item.buff, Vector3.zero);
			}
		}

	}
}
