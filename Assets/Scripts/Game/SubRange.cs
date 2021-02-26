using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class SubRange: MonoBehaviour {
		public Vector2Int coord;

		public GameObject center;

		public GameObject x;
		public GameObject y;
		public GameObject dx;
		public GameObject dy;

		private const float offset = 0.1f;
		private const float speed = 0.15f;
		private void OnEnable() {
			x.transform.localPosition = new Vector3(offset, 0, 0);
			y.transform.localPosition = new Vector3(0, 0, offset);
			dx.transform.localPosition = new Vector3(-offset, 0, 0);
			dy.transform.localPosition = new Vector3(0, 0, -offset);
		}
		private Vector3 cv1;
		private Vector3 cv2;
		private Vector3 cv3;
		private Vector3 cv4;
		private void Update() {
			x.transform.localPosition = Vector3.SmoothDamp(x.transform.localPosition, Vector3.zero, ref cv1, speed);
			dx.transform.localPosition = Vector3.SmoothDamp(dx.transform.localPosition, Vector3.zero, ref cv2, speed);
			y.transform.localPosition = Vector3.SmoothDamp(y.transform.localPosition, Vector3.zero, ref cv3, speed);
			dy.transform.localPosition = Vector3.SmoothDamp(dy.transform.localPosition, Vector3.zero, ref cv4, speed);
		}

		public virtual void SetBorder(bool left, bool up, bool right, bool down) {
			dx.SetActive(left);
			x.SetActive(right);
			y.SetActive(up);
			dy.SetActive(down);
		}
		public virtual void SetBorder(SubRange[] subs) {
			foreach(var item in subs) {
				if(item.coord - this.coord == Vector2Int.left) {
					dx.SetActive(false);
				} else if(item.coord - this.coord == Vector2Int.right) {
					x.SetActive(false);
				} else if(item.coord - this.coord == Vector2Int.up) {
					y.SetActive(false);
				} else if(item.coord - this.coord == Vector2Int.down) {
					dy.SetActive(false);
				}
			}
		}

	}
}
