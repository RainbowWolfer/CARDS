using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CARDS.UserInterface.InGameHint {
	public class SingleCardDisplay: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		public RectTransform rectTransform => transform as RectTransform;
		public bool isMouseOn;
		public bool isSelected;
		public Action onClick;

		public Card card;

		public Image frame;

		public RectTransform mainPart;
		public Image bgImage;
		public Image alphaFill;
		public TextMeshProUGUI title;
		public Image icon;
		public TextMeshProUGUI numberText;
		public Image apCostImg;
		public TextMeshProUGUI apCostText;

		public void Initialize(Card card) {
			this.card = card;
			if(card == null) {
				bgImage.sprite = null;
				bgImage.color = new Color(0.3f, 0.3f, 0.3f);
				title.text = "Empty";
				return;
			}
			bgImage.color = Color.white;
			if(card.image == null) {
				if(card.defaultColor == null) {
					card.defaultColor = Game.RandomColor();
				}
				bgImage.color = card.defaultColor.Value;
			} else {
				bgImage.sprite = card.image;
			}
			title.text = Card.RefillSpace(card.cardName.ToString());

			numberText.text = card.showNumber.ToString();
			icon.sprite = card.icon;

			apCostText.text = card.apCost.ToString();

		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
		public void ChangeFrameAlpha(float a) {
			frame.color = new Color(frame.color.r, frame.color.g, frame.color.b, a);
		}
		private void Update() {
			if(isMouseOn && Input.GetMouseButtonDown(0)) {
				onClick?.Invoke();
			}
			alphaFill.rectTransform.localPosition = Vector3.Lerp(alphaFill.rectTransform.localPosition, new Vector3(isMouseOn ? -100 : -220, -15, 0), Time.deltaTime * 8);
			mainPart.localScale = Vector3.Lerp(mainPart.localScale, Vector3.one * (isMouseOn ? 1.05f : 1f), Time.deltaTime * 8);
			mainPart.localPosition = Vector3.Lerp(mainPart.localPosition, new Vector3(0, isMouseOn ? 4 : 0, 0), Time.deltaTime * 8);
			mainPart.localEulerAngles = Vector3.Lerp(mainPart.localEulerAngles, new Vector3(0, 0, isMouseOn ? 2 : 0), Time.deltaTime * 5);
		}

	}
}
