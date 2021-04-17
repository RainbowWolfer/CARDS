using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEditorInternal;
using System.IO;

namespace CARDS.Editors {
	public class MutilLanaguageWindowEditor: EditorWindow {
		[MenuItem("Window/Editor/MutilLanaguageWindowEditor")]
		public static void ShowWindow() {
			GetWindow<MutilLanaguageWindowEditor>("MutilLanaguageWindowEditor");
		}

		private Vector2 pos;
		private int index;
		private readonly string[] options = new string[] { "EN", "CN" };

		private List<string> ss;
		private void OnGUI() {
			GUILayout.Label(Selection.activeObject == null ? "NULL" : Selection.activeObject.name);
			if(GUILayout.Button("File Test")) {
				//MultiLanguageSystem.ReadFile();
			}
			if(GUILayout.Button("Give every textmeshpro component a multilanguageinstance")) {
				foreach(var item in FindObjectsOfType<TextMeshProUGUI>()) {
					Debug.Log(Game.GetObjecHierarchy(item.transform));
					MultiLanguageInstance instance;
					if(item.GetComponent<MultiLanguageInstance>() == null) {
						instance = item.gameObject.AddComponent<MultiLanguageInstance>();
						instance.textBlock = item.GetComponent<TextMeshProUGUI>();
					} else {
						instance = item.GetComponent<MultiLanguageInstance>();
						instance.textBlock = item.GetComponent<TextMeshProUGUI>();
					}
					if(!PrefabUtility.IsPartOfAnyPrefab(instance.gameObject)) {
						for(int i = 0; i < 5; i++) {
							ComponentUtility.MoveComponentUp(instance);
						}
					}
				}
			}

			GUILayout.Space(20);
			pos = GUILayout.BeginScrollView(pos);
			if(GUILayout.Button("Reset")) {
				ss = null;
			}
			if(GUILayout.Button("Read")) {
				ss = File.ReadAllLines(Application.dataPath + "/Localization/LocalizationFile.txt").ToList();
				ss.RemoveAll((s) => s.Length == 0);
				foreach(var item in ss) {
					Debug.LogWarning(item);
				}
			}
			if(ss != null) {
				string lastID = "";
				for(int i = 0; i < ss.Count; i++) {
					GUILayout.BeginHorizontal();
					string[] part = ss[i].Split('|');
					if(lastID != part[0]) {
						lastID = part[0];
						part[0] = GUILayout.TextField(part[0], GUILayout.Width(200));
					} else {
						GUILayout.Label("", GUILayout.Width(120 - 3));
						if(GUILayout.Button("Rename", GUILayout.Width(80 - 2))) {
							part[0] += "_NEW";
						}
					}
					switch(part[1]) {
						case "EN":
							index = 0;
							break;
						case "CN":
							index = 1;
							break;
						default:
							throw new Exception("");
					}
					index = EditorGUILayout.Popup(index, options, GUILayout.Width(50));
					switch(index) {
						case 0:
							part[1] = "EN";
							break;
						case 1:
							part[1] = "CN";
							break;
						default:
							throw new Exception();
					}

					part[2] = GUILayout.TextField(part[2]);
					GUILayout.EndHorizontal();
					ss[i] = part[0] + '|' + part[1] + '|' + part[2];
				}
				GUILayout.BeginHorizontal();
				if(GUILayout.Button("Add Same")) {
					ss.Add(ss[ss.Count - 1].Split('|')[0] + "|EN|Hello World");
				}
				if(GUILayout.Button("Add New")) {
					ss.Add(ss[ss.Count - 1].Split('|')[0] + "_NEW|EN|Hello World");
				}
				if(GUILayout.Button("Remove Last")) {
					ss.RemoveAt(ss.Count - 1);
				}
				GUILayout.EndHorizontal();
				if(GUILayout.Button("Confirm")) {
					List<string> tmp = ss.ToList();
					//check depulicate language

					string lastTitle = tmp[0].Split('|')[0];
					for(int i = 0; i < tmp.Count; i++) {
						string title = tmp[i].Split('|')[0];
						if(lastTitle != title) {
							lastTitle = title;
							tmp.Insert(i++, "");
						}
					}
					File.WriteAllLines(MultiLanguageSystem.PATH, tmp);
				}
			}
			GUILayout.EndScrollView();
		}

		private void Update() {
			Repaint();
		}
	}
}
