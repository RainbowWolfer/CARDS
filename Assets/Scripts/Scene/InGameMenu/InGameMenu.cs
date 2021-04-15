using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public class InGameMenu: MonoBehaviour {
		public BriefMenu briefMenu;
		public OptionsMenu optionsMenu;

		[SerializeField]
		private bool isOptionOn;
		public bool IsOptionOn {
			get => isOptionOn;
			set {
				isOptionOn = value;
				if(value) {
					SceneSettingContoller.Instance.SetInGameMenuCurrent();
				} else {
					SceneSettingContoller.Instance.SetInGameCurrent();
				}
			}
		}

		private bool activating;
		public void Active(bool b) {
			activating = b;
			if(activating) {

			} else {
				//ClearLevelInfo(true);
			}
		}
		public bool IsActivating() => activating && !Game.Instance.IsSelectingDeploySection;
		private void Update() {
			UpdateBrifeMenuPosition(IsActivating());
			UpdateOptionsMenuPosition(isOptionOn);
			if(!IsActivating()) {
				return;
			}


		}

		private float cv1;
		private void UpdateBrifeMenuPosition(bool show) {
			Transform t = briefMenu.transform;
			if((t.localPosition.y == -15f && !show) || (t.localPosition.y == -2.25f) && show) {
				//Debug.Log("Sleeping");
				return;
			}
			t.localPosition = new Vector3(t.localPosition.x, Mathf.SmoothDamp(t.localPosition.y, show ? -2.25f : -15f, ref cv1, 0.2f), t.localPosition.z);
		}

		private float cv2;
		private void UpdateOptionsMenuPosition(bool show) {
			show &= IsActivating();
			Transform t = optionsMenu.transform;
			if((t.localPosition.y == -13f && !show) || (t.localPosition.y == -3f) && show) {
				return;
			}

			t.localPosition = new Vector3(t.localPosition.x, Mathf.SmoothDamp(t.localPosition.y, show ? -3 : -13, ref cv2, 0.2f), t.localPosition.z);
		}

		/*
		private readonly Vector3 offset = new Vector3(-0.6f, 0, 0);
		private const float gapX = -0.5f;
		private const float gapZ = 1f;
		public void ShowLevelInfo(string str) {
			ClearLevelInfo();
			float x = 0;
			float z = 0;
			foreach(char c in str) {
				if(c == '\n') {
					z += gapZ;
					x = 0;
				} else if(c == ' ') {
					x += gapX;
				} else if(c == '\t') {
					x += gapX * 4;
				} else {
					//Transform t = Instantiate(LettersManager.GetLetter(c), levelInfoParent).transform;
					//t.localScale = Vector3.one * 0.8f;
					//t.localPosition = new Vector3(x, 0, z) + offset;
					//x += gapX;
				}
			}
		}
		public void ClearLevelInfo(bool transition = false) {
			if(transition) {
				StartCoroutine(Transition());
			} else {
				DestoryLevelInfo();
			}
		}
		private IEnumerator Transition() {

			yield return null;

			DestoryLevelInfo();
		}
		private void DestoryLevelInfo() {
			//for(int i = 0; i < levelInfoParent.childCount; i++) {
			//	Destroy(levelInfoParent.GetChild(i).gameObject);
			//}
		}

	*/
	}
}
