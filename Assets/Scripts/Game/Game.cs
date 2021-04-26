using CARDS.CombinedKeysController;
using CARDS.Scene;
using CARDS.UserInterface;
using System;
using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static CARDS.CombinedKeysController.CombinedKeysController;
using Random = UnityEngine.Random;

namespace CARDS {
	public class Game: MonoBehaviour {
		public static Game Instance;

		public bool IsSelectingDeploySection;

		public static bool gameStarted;
		public static bool gameFinished;

		public List<Level> levels;
		public Level currentLevel;
		public WinCondition winCondition => currentLevel.winCondition;
		public static LanguageType CurrentLanguage => MultiLanguageSystem.CurrentLanguage;
		public static GameInfo info;

		public List<ActiveObject> activeObjects;
		public List<Plate> plates;

		public SceneSettingContoller sceneSetting;

		public StartMenu startMenu;
		public LevelEditor levelEditor;
		public InGameMenu inGameMenu;

		public Camera mainCamera;
		public GameObject defaultFloor;
		public Transform plateParent;
		public Transform activeObjectParent;
		public Transform pathfindingParent;

		public GameObject pathfindingGridPrefab;

		public PlayerModelShowCase playerModelShowCase;

		public Tank playerTankPrefab;

		public GameObject prefab_TerrorDroneGroup;
		public GameObject prefab_OffmapSmokeGroup;
		public GameObject prefab_MedicalSupportGroup;

		public Indicator indicator;

		public CardList defaultCardList;

		public static SingleMission deployMission;
		public static SingleMission gameMission;
		//public bool isEnemyTurn;

		public enum Turn {
			Player, Enemy
		}
		public Turn turn;

		private void Awake() {
			Instance = this;
			gameStarted = true;
			levels = SaveLoadSystem.LoadLevels().ToList();
			Card.Initialize();
		}
		private void Start() {
			Debug.Log(MultiLanguageSystem.FindString("Section Selection", LanguageType.Chinese));
		}

		public static Level NewDefaultLevel(string name) {
			Level level = new Level() {
				name = name,
				winCondition = new Evacuation(),
			};

			//level.plates = new Dictionary<V2, GridInfo>();
			level.plates = new List<GridInfo>();
			bool spawn = false;
			bool exit = false;
			for(int x = 0; x < 10; x++) {
				for(int y = 0; y < 10; y++) {
					int i = 0;
					int r = Random.Range(0, 100);
					if(r > 80) {
						i = PrefabManager.OBSTACLESSTARTID;
					} else if(r > 70) {
						if(!spawn) {
							i = 1;
							spawn = true;
						}
					} else if(r > 60) {
						if(!exit) {
							i = 2;
							exit = true;
						}
					}
					level.plates.Add(new GridInfo(i, new Vector2Int(x, y), new Vector2Int(x, y), true));
				}
			}
			if(!spawn) {
				level.plates[Random.Range(0, 50)].id = 1;
			}
			if(!exit) {
				level.plates[Random.Range(50, 100)].id = 2;
			}
			level.lastModifiedTime = Date.Current;
			return level;
		}
		public static void BackToMainMenu() {
			ClearLevel();
			Instance.sceneSetting.freeCamera = false;
			Instance.sceneSetting.SetMenuCurrent();

			UI.Instance.plateUI.DestoryAll();

			CardsManager.Instance.ClearCards();

			StartMenu.Instance.Initialize();
		}
		public static void StartLevel(Level level) {
			gameFinished = false;
			Instance.IsSelectingDeploySection = false;
			Instance.currentLevel = level;
			BuildLevel(level, false);
			UI.Instance.popupMessage.Play("Deploy Section", 2.5f);
			UI.Instance.showUpInGameHint = true;
			UI.Instance.inGameHintSection.generalSection.ShowNormalText();
			UI.Instance.missionListManager.height = 0;
			UI.Instance.missionListManager.Clear();
			info = new GameInfo(Time.time);
			Instance.StartCoroutine(WaitForDeployAsync(UI.Instance.popupMessage.GetCoroutine()));

			foreach(Card c in Instance.defaultCardList.cards) {
				c.upgraded = false;
			}
		}
		private static IEnumerator WaitForDeployAsync(Coroutine coroutine) {
			Instance.IsSelectingDeploySection = true;
			//yield return coroutine;
			yield return null;
			deployMission = UI.Instance.missionListManager.AddNewMission("Select Deploy Section");
		}

