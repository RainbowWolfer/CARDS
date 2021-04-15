using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.UserInterface {
	public class LiftingUI: MonoBehaviour {
		public static LiftingUI Instance;
		public UI ui;

		public GameObject prefab;

		private void Awake() {
			Instance = this;
		}

		public static SingleLift NewLift(Vector2 pos, Sprite img, int number) {
			var sl = Instantiate(Instance.prefab, Instance.transform).GetComponent<SingleLift>();
			sl.liftingUI = Instance;
			sl.Initialize(img, number);
			sl.StartAnimation(pos);
			return sl;
		}
		public static SingleLift NewLift(ActiveObject ao, Sprite img, int number) {
			return NewLift(UI.GetScreenPosition(ao.transform.position).Item2, img, number);
		}
		public static List<SingleLift> NewLifts(List<ActiveObject> aos, Sprite img, int number) {
			var sls = new List<SingleLift>();
			aos.ForEach((ao) => sls.Add(NewLift(ao, img, number)));
			return sls;
		}
	}
}
