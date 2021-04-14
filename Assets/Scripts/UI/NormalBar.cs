using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CARDS.UserInterface {
	public class NormalBar: StateBar {
		public bool isPlayer;

		public Image healthFill;
		public Image healthProgressFill;
		public TextMeshProUGUI healthText;

		public Image armorIcon;
		public TextMeshProUGUI armorText;

		public TextMeshProUGUI buffIcon;
		public TextMeshProUGUI stateIcon;
		public Image playerIcon;

		public override void Initialize(ActiveObject ao) {
			base.Initialize(ao);
			if(Player.Instance != null) {
				isPlayer = Player.Instance.tank == ao;
			}
		}

		protected override void Update() {
			base.Update();

			healthFill.fillAmount = ao.health / (float)ao.maxHealth;
			healthProgressFill.fillAmount = Mathf.MoveTowards(healthProgressFill.fillAmount, healthFill.fillAmount, Time.deltaTime);

			healthText.text = ao.health + "/" + ao.maxHealth;

			armorIcon.enabled = ao.armor > 0;
			armorText.enabled = ao.armor > 0;
			armorText.text = ao.armor.ToString();

			buffIcon.enabled = ao.buff.duration > 0;
			stateIcon.enabled = ao.state != null;

			playerIcon.enabled = isPlayer;

			switch(ao.enemyType) {
				case EnemyType.Normal:
					//playerIcon.enabled = false;
					break;
				case EnemyType.Support:
					//playerIcon.enabled = true;
					//playerIcon.sprite = null;
					break;
				case EnemyType.Artillery:
					break;
				case EnemyType.Heavy:
					break;
				case EnemyType.Assualt:
					break;
				case EnemyType.Boss:
					break;
				default:
					break;
			}

		}

	}
}
