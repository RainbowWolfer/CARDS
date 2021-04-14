using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;
using Random = UnityEngine.Random;
using UnityEngine.UI;
using CARDS.UserInterface;

namespace CARDS {
	public class CardsManager: MonoBehaviour {
		public static CardsManager Instance;

		public TextMeshProUGUI leftNum;
		public TextMeshProUGUI rightNum;

		//public CardsDisplay cardsDisplay;//should be in InGameHintSection

		public int number_l;
		public int number_r;

		public Image apFill;
		private float apFillDesired;
		[SerializeField]
		private int apTextCurrent;
		[SerializeField]
		private int apTextDesired;
		public TextMeshProUGUI apText;
		public int maxAP = 100;
		public int actionPoint;

		public Vector2Int currentMousePosition;

		public Animator anim;
		public RectTransform deckParent;
		public GameObject singleCard;

		public RectTransform deck1;
		public RectTransform deck2;
		public RectTransform deck3;
		public RectTransform deck4;
		public RectTransform deck5;

		private RectTransform[] decks;

		//public SingleCard card1;
		//public SingleCard card2;
		//public SingleCard card3;
		//public SingleCard card4;
		//public SingleCard card5;

		public List<Card> playerUnusedCards;
		public List<Card> playerUsedCards;

		private SingleCard[] cardsInstance;

		public SingleCard currentDrag;

		public bool isInitializing;

