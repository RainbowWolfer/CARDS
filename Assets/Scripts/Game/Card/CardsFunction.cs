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
		public static List<ActiveObject> effectTargets;
		public static bool DoStuff(Card card, Vector2Int coord) {
			if(!CardsManager.Instance.CostAP(card.apCost)) {
				return false;
			}
			CardGeneralFunction(card, coord);
			Debug.Log(card.name);
			switch(card.name) {
				case "DirectFire":
					break;
				default:
					break;
			}
			switch(card.id) {
				case 1:
					//DirectFire(Game.GetActiveObject(coord));
					break;
				case 2:
					TerrorDrone(coord);
					break;
				case 3:
					//ShieldUp(Player.Instance.tank);
					break;
				case 4:
					AddAP(card.ability);
					break;
				default:
					break;
			}
			return true;
		}

		public static void CardGeneralFunction(Card card, Vector2Int coord) {
			ActiveObject ao = Game.GetActiveObject(coord);
			if(ao != null) {
				ao.TakeDamage(card.damage);
				ao.AddArmor(card.armor);
				ao.ReplaceBuff(card.buff);
			}
		}

		public static void DirectFire(ActiveObject enemy) {
			enemy.TakeDamage(10);
		}
		public static void TerrorDrone(Vector2Int pos) {
			var v = Object.Instantiate(Game.Instance.prefab_TerrorDroneGroup).GetComponent<TerrorDroneEffect>();

			effectTargets = effectTargets.Where((e) => e.buff.accectBuffs.Contains(BuffType.Infected)).ToList();

			v.Initialize(pos - Grid.Offset<Vector2Int>(), effectTargets);

			Grid.IsWithinBorder(pos);
			foreach(ActiveObject ao in effectTargets) {
				//bool b = ao.buff.accectBuffs.Contains(BuffType.Infected);
				ao.ReplaceBuff(new Buff(BuffType.Infected, 2));
			}
		}
		public static void ShieldUp(ActiveObject ao) {
			ao.armor += 6;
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
