using CARDS.Scene;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace CARDS.UserInterface.InGameHint {
	public class BattleSummarySection: SubSection {
		public RectTransform top;
		public TextMeshProUGUI timeText;

		public Button backButton;

		private bool _showBackButton;
		public bool ShowBackButton {
			get => _showBackButton;
			set {
				backButton.gameObject.SetActive(value);
				_showBackButton = value;
			}
		}
		private void Awake() {
			showTop = false;
			top.sizeDelta = new Vector2(top.sizeDelta.x, 0);

			ShowBackButton = false;

			backButton.onClicked += () => {
				Game.ClearLevel();
				Game.Instance.sceneSetting.freeCamera = false;
				Game.Instance.sceneSetting.SetMenuCurrent();

				CardsManager.Instance.ClearCards();

				StartMenu.Instance.Initialize();
				ShowBackButton = false;
				Disable();
			};
		}
		public bool showTop;

		private float cv1;
		private void Update() {
			top.sizeDelta = new Vector2(top.sizeDelta.x, Mathf.SmoothDamp(top.sizeDelta.y, showTop ? 300 : 0, ref cv1, 0.2f));

		}

		public void Enable(Coroutine wait) {
			base.Enable();
			ShowBackButton = false;
			showTop = false;

			timeText.text = Game.info.GetTimePassedString();
			if(coroutine_BS == null) {
				coroutine_BS = StartCoroutine(ShowBattleSummaryAsync(wait));
			}
		}

		public Coroutine coroutine_BS;
		private IEnumerator ShowBattleSummaryAsync(Coroutine wait) {
			yield return wait;
			ShowBackButton = true;
			showTop = true;
			UI.Instance.missionListManager.height = -300;
			coroutine_BS = null;
		}

		public override void Disable() {
			base.Disable();
			showTop = false;
		}
	}
}
