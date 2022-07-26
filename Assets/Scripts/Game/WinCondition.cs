using Assets.Scripts.Utility;
using CARDS.UserInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	[Serializable]
	public abstract class WinCondition {
		protected WinCondition() {

		}
		public virtual bool CheckLose() {
			if(Player.Instance.tank == null) {
				Debug.Log("Player Died");
				Game.gameFinished = true;
				Game.ClearAllActions();
				Game.Instance.sceneSetting.freeCamera = true;
				Game.Instance.sceneSetting.SetCameraOrthographicSize(2);
				Game.Instance.sceneSetting.LookAt(Player.lastKnownPosition);

				UI.Instance.showUpInGameHint = true;
				UI.Instance.inGameHintSection.generalSection.ShowWinConditionText(UI.WINCONDITION_LOSE_NOHEALTH);
				UI.Instance.plateUI.DestoryAll();

				/*float time =*/
				UI.Instance.popupMessage.Play("Level Failed", 3f, 0.1f, 2);
				UI.Instance.ShowBattleSummary(UI.Instance.popupMessage.GetCoroutine());
				SceneSettingContoller.ResetPivot();
				//camera focus 
				//effect
				//lose screen
				//lift all up
				//drop selections
				//back to main menu
			}
			return false;
		}
		public abstract bool CheckWin();

		public abstract string ModeName { get; }
		public abstract string ModeDescription { get; }
		public abstract LevelObjectsRequirement ObjectsRequirement { get; }

		public ValidType CheckRequirementValid(int num_spawn, int num_exit, int num_enemy, int num_obstacle) {
			ValidType validType = new ValidType(true, true, true, true);
			if(!ObjectsRequirement.spawn.IsInIntRange(num_spawn)) {
				validType.spawn = false;
			}
			if(!ObjectsRequirement.exit.IsInIntRange(num_exit)) {
				validType.exit = false;
			}
			if(!ObjectsRequirement.enemy.IsInIntRange(num_enemy)) {
				validType.enemy = false;
			}
			if(!ObjectsRequirement.obstacle.IsInIntRange(num_obstacle)) {
				validType.obstacle = false;
			}
			return validType;
		}

		public enum LoseType {
			Death,
		}
	}
	[Serializable]
	public class Annihilation: WinCondition {
		public Annihilation() : base() {

		}
		public override LevelObjectsRequirement ObjectsRequirement => new LevelObjectsRequirement(
			spawn: new RangeInt(1, 10),
			exit: new RangeInt(1, 3),
			enemy: new RangeInt(1, 98),
			obstacle: new RangeInt(1, 98)
		);

		public override string ModeName => "Annihilation";
		public override string ModeDescription => "Eleminate all enemies. Literally, that is all.";

		public override bool CheckWin() {
			if(Game.Instance.activeObjects.Count <= 1) {
				Debug.Log("WIN");
			}
			return false;
		}
		public override string ToString() {
			return "Annihilation";
		}
	}
	[Serializable]
	public class Evacuation: WinCondition {
		public Evacuation() : base() {

		}
		public override LevelObjectsRequirement ObjectsRequirement => new LevelObjectsRequirement(
			spawn: new RangeInt(1, 3),
			exit: new RangeInt(1, 3),
			enemy: new RangeInt(1, 99),
			obstacle: new RangeInt(1, 99)
		);

		public override bool CheckWin() {
			if(Player.Instance.tank.pos == Game.GetExitPoint().coord) {
				Game.gameFinished = true;
				Game.ClearAllActions();
				Game.gameMission.finished = true;

				SceneSettingContoller.ResetPivot();
				SceneSettingContoller.Instance.freeCamera = true;
				SceneSettingContoller.Instance.SetCameraOrthographicSize(2);
				SceneSettingContoller.Instance.LookAt(Player.lastKnownPosition);

				UI.Instance.showUpInGameHint = true;
				UI.Instance.inGameHintSection.generalSection.ShowWinConditionText(UI.WINCONDITION_WIN_EVACUATED);
				UI.Instance.plateUI.DestoryAll();

				/*float time = */
				UI.Instance.popupMessage.Play("Level Cleared", 3f, 0.1f, 2);
				UI.Instance.ShowBattleSummary(UI.Instance.popupMessage.GetCoroutine());


				//Show Battle Recap Async

			}
			return false;
		}
		public override string ModeName => "Evacuation";
		public override string ModeDescription => "Made your way to the exit before your time runs out.";
		public override string ToString() {
			return "Evacuation";
		}
	}
	[Serializable]
	public class Survival: WinCondition {
		public Survival() : base() {

		}
		public override LevelObjectsRequirement ObjectsRequirement => new LevelObjectsRequirement(
			spawn: new RangeInt(1, 3),
			exit: new RangeInt(1, 3),
			enemy: new RangeInt(1, 99),
			obstacle: new RangeInt(1, 99)
		);

		public override bool CheckWin() {
			return false;
		}
		public override string ModeName => "Survival";
		public override string ModeDescription => "Survive untill the end of your life and try to earn more scores.";
		public override string ToString() {
			return "Survival";
		}
	}

	public class LevelObjectsRequirement {
		public RangeInt spawn = new RangeInt(0, 0);
		public RangeInt exit = new RangeInt(0, 0);
		public RangeInt enemy = new RangeInt(0, 0);
		public RangeInt obstacle = new RangeInt(0, 0);

		public LevelObjectsRequirement(RangeInt spawn, RangeInt exit, RangeInt enemy, RangeInt obstacle) {
			this.spawn = spawn;
			this.exit = exit;
			this.enemy = enemy;
			this.obstacle = obstacle;
		}
	}

	public struct ValidType {
		public bool spawn;
		public bool exit;
		public bool enemy;
		public bool obstacle;

		public bool HasError() {
			return new bool[] { spawn, enemy, exit, obstacle }.Any(i => !i);
		}

		public ValidType(bool spawn, bool exit, bool enemy, bool obstacle) {
			this.spawn = spawn;
			this.exit = exit;
			this.enemy = enemy;
			this.obstacle = obstacle;
		}
	}
}