		public void SwitchTurn() {
			switch(turn) {
				case Turn.Player:
					turn = Turn.Enemy;
					break;
				case Turn.Enemy:
					turn = Turn.Player;
					break;
				default:
					throw new Exception("Turn Exception");
			}
		}
		public static Coroutine waitActionCoroutine;

		/// <summary>Only for Actions Test. Will Be Replaced Ssoon</summary>
		public static void AssignActions() {
			foreach(ActiveObject item in Instance.activeObjects) {
				//item.actions.Clear();
				if(item.GetComponent<Plate>() != null) {
					item.action = ActionType.Wait;
				} else {
					item.action = ActionType.Patrol;
				}
			}
		}
		public static void BuffAction() {
			for(int i = 0; i < Instance.activeObjects.Count; i++) {
				Instance.activeObjects[i].BuffAction();
			}
		}
		public static void ProceedActions() {
			//Debug.Log("Start Actions");
			//awat cards
			//CardsManager.awa
			if(IsEmptyActiveObjects(false)) {
				waitActionCoroutine = Instance.StartCoroutine(ShowEmptyAction(1));
				//Debug.Log("No ActiveObjects");
				return;
			}
			int i = 0;
			foreach(ActiveObject item in Instance.activeObjects) {
				item.Action(i++);
			}
			UI.Instance.showHalfContent = true;
			UI.Instance.SetHalfContentText("... Enemy Action ...");

			waitActionCoroutine = Instance.StartCoroutine(WaitActionsAsync());
		}
		public static IEnumerator ShowEmptyAction(float waitSeconds) {
			UI.Instance.showHalfContent = true;
			UI.Instance.SetHalfContentText("... No Enemies Left ...");
			yield return new WaitForSeconds(waitSeconds);
			UI.Instance.showHalfContent = false;
			UI.Instance.endTurnButton.isEnable = true;
			waitActionCoroutine = null;
		}

		public static IEnumerator WaitActionsAsync() {
			//Debug.Log("Start Waiting");
			yield return new WaitWhile(() => HasActiveObjectInAction());
			//Debug.Log("Stop Waiting");
			UI.Instance.showHalfContent = false;
			waitActionCoroutine = null;
		}
		public static bool IsEmptyActiveObjects(bool includePlayer) {
			Tank player = Player.Instance.tank;
			if(player == null) {

			}
			if(includePlayer) {

			} else {

			}
			return Instance.activeObjects.Count < 2;
		}

		public static void BuildLevel(Level level, bool editor) {
			Debug.Log("New Build Level");
			Grid.UpdateNodes(level);
			ClearLevel();

			List<IConnectable> cs = new List<IConnectable>();

			foreach(GridInfo item in level.plates) {
				int id = item.id;
				int x = item.x;
				int y = item.y;

				if(id == -1 || id == 0) {
					continue;
				}

				GameObject go = PrefabManager.GetObject(id).gameObject;
				var aop = go.GetComponent<ActiveObjectPlate>();
				IConnectable ic = null;
				if(aop != null && !editor) {
					ActiveObject ao;
					if(aop.activeObject != null) {
						ao = Instantiate(aop.activeObject, Instance.activeObjectParent).GetComponent<ActiveObject>();
					} else {
						ao = Instantiate(go, Instance.plateParent).GetComponent<ActiveObject>();
					}
					ao.Initialize(new Vector2Int(x, y), RandomDirection(), aop.health);
					ao.name = "Enemy Tank" + RandomString(5);
					Instance.activeObjects.Add(ao);
					ic = ao.GetComponent<IConnectable>();
				} else {
					Plate plate = Instantiate(go, Instance.plateParent).GetComponent<Plate>();
					plate.reference = Grid.nodes[new Vector2Int(x, y)];
					//plate.id = id;
					plate.transform.localPosition = new Vector3(x, 0, y) - new Vector3(Grid.width, 0, Grid.height) / 2;
					Instance.plates.Add(plate);
					ic = plate.GetComponent<IConnectable>();
				}
				if(ic != null) {
					ic.coord = new Vector2Int(x, y);
					cs.Add(ic);
				}
			}
			CalculateIConnectable(cs);
			AssignActions();
		}
		private static void CalculateIConnectable(List<IConnectable> cs) {
			foreach(var item in cs) {
				item.SetDX(false);
				item.SetDY(false);
				item.SetX(false);
				item.SetY(false);
			}
			foreach(var i in cs) {
				foreach(var j in cs) {
					if(i != j) {
						if(i.coord - j.coord == Vector2Int.right) {
							i.SetDX(true);
						} else if(i.coord - j.coord == Vector2Int.left) {
							i.SetX(true);
						} else if(i.coord - j.coord == Vector2Int.down) {
							i.SetY(true);
						} else if(i.coord - j.coord == Vector2Int.up) {
							i.SetDY(true);
						}
					}
				}
			}
		}
		private static Direction RandomDirection() {
			//int i = Random.Range(0, 8);
			switch(Random.Range(0, 8)) {
				case 0:
					return Direction.DX;
				case 1:
					return Direction.DXDY;
				case 2:
					return Direction.DY;
				case 3:
					return Direction.X;
				case 4:
					return Direction.XDY;
				case 5:
					return Direction.XY;
				case 6:
					return Direction.Y;
				case 7:
					return Direction.YDX;
				default:
					throw new Exception();
			}
		}

