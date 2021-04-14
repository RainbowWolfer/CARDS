using CARDS.UserInterface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public enum Direction {
		X, DX, Y, DY, DXDY, YDX, XDY, XY
	}
	public delegate void HealthDropEventHandler(int damage);

	public abstract class ActiveObject: MonoBehaviour {
		public event HealthDropEventHandler HealthDropEvent;
		public Vector2Int pos;
		public Direction direction;

		#region Attribute
		public int maxHealth { private set; get; }
		public int health { private set; get; }

		public int armor;

		public int range;
		public int moveSpeed;
		public int basicDamage;

		public BuffType[] accectBuffs = Buff.ALLBUFFS;
		public Buff buff;
		public State state;
		public EnemyType enemyType;

		public ActionType action;
		#endregion

		public Coroutine coroutine_Move;
		public Coroutine coroutine_Attack;

		public Vector3 flowIconOffset;
		protected virtual void Awake() {
			//Initialization
			buff.type = BuffType.Immunity;
			buff.duration = 0;
			action = ActionType.Wait;
			enemyType = EnemyType.Normal;
		}
		protected virtual void Update() {

		}
		public void Initialize(Vector2Int pos, Direction direction, int health) {
			this.pos = pos;
			this.direction = direction;
			this.health = health;
			this.maxHealth = health;
			transform.position = new Vector3(pos.x, 0, pos.y) - Grid.Offset<Vector3>();

			if(GetComponent<Plate>() != null) {
				UI.Instance.plateUI.AddNewSimplebar(this);
			} else {
				UI.Instance.plateUI.AddNewStatebar(this);
			}
		}
		public void BuffAction() {
			buff.Function(this);
		}
		public void TurnEndCalculation() {
			//foreach(Buff b in buffs) {
			//	b.TurnOverFunction(this);
			//}
		}

		//public Coroutine actionCoroutine;
		public void Action(int delay) {
			switch(action) {
				case ActionType.Wait:

					break;
				case ActionType.Patrol:
					//Debug.Log("Patrol");
					bool playerInSight = false;
					foreach(Node node in Grid.GetRange(pos, range, true)) {
						if(Player.Instance.tank.pos == node.coord) {
							playerInSight = true;
							break;
						}
					}
					if(playerInSight) {
						if(this is Tank tank) {
							Game.ActiveObjectAttack(this, Player.Instance.tank, delay);
						}
					} else {
						Node n = Grid.GetSurroundingsAvailable(pos, moveSpeed, true);
						List<Node> path = Pathfinding.FindPath(pos, n.coord, Grid.GetAllObstacles());
						path.RemoveAt(0);
						Game.ActiveObjectMove(this, path, delay);
					}
					break;
				case ActionType.Escape:

					break;
				case ActionType.Attack:

					break;
				case ActionType.Armor:

					break;
				default:
					throw new Exception(action.ToString());
			}
		}

		public void AddBuff(BuffType type, int duration) {
			AddBuff(new Buff(type, duration));
		}
		public void AddBuff(Buff buff) {
			//this.buffs = Game.Combine<Buff>(this.buffs, buffs);
			if(buff.type == this.buff.type) {
				this.buff.duration += buff.duration;
			} else {
				this.buff = buff;
			}
		}
		public void AddHealth(int heath) {
			this.health = Mathf.Clamp(this.health += health, 0, maxHealth);
		}
		public void AddArmor(int armor) {
			this.armor += armor;
			//clamp to the max health
		}
		public virtual void TakeDamage(int damage, DamageType type = DamageType.Normal) {//source?
			if(damage <= 0) {
				return;
			}
			if(type == DamageType.Normal) {
				SceneSettingContoller.CameraShake();
			}
			HealthDropEvent?.Invoke(damage);
			health -= Mathf.Clamp(damage - armor, 0, int.MaxValue);
			armor = Mathf.Clamp(armor - damage, 0, int.MaxValue);
			if(health <= 0) {
				Die();
			}
		}
		public void ClearCoroutine() {
			if(coroutine_Attack != null) {
				StopCoroutine(coroutine_Attack);
				coroutine_Attack = null;
			}
			if(coroutine_Move != null) {
				StopCoroutine(coroutine_Move);
				coroutine_Move = null;
			}
		}
		public virtual void Die() {
			//Debug.Log("Attack to Death");
			Game.Instance.activeObjects.Remove(this);

			//clear UI
			UI.Instance.plateUI.DeleteStateBar(this);
			ClearCoroutine();

			Destroy(this.gameObject);
		}
	}

	public enum DamageType {
		Normal, Infected,
	}

	public enum EnemyType {
		Normal, Support, Artillery, Heavy, Assualt, Boss
	}

}
