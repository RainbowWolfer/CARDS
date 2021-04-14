using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public class OptionsMenu: MonoBehaviour {
		public InGameMenu inGameMenu;

		public Transform bar;

		public CollideHitObject resume;
		public CollideHitObject exit;

		public MeshRenderer mr_Bar;
		public MeshRenderer mr_Resume;
		public MeshRenderer mr_Exit;

		public Material red;
		public Material normal;

		private void Awake() {
			resume.clickedAction += () => {

			};
			exit.clickedAction += () => {

			};
		}
		public static bool MouseOn() => Input.GetMouseButton(0);
		public static bool MouseUp() => Input.GetMouseButtonUp(0);

		public void Action(CollideHitObject obj) {
			if(obj == resume) {
				BarTransition(0);
				if(MouseOn()) {
					SetMat(mr_Bar, red);
					SetMat(mr_Resume, red);
				} else if(MouseUp()) {
					SetMat(mr_Bar, normal);
					SetMat(mr_Resume, normal);
					//action
					inGameMenu.IsOptionOn = false;
				}
			} else if(obj == exit) {
				BarTransition(1);
				if(MouseOn()) {
					SetMat(mr_Bar, red);
					SetMat(mr_Exit, red);
				} else if(MouseUp()) {
					SetMat(mr_Bar, normal);
					SetMat(mr_Exit, normal);
					//action
					Game.BackToMainMenu();
				}
			} else {
				BarTransition(-1);
				SetMat(mr_Bar, normal);
				SetMat(mr_Resume, normal);
				SetMat(mr_Exit, normal);
			}
		}
		private void SetMat(MeshRenderer mr, Material m) {
			mr.material = m;
		}
		private float cv1;
		private float cv2;
		private void BarTransition(int index) {
			float scaleY;
			float positionZ;
			if(index == -1) {
				scaleY = 1;
				positionZ = 0;
			} else {
				scaleY = 0.32f;
				if(index == 0) {
					positionZ = -0.58f;
				} else if(index == 1) {
					positionZ = 0.59f;
				} else {
					positionZ = 0;
				}
			}
			bar.localScale = new Vector3(1, Mathf.SmoothDamp(bar.localScale.y, scaleY, ref cv1, 0.05f), 1);
			bar.localPosition = new Vector3(0, 0, Mathf.SmoothDamp(bar.localPosition.z, positionZ, ref cv2, 0.05f));
		}
	}
}
