using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

namespace CARDS.UserInterface {
	public class SingleCard: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler {
		public Card card;

		public RectTransform rectTransform => transform as RectTransform;

		public bool isMouseOn;

		public Image bgImage;
		public Image alphaFill;
		public TextMeshProUGUI title;
		public Image icon;
		public TextMeshProUGUI numberText;
		public TextMeshProUGUI description;

		public RectTransform descriptionBoard;
		public RectTransform downsideContent;
		public RectTransform mainPart;

		public Image apCostImg;
		public TextMeshProUGUI apCostText;

		public Image downsideBG;
		public TextMeshProUGUI downsideTextLeft;
		public TextMeshProUGUI downsideTextRight;


		public Vector2 originalPlace => deckParent.InverseTransformPoint(originalTrack.position);

		public RectTransform originalTrack;
		public RectTransform deckParent;

		public Coroutine draw;
		public bool drag;
		public bool contact;
		public bool ableToFinishDrag;

		private void Start() {
			AssignCard();
			downsideContent.sizeDelta = new Vector2(downsideContent.sizeDelta.x, 0);
			//originalPlace = transform.localPosition;
			draw = StartCoroutine(Draw());
		}
		private float time = 0.2f;

		private float cvx;
		private float cvy;
		private Vector3 cvs;
		private IEnumerator Draw() {
			rectTransform.localEulerAngles = new Vector3(0, -90, 0);
			rectTransform.localScale = Vector3.one * 1.05f;
			Timer timer = new Timer();
			while(!timer.WaitForSeconds(time)) {
				rectTransform.localEulerAngles = new Vector3(
					0,
					Mathf.SmoothDampAngle(rectTransform.localEulerAngles.y, 0, ref cvx, time),
					Mathf.SmoothDampAngle(rectTransform.localEulerAngles.z, 0, ref cvy, time)
				);
				rectTransform.localScale = Vector3.SmoothDamp(rectTransform.localScale, Vector3.one, ref cvs, time);
				yield return null;
			}
			rectTransform.localEulerAngles = new Vector3(0, 0, 0);
			rectTransform.localScale = Vector3.one;
			draw = null;
		}
		private void Update() {
			if(draw != null || card == null) {
				return;
			}
			apCostText.color = CardsManager.Instance.actionPoint >= card.apCost ? Color.white : Color.red;
			if(drag) {
				Vector2Int coord = Game.GetMousePosition() + new Vector2Int(Grid.width / 2, Grid.height / 2);
				if(Grid.nodes.ContainsKey(coord)) {//mouse contact with node
					contact = true;
					(this.transform as RectTransform).anchoredPosition = Vector2.Lerp((this.transform as RectTransform).anchoredPosition, new Vector2(-710, 310), Time.deltaTime * 8);
					transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * 1.5f, Time.deltaTime * 8);
					float height = 0.5f;

					int id = Grid.nodes[coord].ID;
					if(id >= PrefabManager.OBSTACLESSTARTID || id == -1) {
						int oID = Grid.nodes[Grid.nodes[coord].gridInfo.OccupiedOrigin].ID;
						height += PrefabManager.GetObject(oID).gameObject.GetComponent<Plate>().height;
					}
					Game.Instance.indicator.pos = new Vector3(coord.x - Grid.width / 2, height, coord.y - Grid.height / 2);

					//ableToFinishDrag is the key of availble position
					if(card.showEffectRange) {
						DrawEffectRange(coord, card.effectRange, card.sightBlock);
					}
					bool availableEffectRange = !(card.showEffectRange && effectTargets.Count <= 0);

					bool availablePosition = CardsManager.AvailablePlace(coord, card);
					bool availableRange = CardsManager.IsInRange(Player.Instance.tank.pos, coord, Player.Instance.tank.range);
					bool availableSight = !CardsManager.IsSightBlocked(Grid.nodes[Player.Instance.tank.pos], Grid.nodes[coord], true);
					//Debug.Log(availableSight);
					//Debug.Log(availablePosition + " : " + availableRange + " : " + availableSight);
					ableToFinishDrag = availablePosition && availableRange && availableSight && availableEffectRange;
					Game.Instance.indicator.available = ableToFinishDrag;
					//ableToFinishDrag = true;
				} else {//follow Mouse
					contact = false;
					(this.transform as RectTransform).anchoredPosition = Vector2.Lerp((this.transform as RectTransform).anchoredPosition, Input.mousePosition - new Vector3(Screen.width / 2, Screen.height / 2), Time.deltaTime * 10);
					transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, Time.deltaTime * 8);
					alphaFill.rectTransform.localPosition = Vector3.Lerp(alphaFill.rectTransform.localPosition, new Vector3(-220, -15, 0), Time.deltaTime * 8);
					mainPart.localScale = Vector3.Lerp(mainPart.localScale, Vector3.one, Time.deltaTime * 8);
					mainPart.localPosition = Vector3.Lerp(mainPart.localPosition, new Vector3(0, 0, 0), Time.deltaTime * 8);
					mainPart.localEulerAngles = Vector3.Lerp(mainPart.localEulerAngles, new Vector3(0, 0, 0), Time.deltaTime * 5);
					ableToFinishDrag = false;
					if(card.showEffectRange) {
						Grid.ClearEffectRange();
						//Debug.Log("Clear1");
					}
				}

