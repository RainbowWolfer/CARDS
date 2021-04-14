using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;

namespace CARDS.Editors {
	[CustomEditor(typeof(SceneSettingContoller), true)]
	public class SceneSettingContollerEditor: Editor {
		public bool isLocked;
		public override void OnInspectorGUI() {
			var ssc = target as SceneSettingContoller;
			GUILayout.Label("Current is " + (ssc.current == null ? "Null" : "Not Null"));
			if(GUILayout.Button("Now is " + (!isLocked ? "Locked" : "Unlocked"))) {
				isLocked = !isLocked;
			}
			GUILayout.BeginHorizontal();
			if(isLocked && GUILayout.Button("Set Current To \"S_Menu\"")) {
				ssc.Set(ssc.s_Menu);
			}
			if(GUILayout.Button("View Menu")) {
				ssc.SetMenuCurrent();
				ssc.InstantUpdate();
			}
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			if(isLocked && GUILayout.Button("Set Current To \"S_InGame\"")) {
				ssc.Set(ssc.s_InGame);
			}

			if(GUILayout.Button("View InGame")) {
				ssc.SetInGameCurrent();
				ssc.InstantUpdate();
			}
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			if(isLocked && GUILayout.Button("Set Current To \"S_Editor\"")) {
				ssc.Set(ssc.s_Editor);
			}
			if(GUILayout.Button("View Editor")) {
				ssc.SetEditorCurrent();
				ssc.InstantUpdate();
			}
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			if(isLocked && GUILayout.Button("Set Current To \"S_InGameMenu\"")) {
				ssc.Set(ssc.s_InGameMenu);
			}
			if(GUILayout.Button("View InGameMenu")) {
				ssc.SetInGameMenuCurrent();
				ssc.InstantUpdate();
			}
			GUILayout.EndHorizontal();

			base.OnInspectorGUI();
		}
	}
}