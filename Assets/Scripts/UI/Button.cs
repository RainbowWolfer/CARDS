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
	public class Button: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler {
		public Action onClicked;

		public bool isEnable = true;

		public bool isMouseOn;

		public string text;

		public Image bg;
		public TextMeshProUGUI title;

		private void Update() {
			title.text = text;
			if(isEnable) {
				bg.color = Color.Lerp(bg.color, isMouseOn ? new Color(0, 0, 0, 0.5f) : new Color(0.7f, 0.7f, 0.7f, 0.5f), Time.deltaTime * 10);
			} else {
				isMouseOn = false;
				bg.color = Color.black;
			}

		}

		private void OnValidate() {
			gameObject.name = "Button_" + text;
			title.text = text;
		}

		public void OnPointerClick(PointerEventData eventData) {
			if(isEnable) {
				onClicked?.Invoke();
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
