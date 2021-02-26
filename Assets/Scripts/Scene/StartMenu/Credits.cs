using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public class Credits: Page {
		public CollideHitObject title;
		public CollideHitObject r1;
		public CollideHitObject r2;
		public CollideHitObject r3;
		public CollideHitObject r4;
		public CollideHitObject r5;
		public CollideHitObject r6;

		protected override void Awake() {
			base.Awake();
			hasBackButton = true;
		}
		public override T[] GetList<T>() {
			if(typeof(Transform) == typeof(T)) {
				return new Transform[] { title.transform, r1.transform, r2.transform, r3.transform, r4.transform, r5.transform, r6.transform } as T[];
			} else if(typeof(CollideHitObject) == typeof(T)) {
				return new CollideHitObject[] { title, r1, r2, r3, r4, r5, r6 } as T[];
			} else {
				throw new Exception("Type T not found");
			}
		}

	}
}
