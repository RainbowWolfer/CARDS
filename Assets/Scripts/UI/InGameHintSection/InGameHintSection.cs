using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CARDS.Scene;

namespace CARDS.UserInterface.InGameHint {
	public class InGameHintSection: MonoBehaviour {
		public GeneralSection generalSection;
		public CardsDisplaySection cardsDisplaySection;
		public BattleSummarySection battleSection;
		
		private void Awake() {
			generalSection.Enable();
			cardsDisplaySection.Disable();
			battleSection.Disable();
		}

		private void Update() {
			
		}

		public void ShowCardDisplayer(string title, List<Card> cards) {
			UI.Instance.showUpInGameHint = true;
			cardsDisplaySection.Enable();
			cardsDisplaySection.Initialize(title, cards);
		}
	}
}
