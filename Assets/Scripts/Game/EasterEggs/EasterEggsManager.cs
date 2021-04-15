using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static CARDS.Games.CombinedKeysController.CombinedKeysController;
using Random = UnityEngine.Random;

namespace CARDS {
	public class EasterEggsManager: MonoBehaviour {
		public static EasterEggsManager Instance;

		public Transform[] shootAngles;

		public PhysicMaterial bouncy;
		public Material red;

		public GameObject model1;

		private void Awake() {
			Instance = this;
		}
		private void Start() {
			StartListening();
			KeysResult r = Register("RainbowWolfer");
			StartCoroutine(WaitInput(r));
		}

		private IEnumerator WaitInput(KeysResult r) {
			while(true) {
				if(r.CompleteOnce()) {
					StartCoroutine(RW_Action(r));
				}
				yield return null;
			}
		}
		private IEnumerator RW_Action(KeysResult r) {
			string text = "RainbowWolfer AND Forcing Smile";
			foreach(GameObject item in LettersManager.ConvertString(text)) {
				if(item == null) {
					continue;
				}
				Transform t = Instantiate(item, transform).transform;
				t.localScale = Vector3.one * 2;
				Transform angle = GetRandomShootAngle();
				t.position = angle.position;
				t.rotation = angle.rotation;

				t.GetComponent<MeshRenderer>().material = red;

				var col = t.gameObject.AddComponent<MeshCollider>();
				col.convex = true;
				col.sharedMesh = t.GetComponent<MeshFilter>().mesh;
				col.material = bouncy;

				var rb = t.gameObject.AddComponent<Rigidbody>();
				rb.mass = 20;
				rb.drag = 1;
				rb.angularDrag = 1;
				rb.AddForce((t.forward + t.right * Random.Range(-0.1f, 0.1f) + t.up * Random.Range(-0.1f, 0.1f)) * Random.Range(400, 600), ForceMode.Impulse);

				StartCoroutine(DestoryIE(t.gameObject));

				yield return new WaitForSeconds(0.3f);
			}
			yield return new WaitForSeconds(2);
			r.ResetOnce();
		}

		public static void New() {
			Transform t = GetRandomShootAngle();
			GameObject go = Instantiate(Instance.model1, t.position, t.rotation, Instance.transform);
			go.GetComponent<Rigidbody>().AddForce(go.transform.forward * 300, ForceMode.Impulse);
			Instance.StartCoroutine(DestoryIE(go));
		}

		private static Transform GetRandomShootAngle() {
			return Instance.shootAngles[Random.Range(0, Instance.shootAngles.Length)];
		}
		private static IEnumerator DestoryIE(GameObject go, int delay = 10) {
			yield return new WaitForSeconds(delay);
			go.GetComponent<Rigidbody>().isKinematic = true;

			Transform t = go.transform;
			while(t.localScale != Vector3.one * 1.2f) {
				t.localScale = Vector3.MoveTowards(t.localScale, Vector3.one * 1.2f, Time.deltaTime * 4);
				yield return null;
			}
			yield return null;
			yield return null;
			while(t.localScale != Vector3.zero) {
				t.localScale = Vector3.MoveTowards(t.localScale, Vector3.zero, Time.deltaTime * 6);
				yield return null;
			}
			Destroy(go);
		}

	}
}
