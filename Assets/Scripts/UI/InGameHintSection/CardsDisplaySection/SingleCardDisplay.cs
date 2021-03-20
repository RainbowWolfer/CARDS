using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CARDS.UserInterface.InGameHint {
	public class SingleCardDisplay: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		public RectTransform rectTransform => transform as RectTransform;
		public bool isMouseOn;
		public Action onClick;

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}

		//public RectTransform rt;
		public Image alphaFill;
		public RectTransform mainPart;

		private void Update() {
			if(isMouseOn && Input.GetKeyDown(0)) {
				onClick?.Invoke();
			}
			alphaFill.rectTransform.localPosition = Vector3.Lerp(alphaFill.rectTransform.localPosition, new Vector3(isMouseOn ? -100 : -220, -15, 0), Time.deltaTime * 8);
			mainPart.localScale = Vector3.Lerp(mainPart.localScale, Vector3.one * (isMouseOn ? 1.05f : 1f), Time.deltaTime * 8);
			mainPart.localPosition = Vector3.Lerp(mainPart.localPosition, new Vector3(0, isMouseOn ? 4 : 0, 0), Time.deltaTime * 8);
			mainPart.localEulerAngles = Vector3.Lerp(mainPart.localEulerAngles, new Vector3(0, 0, isMouseOn ? 2 : 0), Time.deltaTime * 5);
		}

	}
}
