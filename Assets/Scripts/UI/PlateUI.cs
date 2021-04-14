using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CARDS.UserInterface;

namespace CARDS {
	public class PlateUI: MonoBehaviour {
		public GameObject stateBarPrefab;
		public GameObject simpleBarPrefab;


		public List<StateBar> stateBars;
		private void Awake() {
			ClearStateBars();
		}

		public void ShowAll() {
			foreach(StateBar item in stateBars) {
				item.gameObject.SetActive(true);
			}
		}
		public void HideAll() {
			foreach(StateBar item in stateBars) {
				item.gameObject.SetActive(false);
			}
		}
		public void DestoryAll() {
			foreach(StateBar item in stateBars) {
				Destroy(item.gameObject);
			}
			stateBars.Clear();
		}

		public void AddNewStatebar(ActiveObject ao) {
			var nb = Instantiate(stateBarPrefab, transform).GetComponent<NormalBar>();
			nb.Initialize(ao);
			stateBars.Add(nb);
		}
		public void AddNewSimplebar(ActiveObject ao) {
			var sb = Instantiate(simpleBarPrefab, transform).GetComponent<SimpleBar>();
			sb.Initialize(ao);
			stateBars.Add(sb);
		}
		public void DeleteStateBar(ActiveObject ao) {
			foreach(StateBar item in stateBars) {
				if(item.ao == ao) {
					stateBars.Remove(item);
					Destroy(item.gameObject);
					return;
				}
			}
			//throw new Exception("NOT FOUND");
			Debug.LogError("NOT FOUND");
		}
		public void ClearStateBars() {
			foreach(var item in transform.GetComponentsInChildren<StateBar>(true)) {
				Destroy(item.gameObject);
			}
			stateBars.Clear();
		}
	}
}
