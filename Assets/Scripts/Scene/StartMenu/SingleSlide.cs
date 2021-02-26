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

		private void Start() {
			//SetLetters();
		}
		public void SetLetters() {
			var gos = new List<GameObject>();
			ClearLetters();
			string s = index + " " + title;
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
