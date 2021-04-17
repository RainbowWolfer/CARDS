using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using System.IO;

namespace CARDS {
	public class CardsTypeEditor: EditorWindow {
		[MenuItem("Window/Editor/CardsTypeEditor")]
		public static void ShowWindow() {
			GetWindow<CardsTypeEditor>("CardsTypeEditor");
		}

		private void OnGUI() {
			//if(GUILayout.Button("Test")) {
			//	Debug.Log(Card.RefillSpace("HelloWorldInThisCSharp"));
			//}
			if(GUILayout.Button("Copy All Cards Name Enum To Clipboard")) {
				List<string> ss = new List<string>();
				DirectoryInfo dir = new DirectoryInfo(Application.dataPath + "/Cards");
				FileInfo[] info = dir.GetFiles("*.asset");

				foreach(FileInfo f in info) {
					ss.Add(Trim(f.Name));
				}
				string result = "";
				foreach(string i in ss) {
					result += i + ",";
				}
				GUIUtility.systemCopyBuffer = result;
				Debug.Log(result);
			}
			return;
			//if(GUILayout.Button("Assign All Cards Name")) {
			//	DirectoryInfo dir = new DirectoryInfo(Application.dataPath + "/Cards");
			//	FileInfo[] info = dir.GetFiles("*.asset");

			//	foreach(FileInfo file in info) {
			//		StreamReader reader = new StreamReader(file.FullName);
			//		string content = reader.ReadToEnd();
			//		reader.Close();
			//		Debug.Log("Doing File " + file.Name);
			//		ReplaceNumber(ref content, Convert(GetName(content)));

			//		File.WriteAllText(file.FullName, content);
			//	}
			//	Debug.Log("Done");
			//}
		}
		private void ReplaceNumber(ref string content, CardsName target) {
			GetNumberIndexs(content, out int start, out int end);
			content = content.Replace(content.Substring(start, end - start), "_cardName " + ((int)target).ToString());
		}
		private CardsName Convert(string name) {
			return (CardsName)Enum.Parse(typeof(CardsName), name.Replace(" ", string.Empty));
		}
		private string GetName(string content) {
			string targetStr = "";
			int skipIndex = content.IndexOf("_cardName: ") + 11;
			int index = content.IndexOf("cardName: ", skipIndex) + 10;
			for(int i = 0; i < 50; i++) {
				if(content[index + i] == '\n') {
					targetStr = content.Substring(index, i);
					break;
				}
			}
			return targetStr;
		}
		private void GetNumberIndexs(string content, out int start, out int end) {
			int index = content.IndexOf("_cardName") + 11;
			for(int i = 0; i < 5; i++) {
				if(content[index + i] == '\n') {
					start = index - 11;
					end = index + i;
					return;
				}
			}
			throw new Exception("Start Or End Not Found");
		}
		private int GetNumber(string content) {
			int targetInt = -1;
			int index = content.IndexOf("_cardName") + 11;
			for(int i = 0; i < 5; i++) {
				if(content[index + i] == '\n') {
					targetInt = int.Parse(content.Substring(index, i));
					break;
				}
			}
			return targetInt;
		}
		//private void DeleteDuplicate(List<string> ss) {
		//	for(int i = 0; i < ss.Count; i++) {
		//		for(int j = 0; j < ss.Count; j++) {
		//			if(string.Equals(ss[i], ss[j])) {
		//				ss.RemoveAt(j);
		//			}
		//		}
		//	}
		//}
		//private void Replace(ref string source, string oldV, string newV) {
		//	for(int i = 0; i < source.Length - oldV.Length; i++) {
		//		for(int j = 0; j < oldV.Length; j++) {
		//			//find startindex & endindex
		//			string sub = source.Substring(i, i + oldV.Length);
		//			if(sub.Equals(oldV)) {
		//				int l = 0;
		//				for(int k = i; k < i + oldV.Length; k++) {
		//					//source[k] = newV[l++];
		//				}
		//				return;
		//			}
		//		}
		//	}
		//}
		private string Trim(string s) {
			for(int i = 0; i < s.Length; i++) {
				if(s[i].Equals('.')) {
					return s.Substring(0, i);
				}
			}
			return s;
		}
		private void Update() {
			Repaint();
		}
	}
}
