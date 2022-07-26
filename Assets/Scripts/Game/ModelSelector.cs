using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using UnityEngine;

namespace CARDS {
	public class ModelSelector: MonoBehaviour {
		public Transform topF;
		public Transform topB;
		public Transform topL;
		public Transform topR;
		public Transform botF;
		public Transform botB;
		public Transform botL;
		public Transform botR;


		public Vector2Int originalPos;
		[Range(1, 10)]
		public int x = 1;
		[Range(1, 10)]
		public int y = 1;
		[Range(1, 3)]
		public int h = 1;

		[Range(0f, 1f)]
		public float offsetX = 0;
		[Range(0f, 1f)]
		public float offsetY = 0;

		private Vector3 offset => new Vector3(offsetX, 0, offsetY);

		public float speed = 10;

		private void Start() {

		}

		private void Update() {
			transform.position = new Vector3(originalPos.x, 0, originalPos.y);

			topB.localPosition = Vector3.Lerp(topB.localPosition, new Vector3(x, h, y) - Vector3.one + offset, Time.deltaTime * speed);
			topR.localPosition = Vector3.Lerp(topR.localPosition, new Vector3(x, h, 1) - Vector3.one + offset, Time.deltaTime * speed);
			botB.localPosition = Vector3.Lerp(botB.localPosition, new Vector3(x, 1, y) - Vector3.one + offset, Time.deltaTime * speed);
			botR.localPosition = Vector3.Lerp(botR.localPosition, new Vector3(x, 1, 1) - Vector3.one + offset, Time.deltaTime * speed);
			topL.localPosition = Vector3.Lerp(topL.localPosition, new Vector3(1, h, y) - Vector3.one + offset, Time.deltaTime * speed);
			botL.localPosition = Vector3.Lerp(botL.localPosition, new Vector3(1, 1, y) - Vector3.one + offset, Time.deltaTime * speed);
			topF.localPosition = Vector3.Lerp(topF.localPosition, new Vector3(1, h, 1) - Vector3.one + offset, Time.deltaTime * speed);
		}

		public void EnableTop(bool top) {
			topF.gameObject.gameObject.SetActive(top);
			topB.gameObject.gameObject.SetActive(top);
			topL.gameObject.gameObject.SetActive(top);
			topR.gameObject.gameObject.SetActive(top);
		}

		public void Set() {
			transform.position = new Vector3(originalPos.x, 0, originalPos.y);

			topB.localPosition = new Vector3(x, h, y) - Vector3.one + offset;
			topR.localPosition = new Vector3(x, h, 1) - Vector3.one + offset;
			botB.localPosition = new Vector3(x, 1, y) - Vector3.one + offset;
			botR.localPosition = new Vector3(x, 1, 1) - Vector3.one + offset;

			topL.localPosition = new Vector3(1, h, y) - Vector3.one + offset;
			botL.localPosition = new Vector3(1, 1, y) - Vector3.one + offset;

			topF.localPosition = new Vector3(1, h, 1) - Vector3.one + offset;

		}


		private void OnValidate() {
			Set();
		}
	}
}
