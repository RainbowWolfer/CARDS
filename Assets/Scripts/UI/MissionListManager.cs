using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CARDS.UserInterface {
	public class MissionListManager: MonoBehaviour {
		public List<SingleMission> missions;
		public GameObject singleMissionPrefab;

		public RectTransform rectTransform => transform as RectTransform;

		public float height = 0;//-300

		private void Awake() {
			Clear();
		}
		private float cv;
		private void Update() {
			if(Input.GetKeyDown(KeyCode.C)) {
				AddNewMission(Game.RandomString(20));
			}
			rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, Mathf.SmoothDamp(rectTransform.anchoredPosition.y, height, ref cv, 0.2f));
		}
		public SingleMission AddNewMission(string str) {
			var sm = Instantiate(singleMissionPrefab, transform).GetComponent<SingleMission>();
			sm.manager = this;
			sm.Play(str);
			missions.Add(sm);
			return sm;
		}
		public void Clear() {
			missions.Clear();
			for(int i = 0; i < transform.childCount; i++) {
				Destroy(transform.GetChild(i).gameObject);
			}
		}
	}
}
