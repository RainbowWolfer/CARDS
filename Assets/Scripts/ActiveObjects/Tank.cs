using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class Tank: ActiveObject {
		public Transform mainBody;
		public Transform turret;
		public Transform weaponBarrel;

		public float turretYAngle;

		protected override void Awake() {
			base.Awake();
			flowIconOffset = new Vector3(0, 60f, 0);
		}
		protected override void Update() {
			base.Update();
			Rotate();
			turret.transform.eulerAngles = new Vector3(0, Mathf.LerpAngle(turret.transform.eulerAngles.y, turretYAngle, Time.deltaTime * 10), 0);
		}
		public void TurretLookAt(float yAngle) {
			//Debug.Log(yAngle);
			//CardsManager.cal
			turretYAngle = yAngle;
			//turret.transform.localEulerAngles = new Vector3(0, yAngle, 0);
		}
		public bool FinishTurretTurning() {
			return Mathf.Abs(turret.transform.eulerAngles.y - turretYAngle) < 1;
		}
		public float speed;
		private void Rotate() {
			mainBody.transform.localRotation = Quaternion.Euler(0, Mathf.MoveTowardsAngle(mainBody.transform.localEulerAngles.y, GetDirectionAngle(direction), Time.deltaTime * speed), 0);

		}
		public static Direction CalculateDirection(Vector2Int from, Vector2Int to) {
			Vector2Int v = to - from;
			if(v == new Vector2Int(1, 0)) {
				return Direction.X;
			} else if(v == new Vector2Int(1, 1)) {
				return Direction.XY;
			} else if(v == new Vector2Int(1, -1)) {
				return Direction.XDY;
			} else if(v == new Vector2Int(0, 1)) {
				return Direction.Y;
			} else if(v == new Vector2Int(0, -1)) {
				return Direction.DY;
			} else if(v == new Vector2Int(-1, -1)) {
				return Direction.DXDY;
			} else if(v == new Vector2Int(-1, 0)) {
				return Direction.DX;
			} else if(v == new Vector2Int(-1, 1)) {
				return Direction.YDX;
			} else {
				throw new Exception(v + " : | Wrong Direction");
			}
		}

		public static int GetDirectionAngle(Direction d) {
			switch(d) {
				case Direction.X:
					return 180;
				case Direction.DX:
					return 0;
				case Direction.Y:
					return 90;
				case Direction.DY:
					return 270;
				case Direction.DXDY:
					return 315;
				case Direction.YDX:
					return 45;
				case Direction.XDY:
					return 225;
				case Direction.XY:
					return 135;
				default:
					throw new Exception("Direction not found");
			}
		}
	}
}