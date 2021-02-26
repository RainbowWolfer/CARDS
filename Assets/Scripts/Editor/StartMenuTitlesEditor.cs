using CARDS.Scene;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace CARDS.Editors {
	[CustomEditor(typeof(Page), true)]
	public class StartMenuTitlesEditor: Editor {
		public override void OnInspectorGUI() {
			var p = target as Page;
			if(GUILayout.Button("Toggle To " + (p.show ? "Hide" : "Show"))) {
				p.show = !p.show;
				p.SetActive(p.show);
			}
			base.OnInspectorGUI();
		}
	}
}
