using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;

namespace CARDS.Editors {
	//[CustomEditor(typeof(EmptyPlate))]
	public class SingleGridNodeEditor: Editor {
		public override void OnInspectorGUI() {
			base.OnInspectorGUI();
			//if((target as EmptyPlate).reference != null) {
				//GUILayout.Label((target as EmptyPlate).reference.nodeType.ToString());
			//}
		}
	}
}
