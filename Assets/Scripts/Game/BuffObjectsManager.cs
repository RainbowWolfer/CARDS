using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class BuffObjectsManager: MonoBehaviour {
		public static BuffObjectsManager Instance;

		private void Awake() {
			Instance = this;
		}

		public GameObject sparkle;
		public GameObject mortarSmoke;

		public static BuffObject AddBuffObject(GameObject prefab, Transform parent, Buff buff, Vector3 offset) {
			var bo = Instantiate(prefab, parent).GetComponent<BuffObject>();
			bo.transform.position += offset;
			bo.refBuff = buff;
			return bo;
		}

	}
}
