using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CARDS.UserInterface {
	public class GameModeInfoButton: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
		[SerializeField]
		private Outline outline;
		[SerializeField]
		private Image background;
		[SerializeField]
		private RectTransform contentRect;

		[SerializeField]
		private TextMeshProUGUI spawnText;
		[SerializeField]
		private TextMeshProUGUI exitText;
		[SerializeField]
		private TextMeshProUGUI enemyText;
		[SerializeField]
		private TextMeshProUGUI obstacleText;

		[SerializeField]
		private TextMeshProUGUI modeNameText;
		[SerializeField]
		private TextMeshProUGUI modeDescriptionText;


		private bool isMouseOn;
		private bool showError;

		public bool ShowError {
			get => showError;
			set {
				showError = value;
				outline.effectColor = value ? Color.red : Color.white;
			}
		}

		private void Awake() {
			contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, 0);
		}

		private void Update() {
			background.color = Color.Lerp(
				background.color,
				isMouseOn ? Color.gray : Color.black,
				Time.deltaTime * 20
			);

			contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, Mathf.Lerp(
				contentRect.sizeDelta.y,
				isMouseOn ? 240 : 0,
				Time.deltaTime * 20
			));
		}

		public void SetRequirement(Level level) {
			WinCondition winCondition = level.winCondition;
			LevelObjectsRequirement requirement = winCondition.ObjectsRequirement;
			modeNameText.text = winCondition.ModeName;
			modeDescriptionText.text = winCondition.ModeDescription;
			spawnText.text = $"Spawn : {requirement.spawn.start} - {requirement.spawn.end}";
			exitText.text = $"Exit : {requirement.exit.start} - {requirement.exit.end}";
			enemyText.text = $"Enemy : {requirement.enemy.start} - {requirement.enemy.end}";
			obstacleText.text = $"Obstacle : {requirement.obstacle.start} - {requirement.obstacle.end}";
			ValidType validType = LevelEditor.CheckLevelValid(level);
			spawnText.color = validType.spawn ? Color.white : Color.red;
			exitText.color = validType.exit ? Color.white : Color.red;
			enemyText.color = validType.enemy ? Color.white : Color.red;
			obstacleText.color = validType.obstacle ? Color.white : Color.red;
			ShowError = validType.HasError();
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}
	}
}
