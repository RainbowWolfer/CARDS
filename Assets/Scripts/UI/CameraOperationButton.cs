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
	public class CameraOperationButton: MonoBehaviour, IPointerExitHandler, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler {
		public Image image;
		public Shadow shadow;
		public Action down;
		public Action up;
		public bool isMouseOn;

		public bool showRed {
			set => image.color = value ? Color.red : Color.white;
		}

		private Vector2 shadowDistance;
		private void Awake() {
			shadowDistance = shadow.effectDistance;
		}

		private void OnEnable() {
			showRed = false;
		}

		public void OnPointerDown(PointerEventData eventData) {
			down?.Invoke();
		}
		public void OnPointerUp(PointerEventData eventData) {
			up?.Invoke();
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
			shadow.effectDistance = Vector2.zero;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
			shadow.effectDistance = shadowDistance;
		}

	}
}
