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
	public class PathfindConfirmation: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		public GameObject parent;
		public Image bg;
		public TextMeshProUGUI text;
		public Button button;
		public bool isMouseOn;

		private int cost;

		public RectTransform rectTransform => transform as RectTransform;

		public List<Node> path;
		public void Popup(Vector2Int pos, int cost, List<Node> path) {
			this.cost = cost;
			parent.SetActive(true);
			button.isMouseOn = false;
			this.path = path;
			(bool, Vector3) v = UI.GetScreenPosition(new Vector3(pos.x, 0, pos.y) - Grid.Offset<Vector3>());
			rectTransform.localPosition = v.Item2;
			if(CardsManager.Instance.actionPoint < cost) {
				text.text = cost + " AP";
				text.color = Color.red;
				button.isEnable = false;
			} else {
				text.text = cost + " AP";
				text.color = Color.white;
				button.isEnable = true;
			}
		}
		public void Clear() {
			isMouseOn = false;
			parent.SetActive(false);
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}

		private void Awake() {
			parent.SetActive(false);
			button.onClicked += () => {
				parent.SetActive(false);
				//player go
				Game.ActiveObjectMove(Player.Instance.tank, path);
				CardsManager.Instance.CostAP(cost);
			};
		}

	}
}
