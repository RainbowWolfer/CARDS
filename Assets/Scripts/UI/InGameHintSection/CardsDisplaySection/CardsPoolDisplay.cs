using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.UserInterface.InGameHint {
	/// <summary> Layout </summary>
	public class CardsPoolDisplay: MonoBehaviour {
		public RectTransform rectTransform => transform as RectTransform;
		[SerializeField]
		private List<SingleCardDisplay> cards;

		public void AddCard(SingleCardDisplay card) {
			cards.Add(card);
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

		private void OnValidate() {
			UpdateLayout();
		}

		public Vector2 offset;
		public int gap = 20;
		private int TotalWidth => Screen.currentResolution.width - (int)offset.x;
		private const int W = 270;
		private const int H = 375;

		private void UpdateLayout() {
			//Debug.Log("Start Layout\n");
			int perRow = TotalWidth / (W + gap) + 1;
			//Debug.Log(perRow);
			for(int i = 0; i < cards.Count; i++) {
				RectTransform rt = cards[i].rectTransform;
				int row = i * (W /*+ gap*/) / (TotalWidth - gap * (perRow - 1));
				//Debug.Log(row + " : " + i + " : " + (W + gap) + " : " + TotalWidth);

				rt.anchoredPosition = new Vector2((i - row * perRow) * (W + gap), -row * (H + gap)) + offset;

				//int ix = 0;
				//int y;

				//rt.anchoredPosition = new Vector2(ix * (W + gap), 0);
			}

		}
	}
}
