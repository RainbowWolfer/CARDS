using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CARDS {
	public static class CardsFunction {
		private static Coroutine coroutine;
		//public bool 
		public static List<ActiveObject> effectTargets;
		public static bool DoStuff(Card card, Vector2Int coord) {
			if(!CardsManager.Instance.CostAP(card.apCost)) {
				return false;
			}
			//CardGeneralFunction(card, coord);

			switch(card.cardName) {
				case CardsName.ArtilleryStrike:
					break;
				case CardsName.DirectFire:
					DirectFire(Game.GetActiveObject(coord));
					break;
				case CardsName.EmergencyDefence:
					break;
				case CardsName.FieldReport:
					break;
				case CardsName.InfiltrationAmplified:
					break;
				case CardsName.MedicalSupport:
					MedicalSupport(coord);
					break;
				case CardsName.MirrorShield:
					break;
				case CardsName.OffmapSmoke:
					OffmapSmoke(coord);
					break;
				case CardsName.PiercingShot:
					break;
				case CardsName.Predict:
					break;
				case CardsName.RadioIntercept:
					break;
				case CardsName.Restart:
					break;
				case CardsName.SelfMaintenance:
					break;
				case CardsName.ShieldUp:
					ShieldUp(Player.Instance.tank);
					break;
				case CardsName.ShootAndRun:
					break;
				case CardsName.SnapShot:
					break;
				case CardsName.TakeAim:
					break;
				case CardsName.TaticalReload:
					AddAP(card.ability);
					break;
				case CardsName.TerrorDrone:
					TerrorDrone(coord);
					break;
				default:
					break;
			}
			return true;
		}

		//public static void CardGeneralFunction(Card card, Vector2Int coord) {
		//	ActiveObject ao = Game.GetActiveObject(coord);
		//	if(ao != null) {
		//		ao.TakeDamage(card.damage);
		//		ao.AddArmor(card.armor);
		//		ao.ReplaceBuff(card.buff);
		//	}
		//}

		public static void BuffFilter(ref List<ActiveObject> aos, BuffType type) {
			aos = aos.Where((e) => e.accectBuffs.Contains(type)).ToList();
		}

		public static void DirectFire(ActiveObject enemy) {
			enemy.TakeDamage(10);
		}
		public static void OffmapSmoke(Vector2Int pos) {
			var v = Object.Instantiate(Game.Instance.prefab_OffmapSmokeGroup).GetComponent<OffmapSmokeEffect>();

			BuffFilter(ref effectTargets, BuffType.SmokeCovered);

			v.Initialize(pos, effectTargets);
		}
		public static void MedicalSupport(Vector2Int pos) {
			var v = Object.Instantiate(Game.Instance.prefab_MedicalSupportGroup).GetComponent<MedicalSupportEffect>();

			BuffFilter(ref effectTargets, BuffType.SmokeCovered);

			v.Initialize(pos, effectTargets);
		}
		public static void TerrorDrone(Vector2Int pos) {
			var v = Object.Instantiate(Game.Instance.prefab_TerrorDroneGroup).GetComponent<TerrorDroneEffect>();

			BuffFilter(ref effectTargets, BuffType.Infected);

			//effectTargets = effectTargets.Where((e) => e.accectBuffs.Contains(BuffType.Infected)).ToList();

			foreach(ActiveObject ao in effectTargets) {
				ao.AddBuff(new Buff(BuffType.Infected, 2));
			}

			v.Initialize(pos - Grid.Offset<Vector2Int>(), effectTargets);
		}
		public static void ShieldUp(ActiveObject ao) {
			ao.AddArmor(6);
		}
		public static void AddAP(int amount) {
			CardsManager.Instance.AddAP(amount);
		}

		public static void TargetEnemy(Card card, ActiveObject enemy) {

		}
		public static void TargetSelf(Card card) {
			Tank self = Player.Instance.tank;
		}

	}
}
