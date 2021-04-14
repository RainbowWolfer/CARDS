using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.UserInterface {
	public class LiftingUI: MonoBehaviour {
		public UI ui;

		public GameObject prefab;

		public void NewLift(Vector2 pos, Sprite img, int number) {
			var sl = Instantiate(prefab, this.transform).GetComponent<SingleLift>();
			sl.Initialize(img, number);
			sl.StartAnimation(pos, 1);

		}

	}
}
