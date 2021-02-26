using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public class Titles: Page {

		public CollideHitObject title;

		public CollideHitObject start;
		public CollideHitObject levelEditor;
		public CollideHitObject settings;
		public CollideHitObject credits;
		public CollideHitObject exit;

		public override T[] GetList<T>() {
			if(typeof(T) == typeof(Transform)) {
				return new Transform[] { start.transform, levelEditor.transform, settings.transform, credits.transform, exit.transform } as T[];
			} else if(typeof(T) == typeof(CollideHitObject)) {
				return new CollideHitObject[] { start, levelEditor, settings, credits, exit } as T[];
			} else {
				throw new Exception("Type T in GetLits is not found");
			}
		}
		public Transform[] GetListIncludeTitle() {
			return new Transform[] { title.transform, start.transform, levelEditor.transform, settings.transform, credits.transform, exit.transform };
		}

		protected override void Awake() {
			base.Awake();
			hasBackButton = false;
			start.clickedAction += () => {
				startMenu.SwapPages(startMenu.startGame);
			};
			levelEditor.clickedAction += () => {
				if(startMenu.swapCoroutine != null) {
					return;
				}
				startMenu.SwapPages(null);
				startMenu.titleShow = false;
				startMenu.showBackButton = true;
				Game.Instance.sceneSetting.SetEditorCurrent();
			};
			settings.clickedAction += () => {
				startMenu.SwapPages(startMenu.settings);
			};
			credits.clickedAction += () => {
				startMenu.SwapPages(startMenu.credits);
			};
			exit.clickedAction += () => {
				Application.Quit();
			};

			wallClickedAction += () => {
				Debug.Log("Wall Action");
			};
		}

		protected override void Update() {
			base.Update();
			//if(Input.GetKeyDown(KeyCode.W)) {
			//	StartCoroutine(startMenu.Away(GetList()));
			//} else if(Input.GetKeyDown(KeyCode.Q)) {
			//	StartCoroutine(startMenu.StartDropping(GetList()));
			//}
		}

	}
}
