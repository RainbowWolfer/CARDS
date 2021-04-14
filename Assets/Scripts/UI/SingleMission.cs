using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CARDS.UserInterface {
	public class SingleMission: MonoBehaviour {
		public MissionListManager manager;
		public Image icon;
		public Image fill;
		public TextMeshProUGUI text;

		public bool finished;

		private Coroutine coroutine;

		private void Update() {
			fill.enabled = finished;
		}
		public void Play(string str) {
			if(coroutine == null) {
				coroutine = StartCoroutine(PlayAsync(str));
			}
		}

		private IEnumerator PlayAsync(string str) {
			text.text = "";
			icon.fillAmount = 0;
			float cv = 0;
			while(icon.fillAmount <= 0.99f) {
				icon.fillAmount = Mathf.SmoothDamp(icon.fillAmount, 1, ref cv, 0.1f);
				yield return null;
			}
			icon.fillAmount = 1f;
			for(int i = str.Length - 1; i >= 0; i--) {
				text.text = str[i] + text.text;
				yield return null;
				yield return null;
			}
			coroutine = null;
		}

	}
}
