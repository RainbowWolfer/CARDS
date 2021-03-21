using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

namespace CARDS.UserInterface.InGameHint {
	public class CardsDisplaySection: SubSection {
		public Button backButton;

		public TextMeshProUGUI rightTitle;
		public TextMeshProUGUI leftTitle;
		public TextMeshProUGUI descriptionText;
		public TextMeshProUGUI nameText;
		public TextMeshProUGUI effectText;

		public CardsPoolDisplay displayer;

		public GameObject prefab_card;

		public SingleCardDisplay currentCard;

		public List<Card> cards;
		private void Awake() {
			backButton.onClicked += () => {
				Disable();
			};
		}
		[SerializeField]
		private float y;
		private float cv1;
		private void Update() {
			rectTransform.anchoredPosition = new Vector2(0, Mathf.SmoothDamp(rectTransform.anchoredPosition.y, isActive ? -150 : -1050, ref cv1, 0.2f));

		}
		public void Initialize(string title, List<Card> cards) {
			this.cards = cards;
			rightTitle.text = title;
			leftTitle.text = cards.Count + " Cards";

			foreach(Card item in cards) {
				var scd = Instantiate(prefab_card, displayer.transform).GetComponent<SingleCardDisplay>();
				scd.Initialize(item);
				scd.onClick += () => {
					SelectCard(scd);
					Debug.Log("Click");
				};
				displayer.AddCard(scd);
			}

			SelectCard(displayer.cards[0]);

		}
		public void SelectCard(SingleCardDisplay scd) {
			foreach(SingleCardDisplay item in displayer.cards) {
				Debug.Log(scd == item);
				item.isSelected = scd == item;
				item.ChangeFrameAlpha(item.isSelected ? 1 : 0);
				if(item.isSelected) {
					UpdateInfo(item.card);
				}
			}
		}
		public void UpdateInfo(Card c) {
			nameText.text = Card.RefillSpace(c.cardName.ToString()) + "\n - " + c.ability;
			descriptionText.text = c.description;

		}
	}
}
