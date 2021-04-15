using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace CARDS.UserInterface {
	public class SingleLift: MonoBehaviour {
		public LiftingUI liftingUI;
		public RectTransform rectTransform => transform as RectTransform;

		public Animator anim;
		public CanvasGroup canvasGroup;
		public Image icon;
		public TextMeshProUGUI numberText;

		public void Initialize(Sprite img, int number) {
			icon.sprite = img;
			icon.SetNativeSize();
			float ratio = icon.preferredWidth / icon.preferredHeight;
			icon.rectTransform.sizeDelta = new Vector2(25f * ratio, 25f);

			numberText.text = (number >= 0 ? "+" : "-") + Mathf.Abs(number).ToString();
			canvasGroup.alpha = 0;
		}

		public void StartAnimation(Vector2 pos, float liftHeight = 50) {
			pos += Vector2.up * 50;
			rectTransform.anchoredPosition = pos;
			liftingUI.StartCoroutine(Animation(pos, liftHeight));

		}

		private static float speedMul = 5;
		private IEnumerator Animation(Vector2 pos, float liftHeight) {
			while(!FloatCompare(rectTransform.anchoredPosition.y, pos.y + liftHeight)) {
				rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, Mathf.Lerp(rectTransform.anchoredPosition.y, pos.y + liftHeight, Time.deltaTime * speedMul));
				canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 1, Time.deltaTime * speedMul);
				yield return null;
			}
			yield return new WaitForSeconds(0.5f);
			while(!FloatCompare(rectTransform.anchoredPosition.y, pos.y + liftHeight * 1.5f)) {
				rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, Mathf.Lerp(rectTransform.anchoredPosition.y, pos.y + liftHeight * 1.5f, Time.deltaTime * speedMul));
				canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, 0, Time.deltaTime * speedMul);
				yield return null;
			}
			Destroy(this.gameObject);
		}
		private bool FloatCompare(float a, float b, float m = 0.2f) {
			return Mathf.Abs(a - b) < m;
		}
	}
}
