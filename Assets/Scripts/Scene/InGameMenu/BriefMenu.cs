using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public class BriefMenu: MonoBehaviour {
		public InGameMenu inGameMenu;
		public Animator anim;

		public GameObject optionsIcon;

		public MeshRenderer option_mr;

		public Material normal;
		public Material red;

		public static bool MouseOn() => Input.GetMouseButton(0);
		public static bool MouseUp() => Input.GetMouseButtonUp(0);

		private void Update() {
			if(!inGameMenu.IsActivating()) {
				return;
			}
			bool isOn = false;
			bool optionIconRed = false;
			CollideHitObject obj = StartMenu.RayCastObject();

			inGameMenu.optionsMenu.Action(obj);

			if(obj != null) {
				if(obj.callBackMessage == "Settings") {
					isOn = true;
					if(MouseUp()) {
						inGameMenu.IsOptionOn = true;
						SceneSettingContoller.ResetPivot();
						//should record current pivot?
					}
					if(MouseOn() && !inGameMenu.IsOptionOn) {
						optionIconRed = true;
					}
				}
			} else {
			}
			option_mr.material = optionIconRed ? red : normal;
			anim.SetBool("isOn", isOn || inGameMenu.IsOptionOn);
		}
	}
}
