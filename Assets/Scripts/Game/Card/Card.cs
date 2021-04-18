using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public enum CardsName {
		ArtilleryStrike, DirectFire, EmergencyDefence, FieldReport, InfiltrationAmplified, MedicalSupport, MirrorShield, OffmapSmoke, PiercingShot, Predict, RadioIntercept, Restart, SelfMaintenance, ShieldUp, ShootAndRun, SnapShot, TakeAim, TaticalReload, TerrorDrone,
	}

	[CreateAssetMenu(fileName = "Card Name", menuName = "Cards/New Card Properties")]
	public class Card: ScriptableObject {
		//public static 
		public CardsName cardName;
		public CardType cardType;
		public TargetType targetType;
		public Sprite image;
		public Color? defaultColor;

		[TextArea(4, 10)]
		public string description;

		//[TextArea(4, 10)]
		//public string description;

		public Sprite icon;//30x30
		public int iconNumber;
		public int apCost;

		[Space(10)]
		public bool upgradable;
		[Header("Normal")]
		public int damage;
		public int armor;
		public int ability;
		public int effectRange;
		[Header("Upgraded")]
		[Space(10)]
		public int damage_u;
		public int armor_u;
		public int ability_u;
		public int effectRange_u;

		[Space(10)]
		public int showNumber;
		public bool showEffectRange;
		public bool sightBlock;

		[Header("Instance Properties")]
		[Space(10)]
		public bool upgraded;

		public int GetDamage() => upgraded ? damage_u : damage;
		public int GetArmor() => upgraded ? armor_u : armor;
		public int GetAbility() => upgraded ? ability_u : ability;
		public int GetEffectRange() => upgraded ? effectRange_u : effectRange;

		public static string RefillSpace(string str) {
			for(int i = 1; i < str.Length; i++) {
				if(str[i] < 'a') {
					str = str.Insert(i++, " ");
				}
			}
			return str;
		}
	}
	public enum CardType {
		Ability, Range, Close
	}
	[Serializable]
	public struct TargetType {
		public bool self;
		public bool enemy;
		public bool block;
		public bool empty;

		public TargetType(bool self, bool enemy, bool block, bool empty) {
			this.self = self;
			this.enemy = enemy;
			this.block = block;
			this.empty = empty;
		}
	}

	public class CardTextInfo {
		public string Source { get; private set; }
		public string Name { get; private set; }
		public string Description { get; private set; }
		public CardTextInfo(string source) {
			this.Source = source;
		}

	}
	//[Serializable]
	//public struct NumberType {
	//	public bool show;
	//	public int number;

	//	public static implicit operator int(NumberType t) => t.number;
	//	public static explicit operator NumberType(int i) => new NumberType() { number = i };
	//}
}
