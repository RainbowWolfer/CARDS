using CARDS.Scene;
using CARDS.UserInterface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
//using UnityEngine.Rendering.HighDefinition;

namespace CARDS {
	/// <summary> Also for camera control </summary>
	public class SceneSettingContoller: MonoBehaviour {
		public static SceneSettingContoller Instance => Game.Instance.sceneSetting;
		public Transform sun;

		public Transform cameraPivot;
		public Camera mainCamera;
		public CameraShake cameraShake;

		public Volume volume;
		//private ChromaticAberration ca;
		//private 
		public float speedCA = 5;
		private float desiredCA;

		public StartMenu startMenu;
		public LevelEditor levelEditor;

		public InGameMenu inGameMenu;

		public SceneSettings s_Menu;
		public SceneSettings s_InGame;
		public SceneSettings s_Editor;
		public SceneSettings s_InGameMenu;

		public SceneSettings current { get; private set; }

		public bool freeCamera = false;

		public bool IsMenu => current == s_Menu;
		public bool IsInGame => current == s_InGame;
		public bool IsEditor => current == s_Editor;
		public bool IsInGameMenu => current == s_InGameMenu;

		private void Start() {
			SetMenuCurrent();
			//volume.profile.TryGet(out ca);
		}

		public float time_trans = 0.5f;

		private Vector3 cv3;
		private float cv4;
		private Vector3 cv5;
		private float cv6;

		private void Update() {
			if(freeCamera) {
				mainCamera.transform.position = Vector3.SmoothDamp(mainCamera.transform.position, desiredPos, ref cv3, time_trans);
				mainCamera.orthographicSize = Mathf.SmoothDamp(mainCamera.orthographicSize, desiredSize, ref cv4, time_trans);
				var hits = Physics.RaycastAll(mainCamera.transform.position, mainCamera.transform.forward, int.MaxValue, ~LayerMask.GetMask("UI"));
				foreach(RaycastHit item in hits) {
					if(item.collider.CompareTag("Ground")) {
						desiredPos = localpos - item.point + mainCamera.transform.position;
						break;
					}
				}
			} else if(current != null) {
				sun.rotation = Quaternion.Lerp(sun.rotation, Quaternion.Euler(current.sunRotation), Time.deltaTime);

				mainCamera.transform.localRotation = Quaternion.Lerp(mainCamera.transform.localRotation, Quaternion.Euler(current.cameraRotation), Time.deltaTime);

				mainCamera.transform.localPosition = Vector3.SmoothDamp(mainCamera.transform.localPosition, current.cameraPosition, ref cv5, time_trans);

				mainCamera.orthographicSize = Mathf.SmoothDamp(mainCamera.orthographicSize, current.cameraSize, ref cv6, time_trans);
			}
			cameraPivot.localRotation = Quaternion.Euler(
				Mathf.SmoothDampAngle(cameraPivot.localEulerAngles.x, -pivotXZ, ref cv1, 0.2f),
				Mathf.SmoothDampAngle(cameraPivot.localEulerAngles.y, pivotRotY + 45, ref cv2, 0.2f),
			0);
			//ca.intensity.value = Mathf.Lerp(ca.intensity.value, desiredCA, Time.deltaTime * speedCA);
		}

		private float cv1;
		private float cv2;
		[SerializeField]
		private float pivotRotY;
		[SerializeField]
		private float pivotXZ;

		public static void ResetPivot() {
			Instance.pivotRotY = 0;
			Instance.pivotXZ = 0;
		}
		public static void CameraPivotGoLeft() {
			Instance.pivotRotY += 90;
		}
		public static void CameraPivotGoRight() {
			Instance.pivotRotY -= 90;
		}
		public static void CameraPivotGoUp() {
			Instance.pivotXZ = 30;
		}
		public static void CameraPivotGoDown() {
			Instance.pivotXZ = 0;
		}


		public static Coroutine cameraShakeCoroutine;

		public static void CameraShake() {
			if(cameraShakeCoroutine != null) {
				Instance.StopCoroutine(cameraShakeCoroutine);
			}
			cameraShakeCoroutine = Instance.StartCoroutine(CameraShakeAsync());
		}
		private static IEnumerator CameraShakeAsync() {
			Instance.cameraShake.defaultPosInfluence = new Vector3(0.15f, 0.15f, 0.15f);
			Instance.cameraShake.defaultRotInfluence = new Vector3(1, 1, 1);
			Instance.cameraShake.ShakeOnce(2f, 10f, 0, 1f);

			Instance.desiredCA = 0.4f;
			Instance.speedCA = 5;
			yield return new WaitForSeconds(0.4f);
			Instance.desiredCA = 0.02f;
			Instance.speedCA = 3;

		}

		[SerializeField]
		private Vector3 desiredPos;
		[SerializeField]
		private float desiredSize = 5;
		private Vector3 localpos;
		public void LookAt(Vector3 pos) {
			localpos = pos;
		}
		//public void LookAt(Vector3 pos) {
		//	var hits = Physics.RaycastAll(mainCamera.transform.position, mainCamera.transform.forward, int.MaxValue, ~LayerMask.GetMask("UI"));
		//	foreach(RaycastHit item in hits) {
		//		if(item.collider.CompareTag("Ground")) {
		//			desiredPos = pos - item.point + mainCamera.transform.position;
		//			return;
		//		}
		//	}
		//}
		public void SetCameraOrthographicSize(float size) {
			this.desiredSize = size;
		}

		public void InstantUpdate() {
			sun.rotation = Quaternion.Euler(current.sunRotation);
			mainCamera.transform.localRotation = Quaternion.Euler(current.cameraRotation);
			mainCamera.transform.localPosition = current.cameraPosition;
			mainCamera.orthographicSize = current.cameraSize;
		}
		//public void SetCurrentNull() {
		//	current = null;
		//}
		public void SetMenuCurrent() {
			current = s_Menu;
			//index = 1;
			levelEditor.Active(false);
			startMenu.Active(true);
			inGameMenu.Active(false);
			startMenu.backButton.gameObject.SetActive(true);
		}
		public void SetInGameCurrent() {
			current = s_InGame;
			//index = 2;
			levelEditor.Active(false);
			startMenu.Active(false);
			inGameMenu.Active(true);
			startMenu.backButton.gameObject.SetActive(false);
		}
		public void SetEditorCurrent() {
			current = s_Editor;
			//index = 3;
			levelEditor.Active(true);
			startMenu.Active(false);
			inGameMenu.Active(false);
			startMenu.backButton.gameObject.SetActive(true);
		}
		public void SetInGameMenuCurrent() {
			current = s_InGameMenu;
			//levelEditor.Active(false);
			//startMenu.Active(false);
			//inGameMenu.Active(true);
			//startMenu.backButton.gameObject.SetActive(false);
		}

		public void Set(SceneSettings ss) {
			ss.cameraPosition = mainCamera.transform.localPosition;
			ss.cameraRotation = mainCamera.transform.localEulerAngles;
			ss.cameraSize = mainCamera.orthographicSize;

			ss.sunRotation = sun.eulerAngles;
		}
	}

	[Serializable]
	public class SceneSettings {
		public Vector3 sunRotation;
		public Vector3 cameraPosition;
		public Vector3 cameraRotation;
		public float cameraSize;
	}
}
