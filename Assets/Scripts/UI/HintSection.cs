using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace CARDS {
	public class HintSection: MonoBehaviour {
		public static HintSection Instance;
		public CanvasGroup canvasParent;

		public Image bg;
		public TextMeshProUGUI titleText;

		[TextArea(10, 20)]
		public TextMeshProUGUI contentText;

		public float hideTimer;

		private void Awake() {
			Instance = this;
			Hide();
		}
		private void Update() {
			hideTimer = Mathf.Clamp(hideTimer - Time.deltaTime, 0, int.MaxValue);

			bool show = hideTimer > 0f;
			canvasParent.alpha = Mathf.MoveTowards(canvasParent.alpha, show ? 1 : 0, Time.deltaTime * 10);
		}
		public static void ShowHint(string title, string content, int showTime) {
			//Instance.canvasParent.alpha = 1;
			Instance.titleText.text = title;
			Instance.contentText.text = content;
			Instance.hideTimer = showTime;
		}
		public static void Hide() {
			Instance.canvasParent.alpha = 0;
			Instance.titleText.text = "";
			Instance.contentText.text = "";
			Instance.hideTimer = 0f;
		}
	}
}
