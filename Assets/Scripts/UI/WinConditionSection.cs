using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace CARDS.UserInterface {
	public class WinConditionSection: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler {
		public Action<WinConditionSection> onClicked;
		public bool isMain = false;
		public bool isMouseOn;

		public Image bg;
		public Image left;
		public TextMeshProUGUI title;
		public Image icon;

		public bool isSelected;

		private void Update() {
			if(!isMain) {
				bg.color = Color.Lerp(bg.color, isMouseOn ? new Color(0.2f, 0.2f, 0.2f, 1) : new Color(0.33f, 0.33f, 0.33f, 1), Time.deltaTime * 10);
			}
		}

		public void OnPointerClick(PointerEventData eventData) {
			onClicked?.Invoke(this);
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
	}
}
