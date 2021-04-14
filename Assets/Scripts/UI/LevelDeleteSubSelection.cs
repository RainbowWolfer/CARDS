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
	public class LevelDeleteSubSelection: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler {
		public bool isMouseOn;
		public Action onClicked;
		public void OnPointerClick(PointerEventData eventData) {
			onClicked?.Invoke();
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
	}
}
