using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CARDS.Scene;

namespace CARDS {
	public class InGameHintSection: MonoBehaviour {
		public Image bg;
		public TextMeshProUGUI hintText;
		public TextMeshProUGUI winConditionText;

		private bool _showBackButton;
		public bool showBackButton {
			get => _showBackButton;
			set {
				backButton.gameObject.SetActive(value);
				_showBackButton = value;
			}
		}

		public bool showCardsDisplay;

		public Button backButton;

		public CardsDisplay cardsDisplay;

		public RectTransform battleSummaryRT;
		private bool showBS;

		public TextMeshProUGUI timeText;

		private void Awake() {
			battleSummaryRT.gameObject.SetActive(true);
			showBackButton = false;
			backButton.onClicked += () => {
				Game.ClearLevel();
				Game.Instance.sceneSetting.freeCamera = false;
				Game.Instance.sceneSetting.SetMenuCurrent();

				CardsManager.Instance.ClearCards();

				StartMenu.Instance.Initialize();
				ClearBaatleSummary();
			};
		}
		private float cv1;
		private float cv2;
		private void Update() {
			battleSummaryRT.sizeDelta = new Vector2(battleSummaryRT.sizeDelta.x, Mathf.SmoothDamp(battleSummaryRT.sizeDelta.y, showBS ? 300 : 0, ref cv1, 0.2f));

			cardsDisplay.rectTransform.anchoredPosition = new Vector2(0, Mathf.SmoothDamp(cardsDisplay.rectTransform.anchoredPosition.y, showCardsDisplay ? -150 : -1050, ref cv2, 0.2f));

		}

		public void ShowCardDisplayer(string title, List<Card> cards) {
			UI.Instance.showUpInGameHint = true;
			showCardsDisplay = true;
			cardsDisplay.Initialize(title, cards);

		}
		public void HideCardDisplayer() {
			UI.Instance.showUpInGameHint = false;
			showCardsDisplay = false;
		}

		public void ShowHintText() {
			hintText.gameObject.SetActive(true);
			winConditionText.gameObject.SetActive(false);
		}
		public void ShowWinConditionText(string str) {
			hintText.gameObject.SetActive(false);
			winConditionText.gameObject.SetActive(true);
			winConditionText.text = str;
		}


		public void LoadBattleSummary() {
			showBS = true;
			timeText.text = Game.info.GetTimePassedString();
			showBackButton = true;
		}
		public void ClearBaatleSummary() {
			showBS = false;
		}
	}
}
