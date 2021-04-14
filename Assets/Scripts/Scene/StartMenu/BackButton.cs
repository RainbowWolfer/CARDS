using CARDS.UserInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public class BackButton: MonoBehaviour {
		public StartMenu startMenu;
		public MeshRenderer backMR;
		public MeshRenderer backIconMR;
		public Material matNormal;
		public Material matClicked;

		private void Update() {
			if(startMenu.currentPage == null && startMenu.showBackButton) {
				float height = -12;
				bool b = false;
				bool down = false;
				height = 0;
				CollideHitObject obj = StartMenu.RayCastObject();
				if(obj != null) {
					if(obj.callBackMessage == "RightWall" && !Game.Instance.levelEditor.IsMouseOnUI()) {
						b = true;
						if(Input.GetMouseButton(0)) {
							down = true;
						}
						if(Input.GetMouseButtonUp(0)) {
							//action
							if(startMenu.swapCoroutine == null) {
								if(LevelEditor.IsLevelValid(Game.Instance.currentLevel)) {
									if(Game.Instance.sceneSetting.IsEditor) {
										Game.ClearLevel();
									}
									startMenu.SwapPages(startMenu.titles);
									startMenu.titleShow = true;
									startMenu.showBackButton = false;
									Game.Instance.sceneSetting.SetMenuCurrent();
									SceneSettingContoller.ResetPivot();
								} else {
									UI.Instance.popupMessage.Play("Please Fix Current Level Error", 2f, 0.1f, 2);
								}
							}

						}
					}
				}
				SetBackButton(down);
				DisplayBackButtton(height, b);
			} else {
				//DisplayBackButtton(-12, false);
			}
		}

		/// <summary>Clicked</summary>
		public void SetBackButton(bool b) {
			backMR.material = b ? matClicked : matNormal;
			backIconMR.material = b ? matClicked : matNormal;
		}
		private Vector3 cv1;
		private Vector3 cv2;
		public void DisplayBackButtton(float h, bool iconUp) {
			transform.localPosition = Vector3.SmoothDamp(transform.localPosition, new Vector3(-1.5f, h, -0.5f), ref cv1, 0.3f);
			backIconMR.transform.localPosition = Vector3.SmoothDamp(backIconMR.transform.localPosition, iconUp ? new Vector3(-5, -3, -2.4f) : new Vector3(-5, -5, -2.4f), ref cv2, 0.2f);
		}
	}
}
