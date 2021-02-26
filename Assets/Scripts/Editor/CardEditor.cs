using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;

namespace CARDS.Editors {
	[CustomEditor(typeof(Card))]
	public class CardEditor: Editor {
		public override void OnInspectorGUI() {
			base.OnInspectorGUI();

		}
	}
}
