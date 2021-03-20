using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class BuffObject: MonoBehaviour {
		public Buff refBuff;

		private void Update() {
			//return;
			if(refBuff == null) {
				Destroy(this.gameObject);
			} else if(refBuff.duration <= 0) {
				Destroy(this.gameObject);
			}
		}

	}
}
