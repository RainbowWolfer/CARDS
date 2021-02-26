using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace CARDS.Editors {
	public class WorldTransformWindow: EditorWindow {
		[MenuItem("Window/Editor/WorldTransformWindow")]
		public static void ShowWindow() {
			GetWindow<WorldTransformWindow>("WorldTransformWindow");
		}
		private void OnGUI() {
			if(Selection.activeGameObject == null) {
				return;
			}
			Transform t = Selection.activeGameObject.transform;
			GUILayout.Label("World Position : " + t.position);
			GUILayout.Label("World Rotation : " + t.eulerAngles);
		}
		private void Update() {
			this.minSize = new Vector2(0, 30);
			Repaint();
		}
	}
}
