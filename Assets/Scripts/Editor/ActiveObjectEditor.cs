using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;

namespace CARDS.Editors {
	[CustomEditor(typeof(ActiveObject), true)]
	public class ActiveObjectEditor: Editor {
		public override void OnInspectorGUI() {
			var ao = target as ActiveObject;
			if(GUILayout.Button("Assign All Accecpt Buffs")){
				ao.buff.accectBuffs = Buff.ALLBUFFS;
			}

			base.OnInspectorGUI();
		}
	}
}
