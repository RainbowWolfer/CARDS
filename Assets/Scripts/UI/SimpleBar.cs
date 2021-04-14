using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CARDS.UserInterface {
	public class SimpleBar: StateBar {
		public Image circle;
		public TextMeshProUGUI healthText;

		protected override void Update() {
			base.Update();
			circle.fillAmount = ao.health / (float)ao.maxHealth;
			healthText.text = ao.health.ToString();

		}
	}
}
