using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace CARDS.UserInterface {
	public class ObjectInfoSubSection: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		public DescriptionInformation info;
		public RectTransform rectTransform => transform as RectTransform;

		public CanvasGroup canvasGroup;
		public CanvasGroup subCanvasGroup;

		public float canvasAlpha = 1;

		[Space]
		public TextMeshProUGUI mainText;
		public CanvasGroup title;
		public CanvasGroup subTitle;
		private float titleAlpha;
		private float subTitleAlpha;

		[Space]
		public ShowType showType;
		[Header("Original")]
		public float originalAP;
		public float originalSize;
		[Header("Target")]
		public float targetAP;
		public float targetSize;
		[Header("Shrink1")]
		public float shrinkAP1;
		public float shrinkSize1;
		[Header("Shrink2  -  Mainly Used for 2 and 3 in Downside")]
		public float shrinkAP2;
		public float shrinkSize2;
		[Space]

		public int currentIndex;
		public bool isMouseOn;

		private float subCanvasGroupAlpha;

		private float cv1;
		private float cv2;
		private float cv3;
		private float cv4;
		private float cv5;
		private float cv6;
		private void Update() {
			float apHeight;
			float sizeHeight;
			subCanvasGroupAlpha = 0;
			switch(showType) {
				case ShowType.Normal:
					subTitleAlpha = 0;
					titleAlpha = 1;
					apHeight = originalAP;
					sizeHeight = originalSize;
					break;
				case ShowType.Expand:
					subTitleAlpha = 1;
					titleAlpha = 0;
					apHeight = targetAP;
					sizeHeight = targetSize;
					subCanvasGroupAlpha = 1;
					break;
				case ShowType.Shrink:
					subTitleAlpha = 0;
					titleAlpha = 0;
					if(currentIndex == 1 || currentIndex == 4) {
						apHeight = shrinkAP1;
						sizeHeight = shrinkSize1;
					} else {
						if(info.index <= 2) {
							apHeight = shrinkAP2;
							sizeHeight = shrinkSize2;
						} else {//3 4
							apHeight = shrinkAP1;
							sizeHeight = shrinkSize1;
						}
					}
					break;
				default:
					throw new Exception();
			}

			rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, Mathf.SmoothDamp(rectTransform.anchoredPosition.y, apHeight, ref cv1, 0.1f));
			rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, Mathf.SmoothDamp(rectTransform.sizeDelta.y, sizeHeight, ref cv2, 0.1f));

			canvasGroup.alpha = Mathf.SmoothDamp(canvasGroup.alpha, canvasAlpha, ref cv3, 0.05f);
			subCanvasGroup.alpha = Mathf.SmoothDamp(subCanvasGroup.alpha, subCanvasGroupAlpha, ref cv4, 0.05f);
			if(title != null) {
				title.alpha = Mathf.SmoothDamp(title.alpha, titleAlpha, ref cv5, 0.05f);
			}
			if(subTitle != null) {
				subTitle.alpha = Mathf.SmoothDamp(subTitle.alpha, subTitleAlpha, ref cv6, 0.05f);
			}
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
		public enum ShowType {
			Normal, Expand, Shrink
		}
	}
}
