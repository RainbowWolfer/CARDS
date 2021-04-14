using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CARDS.UserInterface {
	public class CardsSideDeck: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		public Action onClick;
		public bool isMouseOn;
		public LOR lor;
		public RectTransform bg1;
		public RectTransform bg2;
		public RectTransform bg3;

		private void Update() {
			int a = isMouseOn ? 1 : 0;
			if(lor == LOR.Left) {
				a *= -1;
			}
			bg1.localEulerAngles = new Vector3(0, 0, Mathf.LerpAngle(bg1.localEulerAngles.z, 10 * a, Time.deltaTime * 5));
			bg2.localEulerAngles = new Vector3(0, 0, Mathf.LerpAngle(bg2.localEulerAngles.z, 20 * a, Time.deltaTime * 5));
			bg3.localEulerAngles = new Vector3(0, 0, Mathf.LerpAngle(bg3.localEulerAngles.z, 30 * a, Time.deltaTime * 5));
			if(isMouseOn && Input.GetMouseButtonDown(0)) {
				onClick?.Invoke();
			}
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
	}
	public enum LOR {
		Left, Right
	}
}
