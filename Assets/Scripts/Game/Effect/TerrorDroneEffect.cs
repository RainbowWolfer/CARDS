using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.VFX;
using Random = UnityEngine.Random;

namespace CARDS {
	public class TerrorDroneEffect: Effect {
		private List<Coroutine> coroutines;
		private List<ActiveObject> aos;

		public GameObject tdPrefab;
		public GameObject smokePrefab;

		//private List<GameObject> smokes;
		protected override void Start() {
			base.Start(); ;
		}
		protected override void Update() {
			base.Update();

			bool b = true;
			foreach(Coroutine item in coroutines) {
				b &= item == null;
			}
			if(b) {
				Destroy(this.gameObject);
			}
		}

		public void Initialize(Vector2Int pos, List<ActiveObject> effectAO) {
			this.aos = effectAO;
			coroutines = new List<Coroutine>();

			int index = 0;
			foreach(var item in effectAO) {
				GameObject g = Instantiate(tdPrefab, transform);
				Vector3 offset = Game.RandomOffset(0.5f, 0, 0.5f);
				g.transform.position = Game.V2Int2V3(pos) + offset;

				GameObject smoke = Instantiate(smokePrefab, transform);
				smoke.transform.position = g.transform.position;

				coroutines.Add(StartCoroutine(Animation(g, smoke, item.transform, item.pos - Grid.Offset<Vector2Int>(), index++)));
			}
		}
		private readonly float moveSpeed = 2f;
		private readonly float riseSpeed = 0.5f;
		private IEnumerator Animation(GameObject go, GameObject smoke, Transform parent, Vector2Int pos, int index) {

			go.transform.position -= Vector3.up * 0.5f;
			float rotateSpeed = Random.Range(20, 40);
			while(go.transform.position.y < 0) {
				go.transform.position += Vector3.up * riseSpeed * Time.deltaTime;
				go.transform.localEulerAngles += new Vector3(0, rotateSpeed, 0);
				yield return null;
			}
			go.transform.position = new Vector3(go.transform.position.x, 0, go.transform.position.z);

			smoke.GetComponent<VisualEffect>().Stop();

			Vector3 des = Game.V2Int2V3(pos);
			while(Vector3.Distance(go.transform.position, des) > 0.1f) {
				go.transform.position = Vector3.MoveTowards(go.transform.position, des, Time.deltaTime * moveSpeed);
				yield return null;
			}
			go.transform.position = des;
			Destroy(go);

			BuffObjectsManager.AddBuffObject(BuffObjectsManager.Instance.sparkle, parent, aos[index].buff, Game.RandomOffset(0.1f, 0, 0.1f) + new Vector3(0, 0.65f, 0));

			coroutines[index] = null;
		}

	}
}
