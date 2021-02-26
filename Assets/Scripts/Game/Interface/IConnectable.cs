using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public interface IConnectable {
		Vector2Int coord { get; set; }
		GameObject GetX();
		GameObject GetY();
		GameObject GetDX();
		GameObject GetDY();

		void SetX(bool b);
		void SetY(bool b);
		void SetDX(bool b);
		void SetDY(bool b);



	}
}
