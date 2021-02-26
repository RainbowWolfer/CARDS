using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	[RequireComponent(typeof(Collider))]
	public class CollideHitObject: MonoBehaviour {
		public string callBackMessage;
		public Action clickedAction;

		public Vector2Int originPosition;
		[Range(0, 10)]
		public int x;
		[Range(0, 10)]
		public int y;
		[Range(0, 10)]
		public int h = 1;

		public Vector2 offset;
		[Range(0, 1f)]
		public float offsetX;
		[Range(0, 1f)]
		public float offsetY;
		[Range(0, 1f)]
		public float offsetH;

		private MeshRenderer meshRenderer;
		public Material normalM;
		public Material clickedM;

		private void Awake() {
			meshRenderer = GetComponent<MeshRenderer>();
		}

		public void SetMaterialNormal() {
			if(meshRenderer != null) {
				//Debug.Log(meshRenderer.gameObject.name);
				meshRenderer.material = normalM;
			}
		}

		public void SetMaterialClicked() {
			if(meshRenderer != null) {
				meshRenderer.material = clickedM;
			}
		}

		//public List<Vector2Int> GetPositions() {
		//	var result = new List<Vector2Int>();
		//	for(int i = 0; i < x; i++) {
		//		for(int j = 0; j < y; j++) {
		//			result.Add(originPosition + new Vector2Int(i, j) - new Vector2Int(Grid.width, Grid.height) / 2);
		//		}
		//	}
		//	return result;
		//}

		private void OnDrawGizmosSelected() {
			for(int i = 0; i < x; i++) {
				for(int j = 0; j < y; j++) {
					for(int k = 0; k < h; k++) {
						Gizmos.DrawWireCube(new Vector3(originPosition.x + offset.x, k, originPosition.y + offset.y) + new Vector3(i, 0, j) - new Vector3(Grid.width, -1, Grid.height) / 2, Vector3.one - new Vector3(offsetX, offsetH, offsetY));
					}
				}
			}
		}
	}
}
