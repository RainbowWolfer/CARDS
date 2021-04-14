using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static CARDS.UserInterface.ObjectInfoSubSection;

namespace CARDS.UserInterface {
	/// <summary>
	/// Used for ActiveObject With Plate
	/// </summary>
	public class PlateInformation: DescriptionInformation {
		public Plate plate;
		public ObjectInfoSubSection section1;
		public ObjectInfoSubSection section2;


		public TextMeshProUGUI titleBuffText;
		public Image healthBG;
		public Image healthFill;
		public TextMeshProUGUI healthText;

		public TextMeshProUGUI buffText;
		public float height = 1;
		public void PopUp(ActiveObject ao) {
			plate = ao.GetComponent<Plate>();

			canvasParent.SetActive(true);
			current = ao;

			(transform as RectTransform).localPosition = UI.GetScreenPosition(new Vector3(ao.pos.x, height, ao.pos.y) - Grid.Offset<Vector3>()).Item2;

		}
		public void Clear() {
			canvasParent.SetActive(false);
			current = null;
		}
		private void Update() {
			hasMouseOn = false;
			if(section1.isMouseOn) {
				section1.showType = ShowType.Expand;
				section2.showType = ShowType.Shrink;
				hasMouseOn = true;
			} else if(section2.isMouseOn) {
				section1.showType = ShowType.Shrink;
				section2.showType = ShowType.Expand;
				hasMouseOn = true;
			}
			if(!hasMouseOn) {
				section1.showType = ShowType.Normal;
				section2.showType = ShowType.Normal;
			}
			if(current != null) {
				healthFill.fillAmount = current.health / (float)current.maxHealth;
				healthText.text = current.health + "/" + current.maxHealth;

				titleBuffText.text = current.buff.duration > 0 ? "B" : "";
				if(current.buff.duration > 0) {
					buffText.text = current.buff.type + " : " + current.buff.duration;
					healthBG.rectTransform.sizeDelta = new Vector2(78, 15);
					titleBuffText.enabled = true;
				} else {
					buffText.text = "No Buff";
					healthBG.rectTransform.sizeDelta = new Vector2(96, 15);
					titleBuffText.enabled = false;
				}
			}

		}
	}
}
