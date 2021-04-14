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

		public List<Level> levels => Game.Instance.levels;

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

			up.clickedAction += () => {
				/// check levels
				int index = levels.FindIndex((l) => l == slides[3].presentLevel);
				Debug.Log(index);
				if(index > levels.Count - 1 || index == -1) {
					return;
				}

				if(levels.Count > 4) {
					slides[0].FadeOut();
					for(int i = 1; i < 4; i++) {//123
						slides[i].MoveUp();
					}
					slides[0] = slides[1];
					slides[1] = slides[2];
					slides[2] = slides[3];
					SingleSlide ss = NewSlide(null, 3, "");
					ss.gameObject.SetActive(true);
					ss.free = true;
					ss.Initialized();
					slides[3] = ss;
				}
			};
			down.clickedAction += () => {
				int index = levels.FindIndex((l) => l == slides[0].presentLevel);
				Debug.Log(index);
				if(index < 0 || index == -1) {
					return;
				}
				if(Game.Instance.levels.Count > 4) {
					slides[3].FadeOut();
					for(int i = 0; i < 3; i++) {//012
						slides[i].MoveDown();
					}
					slides[3] = slides[2];
					slides[2] = slides[1];
					slides[1] = slides[0];
					SingleSlide ss = NewSlide(null, 0, "");
					ss.gameObject.SetActive(true);
					ss.free = true;
					ss.Initialized();
					slides[0] = ss;
				}
			};
		}

		public static void LoadGame() {
			if(StartMenu.Instance.swapCoroutine != null) {
				return;
			}
			Level loadLevel = Game.Instance.levels[0];

			StartMenu.Instance.SwapPages(null);
			StartMenu.Instance.titleShow = false;
			StartMenu.Instance.showBackButton = false;
			Game.Instance.sceneSetting.SetInGameCurrent();
			//Game.Instance.inGameMenu.ShowLevelInfo(
			//	"Current Level : \n\t\t" + loadLevel.name + "\nCurrent Mission : \n\t\t"+ loadLevel.winCondition
			//);
			Game.StartLevel(loadLevel);
		}

		public override T[] GetList<T>() {
			if(typeof(T) == typeof(Transform)) {
				if(current == SectionType.Custom) {
					var result = new List<Transform>() { underline, start.transform, mission.transform, random.transform, custom.transform, up.transform, down.transform };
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
					var result = new List<CollideHitObject>() { start, mission, random, custom, up, down };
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
		private SingleSlide NewSlide(Level level, int index, string name) {
			var sl = Instantiate(singleSlidePrefab, customParentt.transform).GetComponent<SingleSlide>();
			sl.startGame = this;
			sl.presentLevel = level;
			sl.index = index;
			sl.title = name;
			var pos = new Vector3(3, -1 - index * 1.25f, initialHeight);
			sl.transform.localPosition = pos;
			sl.pos = new Vector3(pos.x, pos.y, 0);
			sl.free = false;
			sl.SetLetters();

			sl.CalculateCollider();
			return sl;
		}
		private void SetCustom() {
			for(int i = 0; i < Mathf.Min(levels.Count, 4); i++) {
				slides.Add(NewSlide(levels[i], i, levels[i].name));
			}
			StartCoroutine(WaitCustomComplete());
		}
		private IEnumerator WaitCustomComplete() {
			yield return null;
			yield return swapCoroutine;
			slides.ForEach((s) => s.free = true);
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
