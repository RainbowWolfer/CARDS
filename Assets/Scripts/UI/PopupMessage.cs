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
	public class PopupMessage: MonoBehaviour {
		public Image bg;
		public TextMeshProUGUI text;

		private void Awake() {
			text.text = "";
			bg.fillOrigin = 0;
			bg.fillAmount = 0;
		}

		private Coroutine playCoroutine;
		public Coroutine GetCoroutine() => playCoroutine;
	
		/// <returns>Time</returns>
		public float Play(string str, float waitTime, float transitionTime = 0.25f, int textShowPerFrame = 3) {
			ClearCurrent();
			if(playCoroutine == null) {
				playCoroutine = UI.Instance.StartCoroutine(PlayAsync(str, waitTime, transitionTime, textShowPerFrame));
			}
			return transitionTime + waitTime + str.Length * textShowPerFrame * Time.deltaTime;
		}

		public void ClearCurrent() {
			if(playCoroutine != null) {
				UI.Instance.StopCoroutine(playCoroutine);
				playCoroutine = null;
				bg.fillAmount = 0;
				text.text = "";
			} else {
				//Debug.LogWarning("PopUp Message Coroutine is not NULL");
			}
		}

		private IEnumerator PlayAsync(string str, float waitTime, float transitionTime, int textShowPerFrame) {
			text.text = "";
			bg.fillOrigin = 0;
			bg.fillAmount = 0;
			float cv1 = 0;
			while(bg.fillAmount <= 0.99f) {
				bg.fillAmount = Mathf.SmoothDamp(bg.fillAmount, 1, ref cv1, transitionTime);
				yield return null;
			}
			bg.fillAmount = 1;

			for(int i = 0; i < str.Length; i++) {
				text.text += str[i];
				for(int j = 0; j < textShowPerFrame; j++) {
					yield return null;
				}
			}
			yield return new WaitForSeconds(waitTime);
			bg.fillOrigin = 1;

			float cv2 = 0;
			while(bg.fillAmount >= 0.01f) {
				bg.fillAmount = Mathf.SmoothDamp(bg.fillAmount, 0, ref cv2, transitionTime * 0.6f);
				yield return null;
			}
			bg.fillAmount = 0;
			playCoroutine = null;
		}

	}
}
