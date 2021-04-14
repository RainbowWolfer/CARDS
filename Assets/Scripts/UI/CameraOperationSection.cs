using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace CARDS.UserInterface {
	public class CameraOperationSection: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		public CameraOperationButton left;
		public CameraOperationButton up;
		public CameraOperationButton right;

		public RectTransform rectTransform => transform as RectTransform;

		public bool cameraUp;

		private void Awake() {
			left.down += () => {
				left.showRed = true;
			};
			right.down += () => {
				right.showRed = true;
			};
			left.up += () => {
				left.showRed = false;
				SceneSettingContoller.CameraPivotGoLeft();
			};
			right.up += () => {
				right.showRed = false;
				SceneSettingContoller.CameraPivotGoRight();
			};

			up.up += () => {
				cameraUp = !cameraUp;
				up.showRed = cameraUp;
				if(cameraUp) {
					SceneSettingContoller.CameraPivotGoUp();
				} else {
					SceneSettingContoller.CameraPivotGoDown();
				}
			};
		}

		public bool isMouseOn;

		private void Update() {
			rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, Mathf.Lerp(rectTransform.sizeDelta.y, isMouseOn ? 80 : 50, Time.deltaTime * 5));
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
	}
}