				descriptionBoard.localPosition = Vector3.Lerp(descriptionBoard.localPosition, new Vector3(0, 80, 0), Time.deltaTime * 8);
			} else {//original effect
				contact = false;
				(this.transform as RectTransform).anchoredPosition = Vector2.Lerp((this.transform as RectTransform).anchoredPosition, originalPlace, Time.deltaTime * 20);
				transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, Time.deltaTime * 8);
				descriptionBoard.localPosition = Vector3.Lerp(descriptionBoard.localPosition, new Vector3(0, isMouseOn ? 180 : 80, 0), Time.deltaTime * 8);
				alphaFill.rectTransform.localPosition = Vector3.Lerp(alphaFill.rectTransform.localPosition, new Vector3(isMouseOn ? -100 : -220, -15, 0), Time.deltaTime * 8);
				mainPart.localScale = Vector3.Lerp(mainPart.localScale, Vector3.one * (isMouseOn ? 1.05f : 1f), Time.deltaTime * 8);
				mainPart.localPosition = Vector3.Lerp(mainPart.localPosition, new Vector3(0, isMouseOn ? 4 : 0, 0), Time.deltaTime * 8);
				mainPart.localEulerAngles = Vector3.Lerp(mainPart.localEulerAngles, new Vector3(0, 0, isMouseOn ? 2 : 0), Time.deltaTime * 5);
				ableToFinishDrag = false;
				//if(card.showEffectRange) {
				//	Grid.ClearEffectRange();
				//	//Debug.Log("Clear2");
				//}
			}
			downsideContent.sizeDelta = new Vector2(downsideContent.sizeDelta.x, Mathf.Lerp(downsideContent.sizeDelta.y, contact ? 80 : 0, Time.deltaTime * 10));

			apCostImg.rectTransform.sizeDelta = new Vector2(Mathf.Lerp(apCostImg.rectTransform.sizeDelta.x, contact ? 80 : 60, Time.deltaTime * 5), apCostImg.rectTransform.sizeDelta.y);


			downsideBG.color = ableToFinishDrag ? new Color(0.323f, 0.647f, 0.867f, 0.2f) : new Color(0.866f, 0.321f, 0.326f, 0.2f);

		}
		public List<ActiveObject> effectTargets = new List<ActiveObject>();

		private Vector2Int _center;
		private int _range;
		private bool _sightBlock;
		private void DrawEffectRange(Vector2Int center, int range, bool sightBlock) {
			if(center != _center || range != _range || _sightBlock != sightBlock) {
				//Debug.Log("Change");
				_center = center;
				_range = range;
				_sightBlock = sightBlock;
				Node[] ns = Grid.ShowEffectRange(center, range, sightBlock);
				effectTargets.Clear();
				foreach(Node n in ns) {
					ActiveObject ao = Game.GetActiveObject(n.coord);
					if(ao != null && Player.Instance.tank != ao/* && ao.GetComponent<Plate>() == null*/) {
						effectTargets.Add(ao);
					}
				}
			}
		}
		public void AssignCard() {
			if(card == null) {
				bgImage.sprite = null;
				bgImage.color = new Color(0.3f, 0.3f, 0.3f);
				title.text = "Empty";
				description.text = "Hello World";
				return;
			}
			bgImage.color = Color.white;
			if(card.image == null) {
				if(card.defaultColor == null) {
					card.defaultColor = Game.RandomColor();
				}
				bgImage.color = card.defaultColor.Value;
			} else {
				bgImage.sprite = card.image;
			}
			title.text = Card.RefillSpace(card.cardName.ToString());
			description.text = card.description;

			numberText.text = card.showNumber.ToString();
			icon.sprite = card.icon;

			//string effectPlace = "";
			bool[] bs = new bool[] { card.targetType.self, card.targetType.enemy, card.targetType.block, card.targetType.empty };
			string C(bool b) => b ? "green" : "red";
			string[] colors = new string[4] { C(bs[0]), C(bs[1]), C(bs[2]), C(bs[3]) };

			apCostText.text = card.apCost.ToString();

			downsideTextLeft.text = card.cardType.ToString() + " Card";//+1blind\n+2fraglie\n+4smoke(Self)
			downsideTextRight.text = "<size=15>Effect On : </size>\n<color=" + colors[0] + ">Self</color>   <color=" + colors[1] + ">Enemy</color>\n<color=" + colors[2] + ">Block</color>   <color=" + colors[3] + ">Empty</color>";
		}

		public void OnPointerEnter(PointerEventData eventData) {
			isMouseOn = true;
		}

		public void OnPointerExit(PointerEventData eventData) {
			isMouseOn = false;
		}

		public void OnPointerDown(PointerEventData eventData) {
			//drag = true;
			CardsManager.Instance.BeginDrag(this);
		}

		public void OnPointerUp(PointerEventData eventData) {
			CardsManager.Instance.EndDrag(ableToFinishDrag);
		}

		private void OnValidate() {
			AssignCard();
		}

	}
}
