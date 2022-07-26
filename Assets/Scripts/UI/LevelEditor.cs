using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CARDS.UserInterface {
	public class LevelEditor: MonoBehaviour {
		public List<Level> levels => Game.Instance.levels;

		public bool activating;

		public Level currentLevel => Game.Instance.currentLevel;
		//public Image slider;
		public VerticalLayoutGroup group_L;
		public HorizontalLayoutGroup group_O;
		public GameObject levelEditorObjectsParent;

		public RectTransform levelSelectorSlider;
		public RectTransform levelSelectorBG;
		public RectTransform sliderBG;
		public Slider slider;

		public RectTransform objectSelectorBG;

		public RectTransform levelsSelectionParent;
		public GameObject singleLevelSelection;
		public List<SingleLevelSelection> levelSelections;
		public SingleLevelSelection addLevelSelection;

		public RectTransform objectParent;
		public GameObject singleObjectSelection;
		public List<SingleObjectSelection> objectSelections;
		public ObjectProperty currentSelectedObject;

		public bool hasObjectSelected;

		public bool levelRenaming;

		public ModelSelector modelSelector;
		public OperationInfoManager operationInfoManager;

		public Button buttonClearAll;
		public Button buttonRenameLevel;

		public Plate currentPlacing;
		public int currentPlacingID;

		public TextMeshProUGUI lm;
		public TextMeshProUGUI rm;

		public WinConditionSection section1_wc;
		public WinConditionSection section2_wc;
		public WinConditionSection section3_wc;
		public WinConditionSection section4_wc;

		public RectTransform winConditionSelection;

		public TextMeshProUGUI leftName;
		public TextMeshProUGUI rightNumber;

		public TextMeshProUGUI objectNameText;
		public TextMeshProUGUI objectDescriptionText;
		public TextMeshProUGUI objectsCountText;

		public TextMeshProUGUI levelInfoText;

		public GameModeInfoButton gameModeInfoButton;

		public void Active(bool b) {
			//parent control
			activating = b;
			levelEditorObjectsParent.SetActive(b);

			//if(!Application.isEditor) {
			if(b && Game.gameStarted) {
				Initialize();
			}
			//}

			//modelSelector.gameObject.SetActive(b);
			//if(currentPlacing != null) {
			//	currentPlacing.gameObject.SetActive(b);
			//}
		}
		private void Awake() {
			buttonClearAll.onClicked += () => {
				foreach(GridInfo item in currentLevel.plates) {
					SetCoord(item.Position, 0);
				}
				Game.BuildLevel(currentLevel, true);
				SaveLoadSystem.SaveLevels();
				currentLevel.lastModifiedTime = Date.Current;
				levelSelections.Find((s) => s.isSelected).UpdateLevelLastModifiedTime();
			};
			buttonRenameLevel.onClicked += () => {
				levelSelections.Find((l) => l.isSelected).StartRename();
				levelRenaming = true;
			};
		}
		private void Start() {
			//Clear();
			//Initialize();
		}

		private const float scrollSpeed = 1f;
		private float deltaMouseScroll => Input.GetAxis("Mouse ScrollWheel") * scrollSpeed;
		private float percentage_L;
		private float percentage_O;

		private void Update() {
			if(!activating) {
				return;
			}
			if(levelRenaming && Input.GetKeyDown(KeyCode.Return)) {
				CancelLevelRenaming(true);
			}

			LevelSliderFunction();

			ObjectSliderFunction();

			bool mouseOnWc = false;
			foreach(var item in new WinConditionSection[] { section1_wc, section2_wc, section3_wc, section4_wc }) {
				if(item.isMouseOn) {
					mouseOnWc = true;
					break;
				}
			}

			winConditionSelection.sizeDelta = new Vector2(winConditionSelection.sizeDelta.x, Mathf.Lerp(winConditionSelection.sizeDelta.y, mouseOnWc ? 220f : 50f, Time.deltaTime * 10));

			Vector2Int offset = new Vector2Int(Grid.width / 2, Grid.height / 2);

			//hasObjectSelected = false;

			if(hasObjectSelected) {
				lm.text = "Place";
				rm.text = "Deselect";
				modelSelector.gameObject.SetActive(true);
				modelSelector.EnableTop(false);
			} else {
				lm.text = "Select";
				rm.text = "Delete";
				Vector2Int coord = Game.GetMousePosition() + offset;
				if(Grid.nodes.ContainsKey(coord)) {
					modelSelector.gameObject.SetActive(true);
					modelSelector.EnableTop(true);
					//Debug.Log(coord);
					modelSelector.originalPos = currentLevel.GetPlate(coord).OccupiedOrigin - offset;
					int id = currentLevel.GetPlate(currentLevel.GetPlate(coord).OccupiedOrigin).id;
					GetOccupiedXYH(id, out int x, out int y, out int h);
					modelSelector.x = x;
					modelSelector.y = y;
					modelSelector.h = h;
					//modelSelector.Set();
				} else {
					modelSelector.gameObject.SetActive(false);
				}
			}

			if(currentPlacing != null) {
				Vector2Int coord = Game.GetMousePosition() + offset;
				if(Grid.nodes.ContainsKey(coord)) {
					currentPlacing.gameObject.SetActive(true);
					currentPlacing.transform.position = new Vector3(coord.x - offset.x, 0, coord.y - offset.y);
					//update model selector as well
					{
						modelSelector.originalPos = currentLevel.GetPlate(coord).OccupiedOrigin - offset;
						GetOccupiedXYH(currentPlacingID, out int x, out int y, out int h);
						modelSelector.x = x;
						modelSelector.y = y;
						modelSelector.h = h;
					}
					if(Input.GetMouseButtonDown(0)) {//left click
						CancelLevelRenaming(false);
						int id = currentLevel.GetPlate(coord).id;
						if(currentPlacingID != id) {
							RevertCoord(coord);
							if(id == -1) {
								id = 0;
							}
							GetOccupiedXYH(id, out int x, out int y, out int h);
							SetCoord(coord, currentPlacingID);
							Game.BuildLevel(currentLevel, true);
							currentLevel.lastModifiedTime = Date.Current;
							levelSelections.Find((s) => s.isSelected).UpdateLevelLastModifiedTime();
							SaveLoadSystem.SaveLevels();

							string dName = PrefabManager.GetObject(currentPlacingID).displayName;
							if(id <= 0) {
								operationInfoManager.AddInfo(new Color(0.7f, 0.7f, 0.7f, 0.5f), "Object Added: " + dName);
							} else {
								operationInfoManager.AddInfo(new Color(0f, 1f, 1, 0.5f), "Object Replaced: " + dName);
							}
							UpdateNumbers();
						}
					}
				} else {
					currentPlacing.gameObject.SetActive(false);
				}
			} else {
				if(Input.GetMouseButtonDown(0)) {
					Vector2Int coord = Game.GetMousePosition() + offset;
					if(Grid.nodes.ContainsKey(coord)) {
						int id = Grid.nodes[coord].ID;
						if(id > 0) {
							SelectObject(objectSelections.Find((o) => o.representID == id));
						}
					}
				}
			}
			if(Input.GetMouseButtonDown(1)) {//right click
				CancelLevelRenaming(false);
				if(hasObjectSelected) {
					DeselectObject();
				} else {
					Vector2Int coord = Game.GetMousePosition() + offset;
					if(Grid.nodes.ContainsKey(coord)) {
						GridInfo gi = currentLevel.GetPlate(coord);
						Vector2Int origin = gi.OccupiedOrigin;
						if(gi.id != 0) {
							//int originID = gi.id;
							RevertCoord(origin);
							SetCoord(origin, 0);
							Game.BuildLevel(currentLevel, true);
							currentLevel.lastModifiedTime = Date.Current;
							currentLevel.lastModifiedTime = Date.Current;
							SaveLoadSystem.SaveLevels();
							levelSelections.Find((s) => s.isSelected).UpdateLevelLastModifiedTime();
							int originalID = currentLevel.GetPlate(gi.OccupiedOrigin).id;
							operationInfoManager.AddInfo(new Color(1, 0, 0, 0.5f), "Object Removed: " + PrefabManager.GetObject(originalID).displayName);
							UpdateNumbers();
						}
					}
				}
			}
		}
		private void LevelSliderFunction() {
			float levelSelectorHeight = Screen.height + levelSelectorBG.sizeDelta.y;//already minus
			float wholeHeight = (levelSelections.Count + 1) * (100 + group_L.spacing);//add section

			float y = Mathf.Lerp(0, wholeHeight - levelSelectorHeight + group_L.spacing, percentage_L);
			if(UI.IsContact(levelSelectorBG)) {
				percentage_L = Mathf.Clamp(percentage_L -= deltaMouseScroll, 0f, 1f);
			}
			if(wholeHeight < levelSelectorHeight) {
				percentage_L = 0;
			}
			//slider.rectTransform.sizeDelta.y=

			levelsSelectionParent.anchoredPosition = new Vector2(0, Mathf.Lerp(levelsSelectionParent.anchoredPosition.y, y, Time.deltaTime * 10));

			slider.rectTransform.anchoredPosition = new Vector2(-10, -Mathf.Lerp(20, Screen.height + sliderBG.sizeDelta.y - slider.rectTransform.sizeDelta.y - 10, percentage_L));
		}
		private void ObjectSliderFunction() {
			float objectSelectorWidth = Screen.width + objectSelectorBG.sizeDelta.x;
			float wholeWith = objectSelections.Count * (140 + group_O.spacing);

			float x = Mathf.Lerp(-20, wholeWith - objectSelectorWidth + group_O.spacing, percentage_O);
			if(UI.IsContact(objectSelectorBG)) {
				percentage_O = Mathf.Clamp(percentage_O -= deltaMouseScroll, 0f, 1f);
			}
			if(wholeWith < objectSelectorWidth) {
				percentage_O = 0;
			}
			objectParent.anchoredPosition = new Vector2(Mathf.Lerp(objectParent.anchoredPosition.x, -x, Time.deltaTime * 10), 20);
		}

		public void CancelLevelRenaming(bool comfirm) {
			if(!levelRenaming) {
				return;
			}
			levelSelections.Find((l) => l.isSelected).FinishRename(comfirm);
			levelRenaming = false;
		}
		private Plate GetPointingPlate() {

			return null;
		}
		private void GetOccupiedXYH(int id, out int x, out int y, out int h) {
			Debug.Log(id);
			Debug.Log(PrefabManager.GetObject(id));
			Debug.Log(PrefabManager.GetObject(id).gameObject);
			Debug.Log(PrefabManager.GetObject(id).gameObject.GetComponent<Plate>());
			Plate plate = PrefabManager.GetObject(id).gameObject.GetComponent<Plate>();
			x = plate.occupiedX;
			y = plate.occupiedY;
			h = plate.height;
		}
		private void RevertCoord(Vector2Int coord) {
			GridInfo gi = currentLevel.GetPlate(coord);
			GridInfo plate = currentLevel.GetPlate(gi.OccupiedOrigin);
			int id = plate.id == -1 ? 0 : plate.id;
			GetOccupiedXYH(id, out int x, out int y, out int h);
			Vector2Int oo = gi.OccupiedOrigin;
			for(int i = 0; i < x; i++) {
				for(int j = 0; j < y; j++) {
					Vector2Int v = oo + new Vector2Int(i, j);
					SetCoord(v, 0);
				}
			}
		}

		private void SetCoord(Vector2Int coord, int targetID) {
			GetOccupiedXYH(targetID, out int x, out int y, out int h);
			for(int i = 0; i < x; i++) {
				for(int j = 0; j < y; j++) {
					Vector2Int v = coord + new Vector2Int(i, j);
					if(i == 0 && j == 0) {
						currentLevel.SetPlateID(coord, targetID);
						currentLevel.SetPlateOccupied(coord, coord);
						continue;
					}

					GridInfo gi = currentLevel.GetPlate(v);
					GetOccupiedXYH(gi.id == -1 ? 0 : gi.id, out int _x, out int _y, out int _h);
					if(_x > 1 || _y > 1) {//has occupying
						RevertCoord(v);
					}

					currentLevel.SetPlateID(v, -1);
					currentLevel.SetPlateOccupied(v, coord);
				}
			}

		}

		private void UpdatePlacingModel(int id) {
			if(currentPlacing != null) {
				Destroy(currentPlacing.gameObject);
			}
			if(id == -1) {
				currentPlacing = null;
				return;
			}

			GameObject g = Instantiate(PrefabManager.GetObject(id).gameObject, levelEditorObjectsParent.transform);
			currentPlacing = g.GetComponent<Plate>();
			currentPlacingID = id;
			//currentPlacing.id = id;
		}
		public void AddNewLevel() {
			CancelLevelRenaming(false);
			Level newLevel = Game.NewDefaultLevel("New Level " + levels.Count);

			levels.Add(newLevel);

			levelInfoText.text = "Levels : " + levels.Count;

			SingleLevelSelection sls = Instantiate(singleLevelSelection, levelsSelectionParent).GetComponent<SingleLevelSelection>();
			sls.presentLevel = newLevel;
			sls.text.text = newLevel.name;
			sls.levelEditor = this;
			levelSelections.Add(sls);

			if(levelSelections.Count <= 1) {
				SelectLevel(sls);
			}

			addLevelSelection.transform.SetAsLastSibling();
			currentLevel.lastModifiedTime = Date.Current;
			SaveLoadSystem.SaveLevels();
			sls.UpdateLevelLastModifiedTime();
		}
		public void RemoveLevel(Level level) {
			if(levels.Count <= 1) {
				UI.Instance.popupMessage.Play("Cannot Delete The Only Level", 2f, 0.15f, 2);
				return;
			}
			Debug.Log("Delete " + level.name);
			for(int i = 0; i < levelSelections.Count; i++) {
				if(levelSelections[i].presentLevel == level) {
					Destroy(levelSelections[i].gameObject);
					levelSelections.RemoveAt(i);
					break;
				}
			}
			for(int i = 0; i < levels.Count; i++) {
				if(levels[i] == level) {
					levels.RemoveAt(i);
					break;
				}
			}

			currentLevel.lastModifiedTime = Date.Current;
			SaveLoadSystem.SaveLevels();

			SingleLevelSelection sls = null;
			foreach(SingleLevelSelection item in levelSelections) {
				if(item.presentLevel == levels[levels.Count - 1]) {
					sls = item;
				}
			}
			SelectLevel(sls);
			levelInfoText.text = "Levels : " + levels.Count;
			levelSelections.Find((s) => s.isSelected).UpdateLevelLastModifiedTime();
		}

		private int num_spawn;
		private int num_exit;
		private int num_enemy;
		private int num_obstacle;

		private void UpdateNumbers() {
			CheckNumbers(this.currentLevel, out num_spawn, out num_exit, out num_enemy, out num_obstacle);
			UpdateLeftInfo();
		}

		public void UpdateLeftInfo() {
			ValidType validType = CheckLevelValid(currentLevel);
			gameModeInfoButton.SetRequirement(currentLevel);

			string ColorText(bool valid, string content) {
				return "<color=" + (valid ? "#FFFFFF>" : "#FF0000>") + content + "</color>";
			}
			string CombineText(params string[] ss) {
				var bs = new bool[] {
					validType.spawn,
					validType.exit,
					validType.enemy,
					validType.obstacle,
				};
				string result = "";
				for(int i = 0; i < ss.Length; i++) {
					result += ColorText(bs[i], ss[i]);
					if(i != ss.Length - 1) {
						result += '\n';
					}
				}
				return result;
			}

			leftName.text = CombineText("Spawn Point", "Exit Point", "Enemy", "Obstacle");
			rightNumber.text = CombineText(num_spawn.ToString(), num_exit.ToString(), num_enemy.ToString(), num_obstacle.ToString());
			//< color =#ffffff>
		}

		public static void CheckNumbers(Level level, out int num_spawn, out int num_exit, out int num_enemy, out int num_obstacle) {
			num_spawn = 0;
			num_exit = 0;
			num_enemy = 0;
			num_obstacle = 0;
			foreach(GridInfo item in level.plates) {
				if(item.id >= PrefabManager.OBSTACLESSTARTID) {
					num_obstacle++;
				} else if(item.id == 1) {//spawn
					num_spawn++;
				} else if(item.id == 2) {//exit
					num_exit++;
				} else if(item.id >= PrefabManager.ENEMYSTARTID && item.id < PrefabManager.OBSTACLESSTARTID) {
					num_enemy++;
				}
			}
		}

		public static ValidType CheckLevelValid(Level level) {
			CheckNumbers(level, out int num_spawn, out int num_exit, out int num_enemy, out int num_obstacle);

			return level.winCondition.CheckRequirementValid(num_spawn, num_exit, num_enemy, num_obstacle);
		}

		public static bool IsLevelValid(Level level) {
			ValidType v = CheckLevelValid(level);
			return v.enemy && v.exit && v.obstacle && v.spawn;
		}
		private WinConditionSection[] Sections => new WinConditionSection[] { section2_wc, section3_wc, section4_wc };
		private void SelectSection(WinConditionSection sec) {
			foreach(WinConditionSection item in Sections) {
				item.isSelected = item == sec;
				item.left.enabled = item == sec;
			}
			section1_wc.title.text = sec.title.text;
			section1_wc.icon.sprite = sec.icon.sprite;
		}
		private void SetCurrentWinCondition() {
			if(currentLevel.winCondition is Annihilation) {
				SelectSection(section2_wc);
			} else if(currentLevel.winCondition is Evacuation) {
				SelectSection(section3_wc);
			} else if(currentLevel.winCondition is Survival) {
				SelectSection(section4_wc);
			} else {
				//throw new Exception(currentLevel.winCondition + " | win condition detected failed");
				Debug.LogError(currentLevel.winCondition + " | win condition detected failed");
			}
		}
		private void Initialize() {
			Debug.Log("Start Initialize LevelEditor");
			Clear();
			foreach(Level item in levels) {
				SingleLevelSelection sls = Instantiate(singleLevelSelection, levelsSelectionParent).GetComponent<SingleLevelSelection>();
				sls.presentLevel = item;
				sls.text.text = item.name;
				sls.levelEditor = this;
				levelSelections.Add(sls);
			}
			if(levelSelections.Count >= 1) {
				SelectLevel(levelSelections[0]);
			}
			addLevelSelection = Instantiate(singleLevelSelection, levelsSelectionParent).GetComponent<SingleLevelSelection>();
			addLevelSelection.functioningAsAdding = true;
			addLevelSelection.timeModifiedText.gameObject.SetActive(false);
			addLevelSelection.text.text = "+";
			addLevelSelection.levelEditor = this;
			addLevelSelection.transform.SetAsLastSibling();

			levelInfoText.text = "Levels : " + levels.Count;

			//Debug.Log(PrefabManager.Count());

			int i = 0;
			foreach(ObjectProperty item in PrefabManager.GetAll()) {
				SingleObjectSelection o = Instantiate(singleObjectSelection, objectParent).GetComponent<SingleObjectSelection>();
				o.property = item;
				o.levelEditor = this;
				o.SetSprite(o.property.sprite);
				objectSelections.Add(o);
				i++;
			}
			objectsCountText.text = i + " Objects";
			if(objectSelections.Count >= 1) {
				SelectObject(objectSelections[0]);
			}
			//os[0].isSelected = true;
			//currentSelectedObject = os[0].property;

			section1_wc.isMain = true;
			SetCurrentWinCondition();
			section2_wc.onClicked += (w) => {
				SelectSection(w);
				currentLevel.winCondition = new Annihilation();
				UpdateNumbers();
			};
			section3_wc.onClicked += (w) => {
				SelectSection(w);
				currentLevel.winCondition = new Evacuation();
				UpdateNumbers();
			};
			section4_wc.onClicked += (w) => {
				SelectSection(w);
				currentLevel.winCondition = new Survival();
				UpdateNumbers();
			};
		}
		public void SelectLevel(SingleLevelSelection sls) {
			//Debug.Log(currentLevel == null);
			if(!Level.IsLevelEmpty(currentLevel)) {
				if(!IsLevelValid(currentLevel)) {
					UI.Instance.popupMessage.Play("Please Fix Current Level Error", 2f, 0.1f, 2);
					return;
				}
			}
			CancelLevelRenaming(false);
			foreach(SingleLevelSelection item in levelSelections) {
				item.isSelected = item == sls;
				if(item.isSelected) {
					Game.Instance.currentLevel = item.presentLevel;
				}
			}
			Level level = sls.presentLevel;

			Game.BuildLevel(level, true);
			UpdateNumbers();
			SetCurrentWinCondition();
			//Debug.Log("Build Level In SelectLevel()");
		}
		public void SelectObject(SingleObjectSelection sos) {
			CancelLevelRenaming(false);
			if(sos.isSelected) {
				sos.isSelected = false;
				hasObjectSelected = false;
				UpdatePlacingModel(-1);
				return;
			}
			foreach(SingleObjectSelection item in objectSelections) {
				item.isSelected = item == sos;
				if(item.isSelected) {
					currentSelectedObject = item.property;
					objectNameText.text = item.property.displayName;
					GetOccupiedXYH(item.representID, out int x, out int y, out int h);
					objectDescriptionText.text = x + " X " + y + " X " + h + '\n' + item.property.description;
					UpdatePlacingModel(item.representID);
				}
			}
			hasObjectSelected = true;
		}
		public void DeselectObject() {
			CancelLevelRenaming(false);
			foreach(SingleObjectSelection item in objectSelections) {
				item.isSelected = false;
			}
			objectNameText.text = "No Selection";
			objectDescriptionText.text = "";
			UpdatePlacingModel(-1);
			currentSelectedObject = null;
			hasObjectSelected = false;
		}
		private void Clear() {
			levelSelections.Clear();
			objectSelections.Clear();
			for(int i = 0; i < levelsSelectionParent.childCount; i++) {
				Destroy(levelsSelectionParent.GetChild(i).gameObject);
			}
			for(int i = 0; i < objectParent.childCount; i++) {
				Destroy(objectParent.GetChild(i).gameObject);
			}
		}
		public bool IsMouseOnUI() {
			bool result = false;
			foreach(var item in objectSelections) {
				result |= item.isMouseOn;
				if(result) {
					break;
				}
			}
			foreach(var item in levelSelections) {
				result |= item.isMouseOn;
				if(result) {
					break;
				}
			}
			return result;
		}
	}
}
