using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class DefenceFence: ActiveObject, IConnectable {
		public GameObject obj_X;
		public GameObject obj_Y;
		public GameObject obj_DX;
		public GameObject obj_DY;

		public Vector2Int coord { get; set; }

		public GameObject GetDX() => obj_DX;
		public GameObject GetDY() => obj_DY;
		public GameObject GetX() => obj_X;
		public GameObject GetY() => obj_Y;

		public void SetDX(bool b) => GetDX().SetActive(b);
		public void SetDY(bool b) => GetDY().SetActive(b);
		public void SetX(bool b) => GetX().SetActive(b);
		public void SetY(bool b) => GetY().SetActive(b);

		public override void Die() {
			base.Die();

		}
	}
}
