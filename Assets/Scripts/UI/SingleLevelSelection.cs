using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace CARDS.UserInterface {
	public class SingleLevelSelection: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler/*, IDragHandler, IBeginDragHandler, IEndDragHandler*/ {
		public LevelEditor levelEditor;

		public Level presentLevel;

		public Image bg;
		public TextMeshProUGUI text;
		public TMP_InputField inputField;

		//public RectTransform deleteParent;
		//public float deleteParentX;
		//public TextMeshProUGUI deleteText;

		public RectTransform bar;

		public LevelDeleteSubSelection sub;

		public TextMeshProUGUI timeModifiedText;

		public bool functioningAsAdding = false;

		public bool isSelected;
		public bool isMouseOn;

		public void StartRename() {
			inputField.text = presentLevel.name;
			inputField.gameObject.SetActive(true);
		}

		public void FinishRename(bool comfirm) {
			if(!string.IsNullOrEmpty(inputField.text) && comfirm) {
				presentLevel.name = inputField.text;
				text.text = inputField.text;
			}
			inputField.gameObject.SetActive(false);
		}

		private void Awake() {
			//deleteParentX = 360;
			bar.sizeDelta = Vector2.zero;
			if(!functioningAsAdding) {
				sub.onClicked += () => {
					UI.Instance.popupMessage.Play("Deleted " + presentLevel.name, 1.5f, 0.15f, 2);
					levelEditor.RemoveLevel(presentLevel);
				};
			}
		}
		private void Update() {
			bg.color = Color.Lerp(bg.color, isMouseOn ? new Color(0.85f, 0.85f, 0.85f, 0.4f) : new Color(0.7f, 0.7f, 0.7f, 0.4f), Time.deltaTime * 5);

			text.color = isSelected ? Color.black : Color.white;

			if(!functioningAsAdding) {
				Vector2 size = new Vector2 {
					x = sub.isMouseOn && !inputField.gameObject.activeSelf ? 340 : 20,
					y = isMouseOn && !inputField.gameObject.activeSelf ? 80 : 0,
				};
				bar.sizeDelta = Vector2.Lerp(bar.sizeDelta, size, Time.deltaTime * 20);

				float alpha = sub.isMouseOn && !inputField.gameObject.activeSelf ? 0 : 1;
				timeModifiedText.color = Color.Lerp(timeModifiedText.color, new Color(timeModifiedText.color.r, timeModifiedText.color.g, timeModifiedText.color.b, alpha), Time.deltaTime * 20);
			}
		}

		public void UpdateLevelLastModifiedTime() {
			timeModifiedText.text = presentLevel.lastModifiedTime.ToString();
		}

		public void OnPointerClick(PointerEventData eventData) {
			if(eventData.button != PointerEventData.InputButton.Left) {
				return;
			}
			if(functioningAsAdding) {
				levelEditor.AddNewLevel();
			} else {
				levelEditor.SelectLevel(this);
			}
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}


	}
}
