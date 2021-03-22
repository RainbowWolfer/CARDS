using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.UserInterface.InGameHint {
	/// <summary> Layout </summary>
	public class CardsPoolDisplay: MonoBehaviour {
		public CardsDisplaySection section;
		public RectTransform rectTransform => transform as RectTransform;

		public List<SingleCardDisplay> cards;

		public RectTransform parent;

		public void AddCard(SingleCardDisplay card) {
			cards.Add(card);
			card.transform.SetParent(parent);
			UpdateLayout();
		}
		public void RemoveCard(SingleCardDisplay card) {
			if(cards.Contains(card)) {
				cards.Remove(card);
			} else {
				throw new Exception("Card Diaplayer not found");
			}
			UpdateLayout();
		}

		public float scorllSpeed = 500;
		public float y = -170;
		private Vector2 cv;
		private void Update() {
			float scroll = Input.GetAxis("Mouse ScrollWheel") * scorllSpeed;
			//Debug.Log((section.cards.Count / PerRow));
			y = Mathf.Clamp(y -= scroll, 0, (section.cards.Count / PerRow) * (H + gap));
			parent.anchoredPosition = Vector2.SmoothDamp(parent.anchoredPosition, new Vector2(0, y), ref cv, 0.15f);
		}
		private void OnValidate() {
			UpdateLayout();
		}

		public Vector2 offset;
		public int gap = 20;
		private int TotalWidth => Screen.currentResolution.width - (int)offset.x;
		private const int W = 270;
		private const int H = 375;
		private int PerRow => TotalWidth / (W + gap) + 1;

		private void UpdateLayout() {
			int curRow = 0;
			int curCol = 0;
			foreach(SingleCardDisplay item in cards) {
				RectTransform rt = item.rectTransform;
				rt.anchoredPosition = new Vector2(curCol * (W + gap), -curRow * (H + gap)) + offset;
				curCol++;
				if(curCol > PerRow - 1) {
					curCol = 0;
					curRow++;
				}

			}
		}
	}
}
