using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;

namespace CARDS.Editors {
	public class LevelEditor: EditorWindow {
		[MenuItem("Level/LevelEditor")]
		public static void ShowWindow() {
			GetWindow<LevelEditor>("LevelEditor");
		}
		private uint height = 10;
		private uint width = 10;
		private uint scale = 100;
		private void OnGUI() {
			//Debug.Log(height + " :" + width + " : " + scale);
			for(int x = 0; x < width; x++) {
				for(int y = 0; y < height; y++) {
					EditorGUI.DropdownButton(new Rect(scale * x, scale * y, scale, scale), new GUIContent((x + y).ToString()), FocusType.Passive);
				}
			}
		}
		private void Update() {
			Repaint();
		}
	}
}
