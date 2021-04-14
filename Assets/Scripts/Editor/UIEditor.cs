using CARDS.UserInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace CARDS {
	[CustomEditor(typeof(UI), true)]
	public class UIEditor: Editor {
		public override void OnInspectorGUI() {
			var ui = target as UI;
			Transform[] ts = { ui.levelEditorRT, ui.inGameHintRT, ui.levelEditorRT };

			if(GUILayout.Button("Switch Section")) {

			}

			base.OnInspectorGUI();
		}
	}
}
