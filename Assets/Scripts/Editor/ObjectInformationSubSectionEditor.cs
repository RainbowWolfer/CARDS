using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using CARDS.UserInterface;

namespace CARDS.Editors {
	[CustomEditor(typeof(ObjectInfoSubSection))]
	public class ObjectInformationSubSectionEditor: Editor {
		public override void OnInspectorGUI() {
			var t = target as ObjectInfoSubSection;
			if(GUILayout.Button("Set To Origin")) {
				t.rectTransform.anchoredPosition = new Vector2(t.rectTransform.anchoredPosition.x, t.originalAP);
				t.rectTransform.sizeDelta = new Vector2(t.rectTransform.sizeDelta.x, t.originalSize);
			}
			if(GUILayout.Button("Set to Expand")) {
				t.rectTransform.anchoredPosition = new Vector2(t.rectTransform.anchoredPosition.x, t.targetAP);
				t.rectTransform.sizeDelta = new Vector2(t.rectTransform.sizeDelta.x, t.targetSize);
			}
			if(GUILayout.Button("Set to Shrink1")) {
				t.rectTransform.anchoredPosition = new Vector2(t.rectTransform.anchoredPosition.x, t.shrinkAP1);
				t.rectTransform.sizeDelta = new Vector2(t.rectTransform.sizeDelta.x, t.shrinkSize1);
			}
			if(t.currentIndex == 2 || t.currentIndex == 3) {
				if(GUILayout.Button("Set to Shrink2")) {
					t.rectTransform.anchoredPosition = new Vector2(t.rectTransform.anchoredPosition.x, t.shrinkAP2);
					t.rectTransform.sizeDelta = new Vector2(t.rectTransform.sizeDelta.x, t.shrinkSize2);
				}
			}
			base.OnInspectorGUI();
		}
	}
}