		public static void ClearLevel() {
			Instance.plates.Clear();
			for(int i = 0; i < Instance.plateParent.childCount; i++) {
				Destroy(Instance.plateParent.GetChild(i).gameObject);
			}

			Instance.activeObjects.Clear();
			for(int i = 0; i < Instance.activeObjectParent.childCount; i++) {
				Destroy(Instance.activeObjectParent.GetChild(i).gameObject);
			}
			if(Player.Instance != null) {
				Destroy(Player.Instance.tank.gameObject);
			}
		}


		private void Update() {
			if(Input.GetKeyDown(KeyCode.G)) {
				//UI.Instance.popupMessage.Play(RandomString(14), 4f);
				if(MultiLanguageSystem.CurrentLanguage == LanguageType.Chinese) {
					MultiLanguageSystem.CurrentLanguage = LanguageType.English;
				} else {
					MultiLanguageSystem.CurrentLanguage = LanguageType.Chinese;
				}
			}
			CalculateMousePosition();

			bool pmscEnable = false;
			if(IsSelectingDeploySection == true) {
				var v = GetMousePosition() + Grid.Offset<Vector2Int>();
				//Debug.Log(v);
				if(Grid.nodes.ContainsKey(v)) {
					//Debug.Log("yes");
					pmscEnable = true;
					Node n = Grid.nodes[v];
					playerModelShowCase.transform.position = new Vector3(n.coord.x, 0, n.coord.y) - Grid.Offset<Vector3>();
					GridInfo[] spawns = currentLevel.GetSpwanPoints();
					bool mouseInPoint = false;
					foreach(var item in spawns) {
						if(item.Position == v) {
							mouseInPoint = true;
							break;
						}
					}
					if(Input.GetMouseButtonDown(0) && mouseInPoint) {
						var t = Instantiate(playerTankPrefab).GetComponent<Tank>();
						t.transform.position = new Vector3(v.x, 0, v.y) - Grid.Offset<Vector3>();
						t.Initialize(v, Direction.DX, 999);
						t.gameObject.GetComponent<Player>().tank = t;
						t.name = "Player Tank";
						Instance.activeObjects.Add(t);
						UI.Instance.showUpInGameHint = false;
						deployMission.finished = true;
						CardsManager.Instance.Initialize(defaultCardList.cards);
						EnableSpawnPoints(false);
						IsSelectingDeploySection = false;
					}
					playerModelShowCase.onRightPoint = mouseInPoint;
				}
			}
			playerModelShowCase.gameObject.SetActive(pmscEnable);

			//if(isEnemyTurn) {

			//}

		}
		private void FixedUpdate() {
			//CombinedKeysController.Test();
		}

		public static void WinConditionCheck() {
			if(Instance.winCondition.CheckLose()) {

			}
			if(Instance.winCondition.CheckWin()) {

			}
		}

		public static void ClearAllActions() {
			//Active Objects
			foreach(ActiveObject item in Instance.activeObjects) {
				item.ClearCoroutine();
			}
			//Cards
			CardsManager.Instance.ClearCoroutine();
		}

		public const int WAITGAP = 20;
		public static void ActiveObjectAttack(ActiveObject ao, ActiveObject target, int delay = 0) {
			if(ao.coroutine_Attack == null) {
				ao.coroutine_Attack = ao.StartCoroutine(ActiveObjectAttackAsync(ao, target, delay));
			}
		}
		public static IEnumerator ActiveObjectAttackAsync(ActiveObject ao, ActiveObject target, int delay = 0) {
			for(int i = 0; i < delay * WAITGAP; i++) {
				yield return null;
			}
			if(target == null) {
				ao.StopCoroutine(ao.coroutine_Attack);
				ao.coroutine_Attack = null;
				//Debug.Log("Stop " + ao.name + " Attack Action");
				WinConditionCheck();
				yield break;
			}
			//Debug.Log(target == null);
			if(ao is Tank tank) {
				float yAngle = CardsManager.CalculateAngle(tank.transform, Player.Instance.transform.position);
				tank.TurretLookAt(yAngle);
				yield return new WaitUntil(() => tank.FinishTurretTurning());
			}
			//Debug.Log(target.health);
			target.TakeDamage(40);
			yield return new WaitForSeconds(0.5f);
			WinConditionCheck();
			ao.coroutine_Attack = null;
		}

