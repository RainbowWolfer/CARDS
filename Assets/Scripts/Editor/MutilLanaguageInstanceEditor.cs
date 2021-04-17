using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

namespace CARDS.Editors {
	[CustomEditor(typeof(MultiLanguageInstance))]
	public class MutilLanaguageInstanceEditor: Editor {
		public override void OnInspectorGUI() {
			
			base.OnInspectorGUI();
		}
	}
}
