using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	[CreateAssetMenu(fileName = "Card Name", menuName = "Cards/New Card Properties")]
	public class Card: ScriptableObject {
		public uint id;
		public string cardName;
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

		public Buff buff;
		public State state;
		//public int 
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
