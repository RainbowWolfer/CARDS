using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class PlayerModelShowCase: MonoBehaviour {
		public Transform pointer;
		public MeshRenderer MR_Pointer;
		public GameObject tank;

		public Material normal;
		public Material abnormal;

		public bool onRightPoint;

		public float cv;
		public float time = 1;
		public float sinSpeed = 1;

		private void Update() {
			float h = Game.Remapping(Mathf.Sin(Time.time * sinSpeed), -1, 1, 0.4f, 1f);
			pointer.position = new Vector3(pointer.position.x, Mathf.SmoothDamp(pointer.position.y, h, ref cv, time * Time.deltaTime), pointer.position.z);

			MR_Pointer.material = onRightPoint ? normal : abnormal;

		}
	}
}
