using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public /*abstract*/ class Plate: MonoBehaviour {
		public Node reference;

		//public Material normal;
		//public Material green;
		//public Material red;
		//public MeshRenderer[] meshRenderers;

		public int id => reference.ID;

		#region Attribute
		public int occupiedX = 1;
		public int occupiedY = 1;
		public int height = 1;
		#endregion



		//public void SelectMaterial(Material mat) {
		//	foreach(MeshRenderer item in meshRenderers) {
		//		item.material = mat;
		//	}
		//}
	}
}
