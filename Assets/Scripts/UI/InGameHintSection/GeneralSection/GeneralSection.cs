using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CARDS.UserInterface.InGameHint {
	public class GeneralSection: SubSection {
		public Image bg;

		[Space(20)]
		public TextMeshProUGUI normalText;
		public TextMeshProUGUI winConditionText;

		private TextMeshProUGUI[] AllTexts => new TextMeshProUGUI[] { normalText, winConditionText };

		private float cv;
		private void Update() {
			float target = 0;
			rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, Mathf.SmoothDamp(rectTransform.anchoredPosition.y, target, ref cv, 0.4f));
		}
		private void Show(TextMeshProUGUI show) {
			foreach(var item in AllTexts) {
				item.gameObject.SetActive(show == item);
			}
		}

		public void ShowNormalText() {
			Show(normalText);
			normalText.gameObject.SetActive(true);
		}
		public void ShowWinConditionText(string str) {
			Show(winConditionText);
			winConditionText.gameObject.SetActive(true);
			winConditionText.text = str;
		}
	}
}
