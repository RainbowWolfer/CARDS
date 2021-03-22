using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace CARDS.UserInterface.InGameHint {
	public class UpgradeButton: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		public bool isMouseOn;
		public bool isOn;
		public bool enable;
		public Action onClicked;

		public Image bg;
		public Shadow shadow;
		public TextMeshProUGUI content;

		private void Awake() {
			onClicked += () => isOn = !isOn;
		}
		private void Update() {
			if(!enable) {
				content.text = "No Upgrade";
				bg.color = new Color(0, 0, 0, 0.25f);
				shadow.effectDistance = new Vector2(3, -3);
				return;
			}
			content.text = "View Upgrade";
			if(isMouseOn && Input.GetMouseButtonUp(0)) {
				onClicked?.Invoke();
				shadow.effectDistance = new Vector2(3, -3);
			} else if(isMouseOn && Input.GetMouseButtonDown(0)) {
				shadow.effectDistance = Vector2.zero;
			} else if(!isMouseOn) {
				shadow.effectDistance = new Vector2(3, -3);
			}

			Color c;
			if(isOn) {
				c = isMouseOn ? new Color(0, 1, 0, 0.25f) : new Color(0, 0.85f, 0, 0.25f);
			} else {
				c = isMouseOn ? new Color(1, 1, 1, 0.25f) : new Color(0.75f, 0.75f, 0.75f, 0.25f);
			}

			bg.color = c;
		}
		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
	}
}
