using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace CARDS {
	[Serializable]
	public class Buff {
		public BuffType type;
		public int duration;

		public Buff(BuffType type, int duration) {
			this.type = type;
			this.duration = duration;
		}
		public void Function(ActiveObject target) {
			if(duration <= 0) {
				return;
			}
			switch(type) {
				case BuffType.Immunity:

					return;
				case BuffType.ArmorPiercing:
					break;
				case BuffType.Blind:
					break;
				case BuffType.Fragile:
					break;
				case BuffType.OnFire:
					break;
				case BuffType.Mark:
					break;
				case BuffType.SmokeCovered:
					break;
				case BuffType.RadioIntercept:
					break;
				case BuffType.AllIn:
					break;
				case BuffType.Infected:
					target.TakeDamage(5, DamageType.Infected);
					break;
				default:
					throw new Exception(type.ToString());
			}
			duration--;
			Debug.Log(GetHashCode() + " : " + duration);
		}
		public static readonly BuffType[] ALLBUFFS = { BuffType.AllIn, BuffType.ArmorPiercing, BuffType.Blind, BuffType.Fragile, BuffType.Immunity, BuffType.Infected, BuffType.Mark, BuffType.OnFire, BuffType.RadioIntercept, BuffType.SmokeCovered };
	}
	public enum BuffType {
		Immunity = 0, ArmorPiercing = 1, Blind = 2, Fragile = 3, OnFire = 4, Mark = 5, SmokeCovered = 6, RadioIntercept = 7, AllIn = 8, Infected = 9
	}

}
