using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public class StartGame: Page {
		public SectionType current;

		public Material textMaterial;
		public Coroutine swapCoroutine;

		public Transform underline;

		public GameObject missionParent;
		public GameObject randomParentt;
		public GameObject customParentt;

		public CollideHitObject start;
		public CollideHitObject mission;
		public CollideHitObject random;
		public CollideHitObject custom;

		#region Mission Section
		public string titleName;
		public GameObject titleNameParent;
		public CollideHitObject cube11;
		public CollideHitObject cube12;
		public CollideHitObject cube13;
		public CollideHitObject cube21;
		public CollideHitObject cube22;
		public CollideHitObject cube23;

		public Transform[] missions => new Transform[] { titleNameParent.transform, cube11.transform, cube12.transform, cube13.transform, cube21.transform, cube22.transform, cube23.transform };
		#endregion

		#region Random Section
		public CollideHitObject date;
		public CollideHitObject codes;
		public Transform[] randoms => new Transform[] { date.transform, codes.transform };
		#endregion

		#region Custom Section
		public GameObject singleSlidePrefab;
		public CollideHitObject up;
		public CollideHitObject down;
		public List<SingleSlide> slides;
		public Transform[] customs => new Transform[] { up.transform, down.transform };
		#endregion
		protected override void Awake() {
			base.Awake();
			SetUnderLine();
			mission.clickedAction += () => {
				SwapSection(SectionType.Mission);
			};
			random.clickedAction += () => {
				SwapSection(SectionType.Random);
			};
			custom.clickedAction += () => {
				SwapSection(SectionType.Custom);
			};

			cube11.clickedAction += () => {
				LoadGame();
			};
			cube12.clickedAction += () => {

			};
			cube13.clickedAction += () => {

			};
			cube21.clickedAction += () => {

			};
			cube22.clickedAction += () => {

			};
			cube23.clickedAction += () => {

			};
		}

		public static void LoadGame(){
			if(StartMenu.Instance.swapCoroutine != null) {
				return;
			}
			StartMenu.Instance.SwapPages(null);
			StartMenu.Instance.titleShow = false;
			StartMenu.Instance.showBackButton = false;
			Game.Instance.sceneSetting.SetInGameCurrent();
			Game.StartLevel(Game.Instance.levels[0]);
		}

		public override T[] GetList<T>() {
			if(typeof(T) == typeof(Transform)) {
				if(current == SectionType.Custom) {
					List<Transform> result = new List<Transform>() { underline, start.transform, mission.transform, random.transform, custom.transform, up.transform, down.transform };
					foreach(SingleSlide item in slides) {
						result.Add(item.transform);
					}
					return result.ToArray() as T[];
				} else if(current == SectionType.Random) {
					return new Transform[] { underline, start.transform, mission.transform, random.transform, custom.transform, date.transform, codes.transform } as T[];
				} else { //mission
					return new Transform[] { underline, start.transform, mission.transform, random.transform, custom.transform, titleNameParent.transform, cube11.transform, cube12.transform, cube13.transform, cube21.transform, cube22.transform, cube23.transform } as T[];
				}
			} else if(typeof(T) == typeof(CollideHitObject)) {
				if(current == SectionType.Custom) {
					List<CollideHitObject> result = new List<CollideHitObject>() { start, mission, random, custom, up, down };
					foreach(SingleSlide item in slides) {
						result.Add(item.GetComponent<CollideHitObject>());
					}
					return result.ToArray() as T[];
				} else if(current == SectionType.Random) {
					return new CollideHitObject[] { start, mission, random, custom, date, codes } as T[];
				} else { //mission
					return new CollideHitObject[] { start, mission, random, custom, cube11, cube12, cube13, cube21, cube22, cube23 } as T[];
				}
			}
			return null;
		}
		private void SwapSection(SectionType to) {
			if(swapCoroutine != null || current == to) {
				return;
			}
			List<Transform> outs;
			switch(current) {
				case SectionType.Mission:
					outs = missions.ToList();
					break;
				case SectionType.Random:
					outs = randoms.ToList();
					break;
				case SectionType.Custom:
					outs = customs.ToList();
					ClearCustom();
					foreach(SingleSlide item in slides) {
						outs.Add(item.transform);
					}
					break;
				default:
					throw new Exception("");
			}
			List<Transform> ins;
			switch(to) {
				case SectionType.Mission:
					ins = missions.ToList();
					break;
				case SectionType.Random:
					ins = randoms.ToList();
					break;
				case SectionType.Custom:
					ins = customs.ToList();
					SetCustom();
					foreach(SingleSlide item in slides) {
						ins.Add(item.transform);
					}
					break;
				default:
					throw new Exception("");
			}
			SetObjcetsActive(ins.ToArray(), true);
			current = to;
			SetUnderLine();
			swapCoroutine = StartCoroutine(SwapSectionAsync(outs.ToArray(), ins.ToArray()));
		}
		private IEnumerator SwapSectionAsync(Transform[] outs, Transform[] ins) {
			yield return StartCoroutine(StartMenu.AwayAsync(outs));
			SetObjcetsActive(outs, false);
			yield return StartCoroutine(StartMenu.StartDroppingAsync(1.5f, ins));
			swapCoroutine = null;
		}
		private void SetObjcetsActive(Transform[] t, bool b) {
			t.ToList().ForEach((f) => f.gameObject.SetActive(b));
		}

		private float initialHeight = 14;
		private void SetCustom() {
			List<Level> levels = Game.Instance.levels;
			for(int i = 0; i < Mathf.Min(levels.Count, 4); i++) {
				var sl = Instantiate(singleSlidePrefab, customParentt.transform).GetComponent<SingleSlide>();
				sl.startGame = this;
				sl.presentLevel = levels[i];
				sl.index = i + 1;
				sl.title = levels[i].name;
				sl.transform.localPosition = new Vector3(3, -1 - i * 1.25f, initialHeight);
				sl.SetLetters();
				slides.Add(sl);

				var obj = sl.GetComponent<CollideHitObject>();
				obj.originPosition = new Vector2Int(5 + i, 2);
				obj.offset = new Vector2(-0.5f + 0.25f * i, 0);
			}
		}
		private void ClearCustom() {
			foreach(SingleSlide ss in slides) {
				Destroy(ss.gameObject);
			}
			slides.Clear();
		}
		private void SetUnderLine() {
			CollideHitObject obj;
			switch(current) {
				case SectionType.Mission:
					obj = mission;
					break;
				case SectionType.Random:
					obj = random;
					break;
				case SectionType.Custom:
					obj = custom;
					break;
				default:
					throw new Exception();
			}
			var co = obj.GetComponent<BoxCollider>();
			underline.localScale = new Vector3(co.size.x, 0.05f, 0.1f);
			underline.position = obj.transform.position - new Vector3(co.center.x, 0, 0);
		}
		public void SetTitleName(string target) {
			if(titleName == target) {
				return;
			}
			titleName = target;
			SetTitleLetters(titleName);
		}
		private void SetTitleLetters(string titleName) {
			ClearTitleLetters();
			int i = 0;
			foreach(GameObject item in LettersManager.ConvertString(titleName)) {
				if(item == null) {
					i++;
					continue;
				}
				Transform t = Instantiate(item, titleNameParent.transform).transform;
				t.localPosition = new Vector3((-i++ + titleName.Length / 2) * 0.5f, 0, 0);
			}
		}
		private void ClearTitleLetters() {
			for(int i = 0; i < titleNameParent.transform.childCount; i++) {
				Destroy(titleNameParent.transform.GetChild(i).gameObject);
			}
		}
	}
	public enum SectionType {
		Mission, Random, Custom
	}

}
