using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace CARDS.UserInterface {
	public class SpritesManager: MonoBehaviour {
		public static SpritesManager Instance;

		private void Awake() {
			Instance = this;
		}

		public Sprite fuel;
		public Sprite damage;
		public Sprite shield;
		public Sprite health;


	}
}
