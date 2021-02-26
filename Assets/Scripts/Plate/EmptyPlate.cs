using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	[Obsolete("", true)]
	public class EmptyPlate: Plate {

		[Space]
		public bool isDragHover;

		private void Update() {
			GetComponent<MeshRenderer>().material.SetColor("_BaseColor", isDragHover ? new Color(0.37f, 0.85f, 0.89f) : reference.color);
		}
	}
}