		public static void ActiveObjectMove(ActiveObject ao, List<Node> path, int delay = 0) {
			if(ao.coroutine_Move == null) {
				ao.coroutine_Move = ao.StartCoroutine(ActiveObjectMoveAsync(ao, path, delay));
			}
		}
		public static IEnumerator ActiveObjectMoveAsync(ActiveObject ao, List<Node> path, int delay = 0, float aoMoveSpeed = 3) {
			for(int i = 0; i < delay * WAITGAP; i++) {
				yield return null;
			}
			if(Player.Instance.tank == ao) {
				UI.Instance.showHalfContent = true;
				UI.Instance.SetHalfContentText("... Moving ...");
			}
			foreach(Node n in path) {
				if(ao is Tank tank) {
					//Debug.Log(ao.pos + "\n" + n.coord);
					tank.direction = Tank.CalculateDirection(tank.pos, n.coord);
					while(Mathf.Abs(tank.mainBody.localEulerAngles.y - Tank.GetDirectionAngle(tank.direction)) >= 1) {
						//rotating in tank update
						//Debug.Log(tank.mainBody.localEulerAngles.y + "\n" + Tank.GetDirectionAngle(tank.direction));
						yield return null;
					}
				}

				Vector3 target = new Vector3(n.coord.x, 0, n.coord.y) - Grid.Offset<Vector3>();
				while(Vector3.Distance(ao.transform.position, target) >= 0.1f) {
					ao.transform.position = Vector3.MoveTowards(ao.transform.position, target, Time.deltaTime * aoMoveSpeed);
					yield return null;
				}
				ao.transform.position = target;
				ao.pos = n.coord;
			}
			//yield return null;
			if(Player.Instance.tank == ao) {
				Grid.ClearPreviousPath();
				UI.Instance.showHalfContent = false;
			}
			WinConditionCheck();
			ao.coroutine_Move = null;
		}

		public static bool HasActiveObjectInAction() {
			foreach(ActiveObject item in Instance.activeObjects) {
				if(item.coroutine_Move != null || item.coroutine_Attack != null) {
					return true;
				}
			}
			return false;
		}

		public static bool AbleToEndTurn() {
			//cards 
			//active objects

			return true;
		}

		public static ActiveObject GetActiveObject(Vector2Int coord) {
			foreach(ActiveObject item in Instance.activeObjects) {
				if(coord == item.pos) {
					return item;
				}
			}
			return null;
		}

		public static void DeleteSpawnPoints() {
			for(int i = 0; i < Instance.plates.Count; i++) {
				if(Instance.plates[i] is SpawnPoint) {
					Destroy(Instance.plates[i].gameObject);
					Instance.plates.RemoveAt(i);
				}
			}
		}
		public static void EnableSpawnPoints(bool b) {
			foreach(Plate item in Instance.plates) {
				if(item is SpawnPoint) {
					item.gameObject.SetActive(b);
				}
			}
		}
		public static Node GetExitPoint() {
			if(Instance.winCondition is Evacuation) {
				foreach(Node item in Grid.nodes.Values) {
					if(item.ID == 2) {
						return item;
					}
				}
			} else {
				Debug.LogError("Win Condition Error In Getting Exit Point");
			}
			return null;
		}

		public static void EnableLevelEditor(bool b) {

		}
		public static Vector2Int DEFAULTVECTOR2INT => new Vector2Int(-int.MaxValue, -int.MaxValue);
		private void CalculateMousePosition() {
			foreach(RaycastHit hit in Physics.RaycastAll(Instance.mainCamera.ScreenPointToRay(Input.mousePosition), int.MaxValue, ~LayerMask.GetMask("UI"))) {
				if(hit.collider.CompareTag("Ground")) {
					int x = Mathf.RoundToInt(hit.point.x);
					int y = Mathf.RoundToInt(hit.point.y);
					int z = Mathf.RoundToInt(hit.point.z);
					mousePosition = new Vector2Int(x, z);
					return;
				}
			}
			mousePosition = DEFAULTVECTOR2INT;
			return;
		}
		private static Vector2Int mousePosition;
		public static Vector2Int GetMousePosition() => mousePosition;

