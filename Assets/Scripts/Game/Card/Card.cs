using System;
using System.Collections.Generic;
using System.IO;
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
		public static Dictionary<CardsName, CardTextInfo> textInfos;

		public static void Initialize() {
			textInfos = new Dictionary<CardsName, CardTextInfo>();
			List<string> ss = File.ReadAllLines(MultiLanguageSystem.PATH_CARD).ToList();
			ss.RemoveAll((s) => s.Length == 0);

			for(int i = 0; i < int.MaxValue; i++) {
				CardsName name = (CardsName)i;
				if(int.TryParse(name.ToString(), out int result)) {
					break;
				}
				//find line 
				List<string> lines = ss.FindAll((s) => s.StartsWith("CARD_" + name.ToString()));
				textInfos.Add(name, new CardTextInfo(lines));
			}
		}

		public CardsName cardName;
		public CardType cardType;
		public TargetType targetType;
		public Sprite image;
		public Color? defaultColor;

		public CardTextInfo GetTextInfo() => textInfos[cardName];

		public string GetName() {
			switch(MultiLanguageSystem.CurrentLanguage) {
				case LanguageType.English:
					return GetTextInfo().Name_EN;
				case LanguageType.Chinese:
					return GetTextInfo().Name_CN;
				default:
					throw new Exception("Language Error");
			}
		}
		public string GetDescription() {
			switch(MultiLanguageSystem.CurrentLanguage) {
				case LanguageType.English:
					return upgraded ? GetTextInfo().Description_EN_Upgraded : GetTextInfo().Description_EN;
				case LanguageType.Chinese:
					return upgraded ? GetTextInfo().Description_CN_Upgraded : GetTextInfo().Description_CN;
				default:
					throw new Exception("Language Error");
			}
		}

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
		public List<string> Source { get; private set; }
		public string Name_EN { get; private set; }
		public string Name_CN { get; private set; }
		public string Description_EN { get; private set; }
		public string Description_CN { get; private set; }
		public string Description_EN_Upgraded { get; private set; }
		public string Description_CN_Upgraded { get; private set; }

		public CardTextInfo(List<string> source) {
			this.Source = source;
			//Debug.Log(source.Count);

			foreach(string line in source) {
				int firstBlock = line.IndexOf('|');
				int secondBlock = line.IndexOf('|', firstBlock + 1);
				string sub_lan = line.Substring(firstBlock + 1, secondBlock - firstBlock - 1).Trim();

				int leftBracket = line.IndexOf('{', secondBlock);
				int rightBracket = line.IndexOf('}', leftBracket + 1);
				string title = line.Substring(leftBracket + 1, rightBracket - leftBracket - 1).Trim();
				//Debug.Log(title);

				string content;
				int caret = line.IndexOf('^');//-1?
				if(caret != -1) {
					content = line.Substring(rightBracket + 1, caret - rightBracket - 1).Trim();
				} else {
					content = line.Substring(rightBracket, line.Length - rightBracket).Trim();
				}
				content = content.Replace("@", "\n");
				//Debug.Log(content);

				string content_upgraded = "";
				if(caret != -1) {
					string[] afterCaret = line.Substring(caret + 1, line.Length - caret - 1).Split(',');
					for(int i = 0; i < afterCaret.Length; i++) {
						string s = afterCaret[0].Trim('[', ']');
						content_upgraded = content.Replace(FindBrackets(content, i), s);
					}
				}
				//Debug.Log(content_upgraded);


				content = content.Replace("[", "");
				content = content.Replace("]", "");

				if(sub_lan == "CN") {
					Name_CN = title;
					Description_CN = content;
					Description_CN_Upgraded = content_upgraded;
				} else if(sub_lan == "EN") {
					Name_EN = title;
					Description_EN = content;
					Description_EN_Upgraded = content_upgraded;
				} else {
					throw new Exception();
				}
			}

		}

		private string FindBrackets(string source, int countIndex) {
			//Debug.Log("Start Searching : " + source);
			int count = 0;
			int startIndex = -1;
			int endIndex = -1;
			for(int i = 0; i < source.Length; i++) {
				char c = source[i];
				if(c == '[') {
					if(countIndex == count) {
						startIndex = i;
					}
					count++;
				} else if(c == ']' && startIndex != -1) {
					endIndex = i;
				}
			}
			if(count > countIndex + 1) {
				throw new Exception(count + " : " + countIndex);
			}
			return source.Substring(startIndex, endIndex - startIndex + 1);
		}

		private void Replace(ref string source, string oldStr, string newStr, int startIndex) {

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