		private void Awake() {
			Instance = this;
			decks = new RectTransform[] { deck1, deck2, deck3, deck4, deck5 };
			cardsInstance = new SingleCard[5];
			foreach(SingleCard item in deckParent.GetComponentsInChildren<SingleCard>()) {
				Destroy(item.gameObject);
			}
		}
		private void Start() {
			//Initialize(Game.Instance.defaultCardList.cards);
			//DrawNewCards();
		}
		private void Update() {
			//Debug.Log(deckParent.InverseTransformPoint(decks[0].position));
			//SingleCard card = cards.ToList().Find((c) => c.drag);
			SingleCard card = null;
			foreach(SingleCard sc in cardsInstance) {
				if(sc != null) {
					if(sc.drag) {
						card = sc;
						break;
					}
				}
			}
			if(card != null) {
				Game.Instance.indicator.enable = card.drag && card.contact;
				//Game.Instance.indicator.SetActive(card.drag && card.contact);
				currentMousePosition = Game.GetMousePosition() + Grid.Offset<Vector2Int>();
				//foreach(EmptyPlate item in Grid.gridNodes.Values) {
				//	if(Grid.gridNodes.ContainsKey(currentMousePosition)) {
				//		item.isDragHover = item == Grid.gridNodes[currentMousePosition];
				//	} else {
				//		item.isDragHover = false;
				//	}
				//}
			} else {
				//Game.Instance.indicator.SetActive(false);
				Game.Instance.indicator.enable = false;
			}

			//leftNum.text = playerUnusedCards.Count.ToString();
			//rightNum.text = playerUsedCards.Count.ToString();

			leftNum.text = number_l.ToString();
			rightNum.text = number_r.ToString();

			if(Player.Instance != null) {
				if(currentDrag != null) {
					if(currentMousePosition == Game.DEFAULTVECTOR2INT + Grid.Offset<Vector2Int>()) {
						Player.Instance.tank.TurretLookAt(0);
					} else {
						float y = CalculateAngle(Player.Instance.transform, new Vector3(currentMousePosition.x, 0, currentMousePosition.y) - Grid.Offset<Vector3>());
						Player.Instance.tank.TurretLookAt(y);
					}
				} else {
					Player.Instance.tank.TurretLookAt(0);
				}
			}

			if(Game.GetMousePosition() != Game.DEFAULTVECTOR2INT && Game.Instance.sceneSetting.IsInGame && !Game.Instance.IsSelectingDeploySection && !isInitializing && !Game.HasActiveObjectInAction() && !Game.gameFinished && !UI.Instance.camOpSection.isMouseOn) {
				if(Input.GetMouseButtonDown(0) && !UI.Instance.pfc.isMouseOn && !UI.Instance.objInfo.hasMouseOn) {
					Vector2Int pos = Game.GetMousePosition() + Grid.Offset<Vector2Int>();
					ActiveObject ao = Game.GetActiveObject(pos);
					if(ao != null) {
						Grid.ClearPreviousPath();
						UI.Instance.pfc.Clear();
						//Debug.Log("Show Up Object Information");
						if(ao.GetComponent<Plate>() == null) {
							UI.Instance.objInfo.PopUp(ao, true);
							UI.Instance.plateInfo.Clear();
						} else {
							UI.Instance.plateInfo.PopUp(ao);
							UI.Instance.objInfo.Clear();
						}
					} else {
						List<Node> path = Grid.DrawPath(Player.Instance.tank.pos, pos);
						UI.Instance.objInfo.Clear();
						UI.Instance.plateInfo.Clear();
						if(path.Count > 0) {
							int cost = path[0].fCost;
							if(cost != 0 && cost < int.MaxValue) {
								UI.Instance.pfc.Popup(pos, cost, path);
							} else {
								UI.Instance.pfc.Clear();
							}
						} else {
							UI.Instance.pfc.Clear();
						}
					}
				} else if(Input.GetMouseButtonDown(1)) {
					Grid.ClearPreviousPath();
					UI.Instance.pfc.Clear();
					if(!UI.Instance.objInfo.hasMouseOn) {
						UI.Instance.objInfo.Clear();
					}
					if(!UI.Instance.plateInfo.hasMouseOn) {
						UI.Instance.plateInfo.Clear();
					}
				}
			} else if(Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) {
				Grid.ClearPreviousPath();
				UI.Instance.pfc.Clear();
				if(!UI.Instance.objInfo.hasMouseOn) {
					UI.Instance.objInfo.Clear();
				}
				if(!UI.Instance.plateInfo.hasMouseOn) {
					UI.Instance.plateInfo.Clear();
				}
			}

			apFill.fillAmount = Mathf.Lerp(apFill.fillAmount, apFillDesired, Time.deltaTime * 5);
			apTextCurrent = (int)Mathf.MoveTowards(apTextCurrent, apTextDesired, 1);
			apText.text = "<size=25>Action Point:</size>\n" + apTextCurrent + "/" + maxAP;
		}
		public static float CalculateAngle(Transform self, Vector3 target) {
			//Debug.Log(self.position + " : " + target + '\n');
			Vector3 localTarget = self.InverseTransformPoint(target);
			float yAngle = Mathf.Atan2(localTarget.x, localTarget.z) * Mathf.Rad2Deg;
			return yAngle + 90;
		}
		public void BeginDrag(SingleCard card) {
			if(!cardsInstance.Contains(card)) {
				throw new Exception();
			}
			if(UI.Instance.showHalfContent) {
				return;
			}
			//disable drawpath
			UI.Instance.pfc.parent.SetActive(false);
			Grid.ClearPreviousPath();
			currentDrag = card;
			foreach(SingleCard item in cardsInstance) {
				if(item != null) {
					item.drag = card == item;
				}
			}

		}
		public void EndDrag(bool finishDrag) {
			//foreach(EmptyPlate item in Grid.gridNodes.Values) {
			//	item.isDragHover = false;
			//}
			if(UI.Instance.showHalfContent || currentDrag == null) {
				return;
			}
			currentDrag.drag = false;
			currentDrag.contact = false;

			Grid.ClearEffectRange();

			Vector2Int v = Game.GetMousePosition() + new Vector2Int(Grid.width / 2, Grid.height / 2);
			if(finishDrag) {
				Card c = currentDrag.card;
				CardsFunction.effectTargets = currentDrag.effectTargets;
				if(CardsFunction.DoStuff(c, v)) {
					AwayCard(currentDrag);
				}
			} else {
				//Debug.Log("NOT AVAILABLE POSITION");
			}
			currentDrag = null;
		}
		private void UpdateAPCost(int amount) {
			actionPoint = amount;
			apFillDesired = amount / (float)maxAP;
			apTextDesired = amount;
		}
		public bool CostAP(int amount) {
			if(actionPoint < amount) {
				return false;
			} else {
				actionPoint -= amount;
				UpdateAPCost(actionPoint);
				return true;
			}
		}
		public void AddAP(int amount) {
			actionPoint = Mathf.Clamp(actionPoint + amount, 0, maxAP);
			UpdateAPCost(actionPoint);
		}
		public void Initialize(List<Card> initialCards) {
			//Game.ShuffleCards(ref initialCards);
			UpdateAPCost(maxAP);
			StartCoroutine(InitializeAsync(initialCards.ToList()));
		}

