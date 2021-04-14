using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace CARDS.UserInterface {
	public class HintSelector: MonoBehaviour {
		[Space]
		public string title;
		[TextArea(5, 10)]
		public string content;
		[Space]
		public bool isMouseOn;
		public Action onClicked;
		private void Update() {
			isMouseOn = UI.IsContact(transform as RectTransform);
			if(Input.GetMouseButtonDown(0) && isMouseOn) {
				HintSection.ShowHint(title, content, 4);
			}
		}
	}
}
