using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Scene {
	public class SingleSlide: MonoBehaviour {
		public StartGame startGame;
		public int index;
		public string title;

		public Level presentLevel;

		public GameObject[] lettersGos;

		public CollideHitObject colObj;

		public bool free;
		public Vector3 pos;

		private void Update() {
			if(free) {
				transform.localPosition = Vector3.Lerp(transform.localPosition, pos, Time.deltaTime * 5);

			}
		}
		public void MoveUp() {
			pos.y += 1.25f;
			index--;
			CalculateCollider();
		}
		public void MoveDown() {
			pos.y -= 1.25f;
			index++;
			CalculateCollider();
		}

		public void Initialized() { //for animation
			transform.localPosition = new Vector3(3, -1 - index * 1.25f, 14);
			pos.x = 3;
			pos.y = -1 - index * 1.25f;
			pos.z = 0;
		}
		public void FadeOut() {//for animation
			pos.z = -0.5f;
			Destroy(this.gameObject, 1);
		}

		public void CalculateCollider() {
			colObj.originPosition = new Vector2Int(5 + index, 2);
			colObj.offset = new Vector2(-0.5f + 0.25f * index, 0);
		}

		public void SetLetters() {
			var gos = new List<GameObject>();
			ClearLetters();
			string s = (index + 1) + " " + title;
			for(int i = 0; i < Mathf.Min(s.Length, 11); i++) {
				GameObject prefab = LettersManager.GetLetter(s[i]);
				if(prefab == null) {
					continue;
				}
				GameObject go = Instantiate(prefab, transform);
				go.transform.localPosition = new Vector3(-i * 0.5f - 0.3f, -0.2f, 0.13f);
				go.transform.localRotation = Quaternion.identity;
				go.GetComponent<MeshRenderer>().material = startGame.textMaterial;
				gos.Add(go);
			}
			lettersGos = gos.ToArray();
		}
		private void ClearLetters() {
			foreach(GameObject item in lettersGos) {
				Destroy(item);
			}
		}
	}
}