		private IEnumerator InitializeAsync(List<Card> initialCards) {
			isInitializing = true;
			UI.Instance.endTurnButton.isEnable = false;
			number_l = 0;
			number_r = 0;
			UI.Instance.popupMessage.Play("Round Start", 2f);

			string missionName = "Default Mission";
			WinCondition wc = Game.Instance.currentLevel.winCondition;
			if(wc is Annihilation) {
				missionName = "Annihilation : Destroy All Enemies";
			} else if(wc is Evacuation) {
				missionName = "Evacuation : Make It To The Evacuation Point";
			} else if(wc is Survival) {
				missionName = "Survival : Live To The End";
			}
			Game.gameMission = UI.Instance.missionListManager.AddNewMission(missionName);

			yield return StartCoroutine(ShuffleAsync(initialCards.ToList()));
			//yield return new WaitForSeconds(2.5f);

			DrawNewCards();
			UI.Instance.endTurnButton.isEnable = true;
			isInitializing = false;
		}
		private IEnumerator ShuffleAsync(List<Card> newCards) {
			number_l = 0;
			number_r = 0;
			Game.ShuffleCards(ref newCards);
			anim.SetTrigger("Shuffle");
			yield return new WaitForSeconds(140f / 60);//2.3333
			playerUnusedCards = newCards;
			playerUsedCards.Clear();
			number_l = newCards.Count;
			number_r = 0;
		}

		public void DrawNewCards() {
			Card[] dispenseCards = new Card[5];
			for(int i = 0; i < 5; i++) {
				dispenseCards[i] = playerUnusedCards[i];
			}
			StartCoroutine(DrawAsync(dispenseCards));
		}
		private IEnumerator DrawAsync(Card[] cards) {
			yield return null;
			for(int i = 0; i < 5; i++) {
				DrawOne(cards[i], i);
				yield return new WaitForSeconds(0.25f);
			}
		}
		private SingleCard DrawOne(Card card, int index) {
			anim.SetTrigger("Draw");
			number_l--;
			playerUnusedCards.Remove(card);
			SingleCard sc = Instantiate(singleCard, deckParent).GetComponent<SingleCard>();
			sc.card = card;
			sc.transform.localPosition = new Vector3(-500 + index * 100, -300, 0);
			sc.originalTrack = decks[index];
			sc.deckParent = deckParent;
			if(cardsInstance[index] != null) {
				Destroy(cardsInstance[index].gameObject);
			}
			cardsInstance[index] = sc;
			return sc;
		}

		public void ClearCards() {
			foreach(SingleCard item in cardsInstance) {
				if(item != null) {
					Destroy(item.gameObject);
				}
			}
			cardsInstance = new SingleCard[5];
		}

		public void DrawAdditionallCard() {

		}

		private Coroutine awayCardsCoroutine;
		private Coroutine shuffleCardsCoroutine;

