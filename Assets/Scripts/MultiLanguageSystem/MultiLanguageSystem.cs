using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public delegate void OnLanguageChangedEventHandler(LanguageType languageType);
	public static class MultiLanguageSystem {
		public static event OnLanguageChangedEventHandler OnLanguageChanged;

		private static LanguageType type;
		public static LanguageType Language {
			get => type;
			set {
				type = value;
				OnLanguageChanged?.Invoke(value);
				ApplyChangeInAllInstanes();
			}
		}

		private static List<LocalizationLines> localizationLines;
		public static readonly string PATH = Application.dataPath + "/Localization/LocalizationFile.txt";

		public static List<MultiLanguageInstance> instances;

		public static void Register(MultiLanguageInstance instance) {
			if(instances == null) {
				instances = new List<MultiLanguageInstance>();
				ReadFile();
				Debug.Log("Initialize");
			}
			instances.Add(instance);
		}

		private static void ApplyChangeInAllInstanes() {
			foreach(MultiLanguageInstance item in instances) {
				item.textBlock.text = item.GetCurrentLanguageText();
			}
		}
		public static void ReadFile() {
			localizationLines = new List<LocalizationLines>();
			List<string> ss = File.ReadAllLines(PATH).ToList();
			ss.RemoveAll((s) => s.Length == 0);
			string lastID = "";
			List<string> lines = null;
			for(int i = 0; i < ss.Count; i++) {
				//Debug.Log("reading line of : " + ss[i]);
				string[] part = ss[i].Split('|');
				if(lastID != part[0]) {
					//Debug.Log("no the same");
					lastID = part[0];
					if(lines != null) {
						//Debug.Log("add new of " + lines[0]);
						localizationLines.Add(new LocalizationLines(lines));
					}
					//new
					lines = new List<string> { ss[i] };
				} else {
					//Debug.Log("same");
					//same
					lines.Add(ss[i]);
				}
				//if it is last one
				if(i == ss.Count - 1) {
					localizationLines.Add(new LocalizationLines(lines));
				}
			}
			//foreach(var item in localizationLines) {
			//	Debug.Log(item.ToString());
			//}
		}
		public static string FindString(string title, LanguageType language) {
			foreach(LocalizationLines item in localizationLines) {
				if(title == item.title) {
					switch(language) {
						case LanguageType.English:
							return item.en;
						case LanguageType.Chinese:
							return item.cn;
						default:
							throw new Exception("Language Error");
					}
				}
			}
			return null;
		}
		public static void WriteFile(string[] lines) {
			File.WriteAllLines(PATH, lines);
		}
		private class LocalizationLines {
			public readonly string[] line;
			public readonly string title;
			public readonly string cn;
			public readonly string en;
			public LocalizationLines(IEnumerable<string> lines) {
				this.line = lines.ToArray();
				foreach(string line in lines) {
					string[] part = line.Split('|');
					if(title == null) {
						title = part[0];
					} else {
						if(title != part[0]) {
							throw new Exception("Title Error");
						}
					}
					switch(part[1]) {
						case "CN":
							cn = part[2];
							break;
						case "EN":
							en = part[2];
							break;
						default:
							throw new Exception("Language Type Error");
					}
				}
			}
			public override string ToString() {
				return title + " :   EN- " + en + " + CN- " + cn;
			}
		}
	}
	public enum LanguageType {
		English, Chinese
	}
}
