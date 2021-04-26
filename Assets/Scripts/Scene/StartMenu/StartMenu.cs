using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace CARDS.Scene {
	public class StartMenu: MonoBehaviour {
		public static StartMenu Instance;
		public ModelSelector sectionSelector;

		public Titles titles;
		public StartGame startGame;
		public Settings settings;
		public Credits credits;

		public BackButton backButton;
		/// <summary> while page being null </summary>
		public bool showBackButton;

		public bool titleShow;

		public Transform textL;
		public Transform textR;

		public Transform block_EN;
		public Transform block_CN;

		public Page currentPage;
		public Coroutine swapCoroutine;
		public static bool starting = true;

		public bool activating;
		public void Active(bool b) {
			activating = b;
		}
		private void Awake() {
			Instance = this;

		}
		private void Start() {
			Initialize();
			//StartCoroutine(TestAsync());
		}
		public void Initialize() {
			settings.audioParent.SetActive(true);
			settings.graphicsParent.SetActive(true);
			titles.SetActive(true);
			settings.SetActive(false);
			credits.SetActive(false);
			titleShow = true;
			starting = true;
			StartCoroutine(StartDroppingAsync(1.5f, titles.GetListIncludeTitle()));
			currentPage = titles;
		}

		private float cv;
		private CollideHitObject obj;
		//private CollideHitObject previous;
		private void Update() {
			if(!starting) {
				Transform t = titles.title.transform;
				t.localPosition = new Vector3(t.localPosition.x, Mathf.SmoothDamp(t.localPosition.y, titleShow ? 0f : 15f, ref cv, 0.2f), t.localPosition.z);
			}

			bool b = false;
			float height_L = -14;
			float height_R = -14;

			float backButtonHeight = -12;
			bool iconUp = false;

			if(!activating) {
				EnableSelection(false);
				DisplayDefaultLR(height_L, height_R);
				return;
			}

			void SetAllButtonsDefault() {
				var list = currentPage.GetList<CollideHitObject>();
				if(list == null) {
					return;
				}
				list.ToList().ForEach((c) => {
					if(c.callBackMessage == "Button") {
						c.SetMaterialNormal();
					}
				});
			}
			obj = RayCastObject();
			if(obj != null) {
				//currentPage.active
				if(currentPage != null) {
					if(obj.callBackMessage == "Button") {
						if(Input.GetMouseButton(0)) {
							foreach(var item in currentPage.GetList<CollideHitObject>()) {
								if(obj == item) {
									item.SetMaterialClicked();
								} else {
									item.SetMaterialNormal();
								}
							}
						} else if(Input.GetMouseButtonUp(0)) {
							obj.SetMaterialNormal();
							obj.clickedAction?.Invoke();
							//Debug.Log("Action");
						}
					} else {
						SetAllButtonsDefault();
					}
				}
				//Debug.Log("Ray Cast to" + obj.name);
				if(obj.callBackMessage == "Button") {
					backButton.SetBackButton(false);
					SetSelection(obj, ref b);

				} else if(obj.callBackMessage == "Title") {
					backButton.SetBackButton(false);
					SetSelection(obj, ref b);
					if(Input.GetMouseButtonDown(0)) {
						Debug.Log("Something Magic Happening");
						EasterEggsManager.New();
					}
				} else if(obj.callBackMessage == "LeftWall") {
					backButton.SetBackButton(false);
					if(currentPage == titles) {
						height_L = -1;
					}
					if(Input.GetMouseButtonUp(0)) {
						currentPage.wallClickedAction?.Invoke();
					}
				} else if(obj.callBackMessage == "RightWall") {
					if(currentPage == titles) {
						height_R = -1;
					} else {
						if(currentPage.hasBackButton) {
							iconUp = true;
							if(Input.GetMouseButton(0)) {
								backButton.SetBackButton(true);
							} else if(Input.GetMouseButtonUp(0)) {
								backButton.SetBackButton(false);
								SwapPages(titles);
							}
						}
					}

					if(Input.GetMouseButtonUp(0)) {
						currentPage.wallClickedAction?.Invoke();
					}
				} else if(obj.callBackMessage == "Block") {
					backButton.SetBackButton(false);
					SetSelection(obj, ref b);
					if(Input.GetMouseButtonUp(0)) {
						obj.clickedAction?.Invoke();
					}
				} else if(obj.callBackMessage == "Slider") {
					backButton.SetBackButton(false);
					SetSelection(obj, ref b);
					if(Input.GetMouseButtonUp(0)) {
						obj.clickedAction?.Invoke();
					}
				} else if(obj.callBackMessage == "SingleSlide") {
					backButton.SetBackButton(false);
					SetSelection(obj, ref b);
					if(Input.GetMouseButtonUp(0)) {
						obj.clickedAction?.Invoke();
					}
				} else if(obj.callBackMessage.StartsWith("LevelBlock")) {
					backButton.SetBackButton(false);
					SetSelection(obj, ref b);
					int id = int.Parse(obj.callBackMessage[10].ToString());
					if(id == 1) {
						startGame.SetTitleName("PIRATES BAY");
					} else if(id == 2) {
						startGame.SetTitleName("SKULL ISLAND");
					} else if(id == 3) {
						startGame.SetTitleName("SOULS RIFT");
					} else if(id == 4) {
						startGame.SetTitleName("LOST ISLANDS");
					} else if(id == 5) {
						startGame.SetTitleName("NORTHERN LANDS");
					} else if(id == 6) {
						startGame.SetTitleName("EASTURN SEAS");
					} else {
						throw new Exception("id out ranged");
					}
					if(Input.GetMouseButtonUp(0)) {
						obj.clickedAction?.Invoke();
					}
				} else {
					backButton.SetBackButton(false);
				}
				//previous = obj;
			} else {
				SetAllButtonsDefault();
				backButton.SetBackButton(false);
			}
			if(currentPage.hasBackButton) {
				backButtonHeight = 0;
			}
			backButton.DisplayBackButtton(backButtonHeight, iconUp);
			DisplayDefaultLR(height_L, height_R);
			EnableSelection(b);
			if(Input.GetKeyDown(KeyCode.Return)) {
				StartGame.LoadGame();
			}
		}

		private void SetSelection(CollideHitObject obj, ref bool b) {
			b = true;
			sectionSelector.originalPos = obj.originPosition - new Vector2Int(Grid.width, Grid.height) / 2;
			sectionSelector.x = obj.x;
			sectionSelector.y = obj.y;
			sectionSelector.h = obj.h;
			sectionSelector.offsetX = obj.offset.x;
			sectionSelector.offsetY = obj.offset.y;
		}

		private Vector3 cv1;
		private Vector3 cv2;
		private void DisplayDefaultLR(float l, float r) {
			textL.localPosition = Vector3.SmoothDamp(textL.localPosition, new Vector3(1, l, 9), ref cv1, 0.15f);
			textR.localPosition = Vector3.SmoothDamp(textR.localPosition, new Vector3(-9, r, -1), ref cv2, 0.15f);
		}
		private void DisplayLanguageSelection(bool b) {
			
		}

		private void EnableSelection(bool b) {
			sectionSelector.gameObject.SetActive(b);
		}

		public static CollideHitObject RayCastObject() {
			Ray ray = Game.Instance.mainCamera.ScreenPointToRay(Input.mousePosition);
			if(Physics.Raycast(ray, out RaycastHit hit, int.MaxValue, ~LayerMask.GetMask("UI", "EasterEggs"))) {
				return hit.transform.GetComponent<CollideHitObject>();
			} else {
				return null;
			}
		}

		public void SwapPages(Page to) {
			if(swapCoroutine != null) {
				return;
			}
			swapCoroutine = StartCoroutine(SwapPagesAsync(this.currentPage, to));
		}
		private IEnumerator SwapPagesAsync(Page from, Page to) {
			if(from != null) {
				yield return StartCoroutine(AwayAsync(from.GetList<Transform>()));
				from.SetActive(false);
			}
			if(to != null) {
				this.currentPage = to;
				to.SetActive(true);
				yield return StartCoroutine(StartDroppingAsync(1.5f, to.GetList<Transform>()));
			} else {
				this.currentPage = null;
			}
			this.swapCoroutine = null;
			//Debug.Log("Done");
		}

		private static float initialHeight = 14;
		public static IEnumerator StartDroppingAsync(float timeMultipiler, params Transform[] objs) {
			var infos = new List<(Transform, float)>();
			for(int i = 0; i < objs.Length; i++) {
				if(!objs[i].gameObject.activeSelf) {
					continue;
				}
				objs[i].position = new Vector3(objs[i].position.x, initialHeight, objs[i].position.z);
				infos.Add((objs[i], i * timeMultipiler));
			}
			float time = 0;
			while(Mathf.Abs(objs[objs.Length - 1].position.y) > 0.01f) {
				foreach(var info in infos) {
					time += Time.deltaTime;
					if(time > info.Item2) {
						Transform t = info.Item1;
						t.position = Vector3.Lerp(t.position, new Vector3(t.position.x, 0, t.position.z), Time.deltaTime * 5);
					}
				}
				yield return null;
			}
			foreach(var o in objs) {
				o.position = new Vector3(o.position.x, 0, o.position.z);
			}
			starting = false;
			//side buttons show up
			//Debug.Log("End");
		}
		public static IEnumerator AwayAsync(params Transform[] objs) {
			while(objs[objs.Length - 1].position.y > -0.1f) {
				foreach(var obj in objs) {
					obj.position = Vector3.MoveTowards(obj.position, new Vector3(obj.position.x, -0.11f, obj.position.z), Time.deltaTime);
				}
				yield return null;
			}
			//Debug.Log("End");
		}
	}
}
