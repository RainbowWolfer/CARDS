using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CARDS {
	public enum ActionType {
		Wait = 0, Patrol = 1, Escape = 2, Attack = 3, Armor = 4,
	}
	public static class ActionTypeClass {
		public static string GetActionDescription(ActionType type) {
			switch(type) {
				case ActionType.Wait:
					return "Do Nothing Within This Round";
				case ActionType.Patrol:
					return "Move when No Enemies Around.\nAttack When enemies Spotted.";
				case ActionType.Escape:
					return "Run Away From Player As Far As Possible";
				case ActionType.Attack:
					return "Chase Player Until Within Fire Range And Then Proceed Attack";
				case ActionType.Armor:
					return "Armor Up Self";
				default:
					throw new Exception();
			}
		}
	}
}
