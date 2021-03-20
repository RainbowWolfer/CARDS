using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.UserInterface.InGameHint {
	public abstract class SubSection: MonoBehaviour {
		public InGameHintSection parent;
		public RectTransform rectTransform => transform as RectTransform;
		public bool isActive;
		public virtual void Enable() {
			isActive = true;
			this.gameObject.SetActive(true);
		}
		public virtual void Disable() {
			isActive = false;
			//this.gameObject.SetActive(false);
		}
	}
}
