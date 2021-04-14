using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.UserInterface {
	public class DescriptionInformation: MonoBehaviour {
		public ActiveObject current;

		public int index;//1234

		public GameObject canvasParent;
		public bool hasMouseOn;

		private void Awake() {
			canvasParent.SetActive(false);
		}
	}
}
