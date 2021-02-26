using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class Indicator: MonoBehaviour {
		public MeshRenderer mr;
		public MeshRenderer bot1;
		public MeshRenderer bot2;
		public MeshRenderer bot3;
		public MeshRenderer bot4;

		public Material mat_blue;
		public Material mat_red;

		public bool enable;
		public bool available;

		public Transform bottom;

		public Vector3 pos;

		private Vector3 cv;
		private void Update() {
			//mr.enabled = enable;
			SetEnable(enable);
			if(enable) {
				//mr.material = available ? mat_blue : mat_red;
				SetMat(available ? mat_blue : mat_red);
			}
			transform.position = Vector3.SmoothDamp(transform.position, pos, ref cv, Time.deltaTime * 5);

			if(bottom != null) {
				bottom.position = new Vector3(pos.x, 0, pos.z);
			}
		}
		private void SetEnable(bool b) {
			foreach(MeshRenderer m in new MeshRenderer[] { mr, bot1, bot2, bot3, bot4 }) {
				if(m != null) {
					m.enabled = b;
				}
			}
		}
		private void SetMat(Material mat) {
			foreach(MeshRenderer m in new MeshRenderer[] { mr, bot1, bot2, bot3, bot4 }) {
				if(m != null) {
					m.material = mat;
				}
			}
		}
	}
}
