using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace CARDS.UserInterface {
	public class SingleObjectSelection: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler {
		public LevelEditor levelEditor;

		public ObjectProperty property;
		public int representID => property.id;

		public bool isMouseOn;
		public bool isSelected;

		public Image bg;
		public Image img;
		public Image frame;


		private void Update() {
			frame.enabled = isSelected;
			bg.color = Color.Lerp(bg.color, isMouseOn ? new Color(0.8f, 0.8f, 0.8f, 0.2f) : new Color(1, 1, 1, 0.2f), Time.deltaTime * 7);
		}
		public void SetSprite(Sprite sprite) {
			img.sprite = sprite;
		}

		public void OnPointerClick(PointerEventData eventData) {
			levelEditor.SelectObject(this);
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
	}
}
