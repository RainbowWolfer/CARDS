using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

namespace CARDS {
	public class CardsDisplay: MonoBehaviour {
		public InGameHintSection section;
		public RectTransform rectTransform => transform as RectTransform;
		private const int cardWidth = 270;//180 * 1.5

		public CardsPoolDisplay cpdPrefab;
		public Button backButton;

		public TextMeshProUGUI rightTitle;

		public CardsPoolDisplay pools;
		public CardsPoolDisplay currentPool;
		public SingleCardDisplay currentCard;

		private void Awake() {
			backButton.onClicked += () => {
				section.HideCardDisplayer();
			};
		}

		public void Initialize(string title, List<Card> cards) {
			rightTitle.text = title;
			int number = (Screen.width - 100) / (cardWidth + 20);//add gap

			int pages = Mathf.CeilToInt(cards.Count / (float)number);

			Debug.Log(Screen.width + " : " + number + "_P +" + pages + " _ C" + cards.Count);
			//int inter = 10;
			//var orientation = inter switch {
			//	1 => 2,
			//	2 => 3,
			//	4 => 2,
			//	5 => 1,
			//	_ => throw new Exception(),
			//};
			for(int i = 0; i < pages; i++) {
				var cpd = Instantiate(cpdPrefab, this.transform).GetComponent<CardsPoolDisplay>();
				cpd.transform.localPosition = new Vector3();

				var cs = new List<Card>();
				for(int j = 0; j < cards.Count; j++) {
					if(number * i <= j && j < number * (i + 1)) {
						cs.Add(cards[j]);
					}
				}
				cpd.Initialize(cs);
			}

		}

	}
}
