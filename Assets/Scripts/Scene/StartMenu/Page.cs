using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public abstract class Page: MonoBehaviour {
		public StartMenu startMenu;
		public bool isCurrentShowing => startMenu.currentPage == this;

		//[HideInInspector]
		public bool show;

		public MeshRenderer leftWall;
		public bool hasBackButton;

		public Action onAction;
		public Action offAction;
		public Action wallClickedAction;

		protected virtual void Awake() {
			//onAction += () => leftWall.material = startMenu.matClicked;
			//offAction += () => leftWall.material = startMenu.matNormal;
		}
		private float cv;
		protected virtual void Update() {
			if(leftWall != null) {
				leftWall.transform.position = new Vector3(leftWall.transform.position.x, Mathf.SmoothDamp(leftWall.transform.position.y, isCurrentShowing ? -1.5f : -8, ref cv, 0.2f), leftWall.transform.position.z);
			}
		}
		public abstract T[] GetList<T>() where T : UnityEngine.Object;
		public virtual void SetActive(bool b) {
			foreach(var item in GetList<Transform>()) {
				item.gameObject.SetActive(b);
			}
		}
	}
}
