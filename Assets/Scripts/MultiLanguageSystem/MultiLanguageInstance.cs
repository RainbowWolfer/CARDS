using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

namespace CARDS {
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class MultiLanguageInstance: MonoBehaviour {
		public TextMeshProUGUI textBlock;

		private void Awake() {
			MultiLanguageSystem.Register(this);
		}

		[TextArea(2, 10)]
		public string str_en;
		[TextArea(2, 10)]
		public string str_cn;

		public string GetCurrentLanguageText() {
			switch(MultiLanguageSystem.CurrentLanguage) {
				case LanguageType.English:
					return str_en;
				case LanguageType.Chinese:
					return str_cn;
				default:
					throw new Exception("Language Error");
			}
		}

	}
}
