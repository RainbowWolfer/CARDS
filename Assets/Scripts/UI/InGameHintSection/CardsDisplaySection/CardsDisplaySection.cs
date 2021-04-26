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
		public UpgradeButton upButton;

		public TextMeshProUGUI rightTitle;
		public TextMeshProUGUI leftTitle;
		public TextMeshProUGUI descriptionText;
		public TextMeshProUGUI nameText;
		public TextMeshProUGUI effectText;

		public RectTransform detailSection;

		public CardsPoolDisplay displayer;

		public GameObject prefab_card;

		public SingleCardDisplay currentCard;

		public List<Card> cards;
		private void Awake() {
			backButton.onClicked += () => {
				Disable();
				UI.Instance.showUpInGameHint = false;
			};
		}
		[SerializeField]
		private float y;
		private float cv1;
		private float cv2;
		private void Update() {
			rectTransform.anchoredPosition = new Vector2(0, Mathf.SmoothDamp(rectTransform.anchoredPosition.y, isActive ? -150 : -1050, ref cv1, 0.2f));

			detailSection.sizeDelta = new Vector2(detailSection.sizeDelta.x, Mathf.SmoothDamp(detailSection.sizeDelta.y, 170, ref cv2, 0.3f));

		}
		private void SetDetailSectionY(float y) {
			detailSection.sizeDelta = new Vector2(detailSection.sizeDelta.x, y);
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
					SetDetailSectionY(0);
					upButton.enable = true;
				}
			}
		}
		public void UpdateInfo(Card c) {
			nameText.text = Card.RefillSpace(c.cardName.ToString()) + "\n - " + c.cardType.ToString();
			descriptionText.text = c.GetDescription();
			string C(bool b) => b ? "green" : "red";
			effectText.text =
			"<color=" + C(c.targetType.self) + ">Self</color>\t\t" +
			"<color=" + C(c.targetType.enemy) + ">Enemy</color>\n" +
			"<color=" + C(c.targetType.block) + ">Block</color>\t" +
			"<color=" + C(c.targetType.empty) + ">Empty</color>";
		}
	}
}