		//STATIC METHODS
		public static IEnumerable ShuffleArray(IEnumerable e) {
			//List<Card> c;
			//ICollection s;
			//Card[] cs;
			//cs.ToArray
			return e;
		}
		public static void ShuffleCards(ref List<Card> cards) {
			for(int i = 0; i < cards.Count; i++) {
				Card tmp = cards[i];
				int r = Random.Range(i, cards.Count);
				cards[i] = cards[r];
				cards[r] = tmp;
			}
		}
		public static Dictionary<Vector2Int, Node> ConvertToDiectionary(Node[] nodes) {
			var d = new Dictionary<Vector2Int, Node>();
			foreach(Node item in nodes) {
				d.Add(item.coord, item);
			}
			return d;
		}
		public static Vector3 V2Int2V3(Vector2Int v2i) {
			return V2Int2V3(v2i, 0f);
		}
		public static Vector3 V2Int2V3(Vector2Int v2i, float height) {
			return new Vector3(v2i.x, height, v2i.y);
		}
		public static string PrintHierarchy(Transform child) {
			string s = child.name + "/";
			while(child.parent != null) {
				s += child.parent.name + "/";
				child = child.parent;
			}
			return s;
		}
		public static string RandomString(int length) {
			string result = null;
			for(int i = 0; i < length; i++) {
				result += (char)Random.Range(33, 126);
			}
			return result;
		}
		public static Color RandomColor(float alpha = 1) {
			return new Color(Random.Range(0, 1f), Random.Range(0, 1f), Random.Range(0, 1f), alpha);
		}
		public static float Remapping(float input, float in_min, float in_max, float out_min, float out_max) {
			if(input < in_min) {
				input = in_min;
			} else if(input > in_max) {
				input = in_max;
			}
			return (input - in_min) * (out_max - out_min) / (in_max - in_min) + out_min;
		}

		public static Vector3 RandomOffset(float mx, float my, float mz) {
			return new Vector3(Random.Range(-1f, 1f) * mx, Random.Range(-1f, 1f) * my, Random.Range(-1f, 1f) * mz);
		}
		public static Vector3 MultiplyVectors(Vector3 v, Vector3 w) {
			v.x *= w.x;
			v.y *= w.y;
			v.z *= w.z;
			return v;
		}
		public static T[] Combine<T>(params object[] os) {
			List<T> result = new List<T>();
			foreach(object item in os) {
				if(item is T t) {
					result.Add(t);
				} else if(item is T[] ta) {
					foreach(T i in ta) {
						result.Add(i);
					}
				} else if(item is List<T> tl) {
					foreach(T i in tl) {
						result.Add(i);
					}
				} else {
					throw new Exception("T not found");
				}
			}
			return result.ToArray();
		}
		public static string TransTimeSecondIntToString(long second) {
			string str = "";
			try {
				long min = second % 3600 / 60;
				long sec = second % 60;
				if(min < 10) {
					str += "0" + min.ToString();
				} else {
					str += min.ToString();
				}
				str += ":";
				if(sec < 10) {
					str += "0" + sec.ToString();
				} else {
					str += sec.ToString();
				}
			} catch(Exception ex) {
				Debug.LogWarning("Catch:" + ex.Message);
			}
			return str;
		}
		public static string GetObjecHierarchy(Transform obj) {
			string s = obj.name + "/";
			if(obj.parent != null) {
				s += GetObjecHierarchy(obj.parent);
			}
			return s;
		}
		//public static string GetObjecHierarchy2(Transform obj) {
		//	if(obj.parent != null) {
		//		string s = GetObjecHierarchy2(obj.parent);
		//	}
		//	return obj.name;
		//}
	}

	public class GameInfo {
		public int enemyDestroyed = 0;
		public int fuelUsed = 0;
		public int milesGone = 0;
		public int healthLost = 0;
		public int damageDealt = 0;
		public int cardsUsed = 0;
		public int roundCount = 0;

		private float initiaTime;
		public GameInfo(float initiaTime) {
			this.initiaTime = initiaTime;
		}
		public float GetTimePassed() {
			return Time.time - initiaTime;
		}
		public string GetTimePassedString() {
			float o = GetTimePassed();
			long l = (long)o;
			string d = (o - l).ToString().Substring(2, 2);
			return Game.TransTimeSecondIntToString(l) + ":" + d;
		}
	}
}
