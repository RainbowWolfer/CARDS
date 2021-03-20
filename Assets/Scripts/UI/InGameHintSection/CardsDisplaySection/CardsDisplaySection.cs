using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

namespace CARDS.UserInterface.InGameHint {
	public class CardsDisplaySection: SubSection {

		private const int cardWidth = 270;//180 * 1.5

		public Button backButton;

		public TextMeshProUGUI rightTitle;

		public CardsPoolDisplay displayer;

		public GameObject prefab_card;

		public SingleCardDisplay currentCard;

		private void Awake() {
			backButton.onClicked += () => {
				Disable();
			};
		}
		private float cv1;
		private void Update() {
			rectTransform.anchoredPosition = new Vector2(0, Mathf.SmoothDamp(rectTransform.anchoredPosition.y, isActive ? -150 : -1050, ref cv1, 0.2f));

		}
		public void Initialize(string title, List<Card> cards) {
			rightTitle.text = title;

			foreach(Card item in cards) {
				var scd = Instantiate(prefab_card, displayer.transform).GetComponent<SingleCardDisplay>();
				displayer.AddCard(scd);
			}
			//int number = (Screen.width - 100) / (cardWidth + 20);//add gap

			//int pages = Mathf.CeilToInt(cards.Count / (float)number);

			//Debug.Log(Screen.width + " : " + number + "_P +" + pages + " _ C" + cards.Count);
			//for(int i = 0; i < pages; i++) {
			//	var cpd = Instantiate(cardPrefab, this.transform).GetComponent<CardsPoolDisplay>();
			//	cpd.transform.localPosition = new Vector3();

			//	var cs = new List<Card>();
			//	for(int j = 0; j < cards.Count; j++) {
			//		if(number * i <= j && j < number * (i + 1)) {
			//			cs.Add(cards[j]);
			//		}
			//	}
			//	cpd.Initialize(cs);
			//}

		}

	}
}