		public bool HasCardsAction() {
			return awayCardsCoroutine == null && shuffleCardsCoroutine == null;
		}
		public Coroutine endTurnActionCoroutine;
		public void ClearCoroutine() {
			if(endTurnActionCoroutine != null) {
				StopCoroutine(endTurnActionCoroutine);
				endTurnActionCoroutine = null;
			}
		}
		public void EndTurnAction() {
			Debug.Log("End Turn");
			if(endTurnActionCoroutine == null) {
				endTurnActionCoroutine = StartCoroutine(EndTurnActionAsync());
			}
			Game.BuffAction();
		}

		private IEnumerator EndTurnActionAsync() {
			//away cards
			yield return StartCoroutine(AwayAllCardsAsync(0.2f));

			//enemy movement
			Game.ProceedActions();
			yield return Game.waitActionCoroutine;

			//new cards
			int remaining = 5 - playerUnusedCards.Count;
			int unused = playerUnusedCards.Count;
			for(int i = 0; i < Mathf.Min(5, unused); i++) {
				DrawOne(playerUnusedCards[0], i);
				yield return new WaitForSeconds(0.2f);
			}
			if(remaining > 0 && unused < 5) {
				yield return StartCoroutine(ShuffleAsync(playerUsedCards.ToList()));
				for(int i = 0; i < remaining; i++) {
					DrawOne(playerUnusedCards[0], i + 5 - remaining);
					yield return new WaitForSeconds(0.2f);
				}
			}
			UI.Instance.endTurnButton.isEnable = true;
			endTurnActionCoroutine = null;
		}
		public void AwayAllCards() {
			StartCoroutine(AwayAllCardsAsync(0.2f));
		}
		private IEnumerator AwayAllCardsAsync(float gap) {
			foreach(SingleCard item in cardsInstance) {
				if(item != null) {
					AwayCard(item);
					yield return new WaitForSeconds(gap);
				}
			}
		}
		public void AwayCard(SingleCard singleCard) {
			anim.SetTrigger("Used");
			playerUsedCards.Add(singleCard.card);
			number_r++;
			for(int i = 0; i < 5; i++) {
				if(singleCard == cardsInstance[i]) {
					Destroy(cardsInstance[i].gameObject);
					break;
				}
			}
		}

		public static bool IsSightBlocked(Node start, Node target, bool detectTargetSelf) {
			bool b = Physics.Linecast(Game.V2Int2V3(start.coord - Grid.Offset<Vector2Int>(), 0.1f), Game.V2Int2V3(target.coord - Grid.Offset<Vector2Int>(), 0.1f), out RaycastHit hit, ~LayerMask.GetMask("UI"));
			if(hit.collider != null && target.ID != -1 && detectTargetSelf) {
				if(Game.GetActiveObject(target.coord) == hit.collider.GetComponentInParent<ActiveObject>()) {
					//Debug.Log("Self");
					return false;
				}
			}
			return b;
		}
		public static bool IsInRange(Vector2Int start, Vector2Int target, int range) {
			return Vector2Int.Distance(start, target) <= range;
		}
		public static bool AvailablePlace(Vector2Int pos, Card card) {
			//TargetType tt = card.targetType;
			TargetType current = new TargetType(false, false, false, false);

			ActiveObject ao = Game.GetActiveObject(pos);
			if(ao != null) {
				if(Player.Instance.tank == ao) {
					current.self = true;
				} else {
					current.enemy = true;
				}
			}

			//foreach(ActiveObject item in Game.Instance.activeObjects) {
			//	if(item.pos == pos) {
			//		if(Player.Instance.tank == item) {
			//			current.self = true;
			//		} else {
			//			current.enemy = true;
			//		}
			//	}
			//}

			int id = Grid.nodes[pos].ID;
			if(id >= PrefabManager.OBSTACLESSTARTID) {
				current.block = true;
			} else {
				current.empty = true;
			}
			if(current.self) {
				return card.targetType.self;
			} else if(current.enemy) {
				return card.targetType.enemy;
			} else if(current.block) {
				return card.targetType.block;
			} else if(current.empty) {
				return card.targetType.empty;
			}
			return false;
		}


	}
}
