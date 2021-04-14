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
	public class EndTurnButton: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler {
		public CardsManager manager;

		public bool isEnable = true;

		public bool isMouseOn;

		public TextMeshProUGUI text;

		public Action onClicked;

		public Image bg;
		private void Update() {
			if(isEnable) {
				bg.color = Color.Lerp(bg.color, isMouseOn ? new Color(0.364f, 0.64f, 0.849f, 0.65f) : new Color(0.434f, 0.757f, 1f, 0.65f), Time.deltaTime * 10);
			} else {
				bg.color = Color.Lerp(bg.color, new Color(0, 0, 0, 0.65f), Time.deltaTime * 10);
			}
		}

		public void OnPointerDown(PointerEventData eventData) {
			if(isEnable) {
				text.fontMaterial.SetFloat("_UnderlayOffsetX", 0);
				text.fontMaterial.SetFloat("_UnderlayOffsetY", 0);
				//Debug.Log("Down");
			}
		}
		public void OnPointerUp(PointerEventData eventData) {
			if(isEnable) {
				text.fontMaterial.SetFloat("_UnderlayOffsetX", 1);
				text.fontMaterial.SetFloat("_UnderlayOffsetY", -1);
				//Debug.Log("Up");
				if(isMouseOn) {
					//end turn
					onClicked?.Invoke();
				}
			}
		}

		public void OnPointerEnter(PointerEventData eventData) {
			if(isEnable) {
				isMouseOn = true;
			}
		}

		public void OnPointerExit(PointerEventData eventData) {
			if(isEnable) {
				isMouseOn = false;
			}
		}
	}
}
