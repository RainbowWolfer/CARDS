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
		public enum LoseType {
			Death,
		}
	}
	[Serializable]
	public class Annihilation: WinCondition {
		public Annihilation() : base() {

		}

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
		public override string ToString() {
			return "Evacuation";
		}
	}
	[Serializable]
	public class Survival: WinCondition {
		public Survival() : base() {

		}
		public override bool CheckWin() {
			return false;
		}
		public override string ToString() {
			return "Survival";
		}
	}

}
