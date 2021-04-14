using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CARDS.UserInterface {
	public class SingleOperationInfo: MonoBehaviour {
		public OperationInfoManager manager;
		public Image bg;
		public TextMeshProUGUI title;
		public RectTransform rectTransform => transform as RectTransform;

		public float actualHeight;
		private bool exited = false;

		public float time;

		private void Update() {
			rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, new Vector2(10, actualHeight), Time.deltaTime * 10);
			time -= Time.deltaTime;
			if(time <= 0 && !exited) {
				manager.RemoveInfo(this);
				exited = true;
			}
		}

	}
}
