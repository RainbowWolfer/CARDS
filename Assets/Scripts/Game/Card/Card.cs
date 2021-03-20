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
		//public uint id;
		public CardsName cardName;
		//public string cardName;
		public CardType cardType;
		public TargetType targetType;
		public Sprite image;
		public Color? defaultColor;
		[TextArea()]
		public string description;

		public Sprite icon;//30x30
		public int iconNumber;
		public int apCost;

		public NumberType[] GetAllTypes() => new NumberType[] { damage, armor, ability };

		public NumberType GetNumber() => GetAllTypes().ToList().Find((t) => t.show);

		public NumberType damage;
		public NumberType armor;
		public NumberType ability;

		public bool showEffectRange;
		public int effectRange;
		public bool sightBlock;

		//public Buff buff;
		//public State state;
		//public int 

		#region Instance Properties
		public bool upgraded;
		#endregion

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
	[Serializable]
	public struct NumberType {
		public bool show;
		public int number;

		public static implicit operator int(NumberType t) => t.number;
		public static explicit operator NumberType(int i) => new NumberType() { number = i };
	}
}
