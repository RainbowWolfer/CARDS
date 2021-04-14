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
	public class ObjectInformation: DescriptionInformation {
		public ObjectInfoSubSection section1;//NAME
		public ObjectInfoSubSection section2;//BUFF
		public ObjectInfoSubSection section3;//STATE
		public ObjectInfoSubSection section4;//ACTION

		public TextMeshProUGUI armorText;
		public Image healthFill;
		public TextMeshProUGUI healthText;

		public Image healthRing;
		public TextMeshProUGUI healthRingText;
		public Image armorRing;
		public TextMeshProUGUI armorRingtext;


		public List<ObjectInfoSubSection> sections => new List<ObjectInfoSubSection> { section1, section2, section3, section4 };

		public TextMeshProUGUI moveSpeedText;
		public TextMeshProUGUI attackRangeText;
		public TextMeshProUGUI attackDamagetext;

		public TextMeshProUGUI actionDescription;

		public void PopUp(ActiveObject ao, bool drawRange) {
			canvasParent.SetActive(true);
			current = ao;

			(transform as RectTransform).localPosition = UI.GetScreenPosition(new Vector3(ao.pos.x, 1, ao.pos.y) - Grid.Offset<Vector3>()).Item2;

			section4.mainText.text = ao.action.ToString() + "\n";
			actionDescription.text = ActionTypeClass.GetActionDescription(current.action);

			moveSpeedText.text = ao.moveSpeed.ToString();
			attackRangeText.text = ao.range.ToString();
			attackDamagetext.text = ao.basicDamage.ToString();

			if(drawRange) {
				Grid.ShowMoveRange(ao.pos, ao.moveSpeed);
				Grid.ShowAttackRange(ao.pos, ao.range);
			}
		}
		public void Clear() {
			canvasParent.SetActive(false);
			hasMouseOn = false;
			current = null;
			Grid.ClearMoveRange();
			Grid.ClearAttackRange();
		}

		private void Update() {
			hasMouseOn = false;
			for(int i = 0; i < sections.Count; i++) {
				if(sections[i].isMouseOn) {
					hasMouseOn = true;
					index = i + 1;
					sections[i].showType = ShowType.Expand;
					sections[i].canvasAlpha = 1;
				} else {
					sections[i].showType = ShowType.Shrink;
					sections[i].canvasAlpha = 0;
				}
			}
			if(!hasMouseOn) {
				sections.ForEach((s) => s.showType = ShowType.Normal);
				sections.ForEach((s) => s.canvasAlpha = 1);
			}
			if(current != null) {
				if(section3.showType == ShowType.Normal) {
					healthFill.fillAmount = current.health / (float)current.maxHealth;
					armorText.text = current.armor.ToString();
					healthText.text = current.health + "/" + current.maxHealth;
				}
				if(section3.showType == ShowType.Expand) {
					armorRing.fillAmount = current.armor / (float)current.maxHealth;
					armorRingtext.text = current.armor.ToString();
					healthRing.fillAmount = current.health / (float)current.maxHealth;
					healthRingText.text = current.health.ToString();
				}
			}

		}



	}
}
