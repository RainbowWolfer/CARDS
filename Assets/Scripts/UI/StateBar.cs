using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.UserInterface {
	public abstract class StateBar: MonoBehaviour {
		public PlateUI plateUI;
		public ActiveObject ao;
		public CanvasGroup canvasGroup;
		public bool isInScreen;
		public bool hideWhenObjInfo = true;
		public virtual void Initialize(ActiveObject ao) {
			this.ao = ao;
		}
		protected virtual void Update() {
			if(ao == null) {
				return;
			}
			canvasGroup.alpha = (UI.Instance.plateInfo.current == ao || UI.Instance.objInfo.current == ao) && hideWhenObjInfo ? 0f : 1f;

			var v = UI.GetScreenPosition(ao.transform.position);
			Vector3 desirePos = v.Item2;
			isInScreen = v.Item1;
			transform.localPosition = desirePos + ao.flowIconOffset;

		}
	}
}
