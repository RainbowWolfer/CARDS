using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Utility {
	public static class Helper {
		public static bool IsInIntRange(this RangeInt i, int number) {
			return i.start <= number && number <= i.end;
		}
	}
}
