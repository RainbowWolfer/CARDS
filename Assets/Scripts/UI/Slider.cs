using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace CARDS.UserInterface {
	public class Slider: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IEndDragHandler, IDragHandler {
		public RectTransform rectTransform => transform as RectTransform;

		public bool isMouseOn;

		public Action onDrag;
		public Action beginDrag;
		public Action endDrag;
		private void Update() {
			
		}

		public void OnBeginDrag(PointerEventData eventData) {
			//Debug.Log("Begin");
			beginDrag?.Invoke();
		}

		public void OnDrag(PointerEventData eventData) {
			//Debug.Log("On");
			transform.localPosition = new Vector3(eventData.position.x - Screen.width / 2, -15, 0);
			onDrag?.Invoke();
		}

		public void OnEndDrag(PointerEventData eventData) {
			//Debug.Log("End");
			endDrag?.Invoke();
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
	}
}
