using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEditor;

namespace CARDS.Editors {
	public class AnimatorViewerEditor: EditorWindow {
		[MenuItem("Window/Editor/AnimatorViewerEditor")]
		public static void ShowWindow() {
			GetWindow<AnimatorViewerEditor>("AnimatorViewerEditor");
		}

		private Animator anim;

		private void OnGUI() {
			if(anim != null) {
				GUILayout.BeginScrollView(Vector2.zero);
				anim.runtimeAnimatorController.animationClips.ToList().ForEach((a) => {
					Label(a.name, a.length.ToString());
				});
				GUILayout.EndScrollView();
			} else {
				GUILayout.Label("Animtor is Null");
			}
		}
		private void Update() {
			Repaint();
			if(Selection.activeGameObject) {
				anim = Selection.activeGameObject.GetComponent<Animator>();
			} else {
				anim = null;
			}
		}
		private void Label(string title, string content) {
			GUILayout.BeginHorizontal();
			GUILayout.Label(title);
			GUILayout.Label(content);
			GUILayout.EndHorizontal();
		}
	}
}
