using CARDS.UserInterface.InGameHint;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CARDS.UserInterface {
	public class UI: MonoBehaviour {
		public static UI Instance;
		public TextMeshProUGUI leftNumberText;
		public TextMeshProUGUI rightNumberText;

		public CardsSideDeck leftCSD;
		public CardsSideDeck rightCSD;

		public PopupMessage popupMessage;
		public MissionListManager missionListManager;
		public PlateUI plateUI;

		public PathfindConfirmation pfc;
		public ObjectInformation objInfo;
		public PlateInformation plateInfo;

		public LiftingUI liftingUI;

		public HintSection hintSection;

		public CameraOperationSection camOpSection;

		public TextMeshProUGUI halfContentText;

		public EndTurnButton endTurnButton;

		public InGameHintSection inGameHintSection;

		public RectTransform deckRT;
		public RectTransform inGameHintRT;
		public RectTransform generalSectionRT;
		public RectTransform levelEditorRT;

		public RectTransform mainDeck;
		public RectTransform halfContent;

		public bool showUpInGameHint;

		public bool showHalfContent;

		public TextMeshProUGUI fps;
		private Timer fpsTimer;

		private void Awake() {
			Instance = this;
			if(!Application.isEditor || true) {
				GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
			}
			fpsTimer = new Timer();
			endTurnButton.onClicked += () => {
				if(Game.AbleToEndTurn()) {
					objInfo.Clear();
					pfc.Clear();
					Grid.ClearPreviousPath();
					CardsManager.Instance.EndTurnAction();
					endTurnButton.isEnable = false;
				}
			};

			leftCSD.onClick += () => {
				var c = CardsManager.Instance.playerUnusedCards;
				if(c.Count > 0) {
					inGameHintSection.ShowCardDisplayer("Unused Cards Pool", c);
				} else {
					Debug.LogError("Animation Required");
				}

			};
			rightCSD.onClick += () => {
				var c = CardsManager.Instance.playerUsedCards;
				if(c.Count > 0) {
					inGameHintSection.ShowCardDisplayer("Used Cards Pool", c);
				} else {
					Debug.LogError("Animation Required");
				}
			};
		}
		private void Update() {
			if(fpsTimer.EverySeconds(0.2f)) {
				fps.text = ((int)(1f / Time.deltaTime)).ToString();
			}

			#region Section Displayment
			Vector2 deckPos = Vector2.zero;
			Vector2 levelEditorPos = Vector2.zero;
			Vector2 inGameHintPos = Vector2.zero;

			float mainDeckHeight = 0f;
			float halfContentHeight = 0f;

			if(Game.Instance.sceneSetting.IsMenu) {
				generalSectionRT.gameObject.SetActive(false);
				deckPos = new Vector2(0, -1080);
				levelEditorPos = new Vector2(0, -1080);
				inGameHintPos = new Vector2(0, -1080);
			} else if(Game.Instance.sceneSetting.IsInGame) {
				generalSectionRT.gameObject.SetActive(true);
				if(showUpInGameHint) {
					deckPos = new Vector2(0, -1080);
					levelEditorPos = new Vector2(0, -1080);
					inGameHintPos = new Vector2(0, 0);
				} else {
					deckPos = new Vector2(0, 0);
					levelEditorPos = new Vector2(0, -1080);
					inGameHintPos = new Vector2(0, -1080);
					if(showHalfContent) {
						mainDeckHeight = -147.5f;
						halfContentHeight = 147.5f;
					} else {
						mainDeckHeight = 0;
						halfContentHeight = 0;
					}
				}
			} else if(Game.Instance.sceneSetting.IsInGameMenu) {
				generalSectionRT.gameObject.SetActive(false);
				deckPos = new Vector2(0, -1080);
				levelEditorPos = new Vector2(0, -1080);
				inGameHintPos = new Vector2(0, -1080);
				mainDeckHeight = 0;
				halfContentHeight = 0;
			} else if(Game.Instance.sceneSetting.IsEditor) {
				generalSectionRT.gameObject.SetActive(true);
				deckPos = new Vector2(0, -1080);
				levelEditorPos = new Vector2(0, 0);
				inGameHintPos = new Vector2(0, -1080);
			} else {
				throw new Exception("No Scene Settings are matched");
			}

			if(Game.Instance.sceneSetting.current != null) {
				deckRT.anchoredPosition = Vector2.Lerp(deckRT.anchoredPosition, deckPos, Time.deltaTime * 10);
				levelEditorRT.anchoredPosition = Vector2.Lerp(levelEditorRT.anchoredPosition, levelEditorPos, Time.deltaTime * 10);
				inGameHintRT.anchoredPosition = Vector2.Lerp(inGameHintRT.anchoredPosition, inGameHintPos, Time.deltaTime * 10);

				mainDeck.anchoredPosition = new Vector2(mainDeck.anchoredPosition.x, Mathf.Lerp(mainDeck.anchoredPosition.y, mainDeckHeight, Time.deltaTime * 10));

				halfContent.sizeDelta = new Vector2(halfContent.sizeDelta.x, Mathf.Lerp(halfContent.sizeDelta.y, halfContentHeight, Time.deltaTime * 10));

			}
			#endregion


		}

		public Coroutine coroutine_BS;
		public void ShowBattleSummary(Coroutine wait) {
			inGameHintSection.battleSection.Enable(wait);
		}

		public void SetHalfContentText(string str) {
			halfContentText.text = str;
			//... Enemy Action ...
			//... Moving ...
		}
		public static (bool, Vector3) GetScreenPosition(Vector3 worldPosition) {
			Vector3 desirePos = Game.Instance.mainCamera.WorldToScreenPoint(worldPosition) - new Vector3(Screen.width / 2, Screen.height / 2, 0);
			bool isInScreen = Mathf.Abs(desirePos.x) < Screen.width / 2 && Mathf.Abs(desirePos.y) < Screen.height / 2 && desirePos.z > 0;
			return (isInScreen, desirePos);
		}
		public static bool IsContact(RectTransform rt) {
			Vector2 mp = Input.mousePosition;

			Vector2 size = rt.sizeDelta;

			if(rt.anchorMin != rt.anchorMax) {
				if(rt.anchorMin.x == 0 && rt.anchorMax.x == 1) {
					size.x = Screen.width + rt.sizeDelta.x;
				}
				if(rt.anchorMin.y == 0 && rt.anchorMax.y == 1) {
					size.y = Screen.height + rt.sizeDelta.y;
				}
			}

			Vector2 pos = rt.position;

			Vector2 offset = Game.MultiplyVectors((rt.pivot - new Vector2(0.5f, 0.5f)), size);
			//Debug.Log(pos + " + " + offset);
			pos -= offset;
			Vector2 d = pos - mp;

			bool bx = Mathf.Abs(d.x) < Mathf.Abs(size.x / 2);
			bool by = Mathf.Abs(d.y) < Mathf.Abs(size.y / 2);
			//Debug.Log(pos + " :" + mp + " : " + bx + "_" + by);
			return bx && by;
		}


		public const string WINCONDITION_LOSE_NOHEALTH = "<size=120>| Lost |</size>\nYour Tank Has Been Destoryed";
		public const string WINCONDITION_WIN_ANNIHILATION = "<size=120>| Victorious |</size>\nBy Elemenating All Enemies";
		public const string WINCONDITION_WIN_EVACUATED = "<size=120>| Victorious |</size>\nBy Successfully Evacuated To The Safe Point";

		//https://www.youtube.com/watch?v=J0Fiez4xlZk&list=RDJ0Fiez4xlZk&start_radio=1
	}
}
