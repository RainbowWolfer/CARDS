using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CARDS {
	public class CameraShake: MonoBehaviour {
		public static CameraShake Instance;

		private static readonly Dictionary<string, CameraShake> instanceList = new Dictionary<string, CameraShake>();

		public Vector3 defaultPosInfluence = new Vector3(0.15f, 0.15f, 0.15f);
		public Vector3 defaultRotInfluence = new Vector3(1, 1, 1);
		public Vector3 restPositionOffset = new Vector3(0, 0, 0);
		public Vector3 restRotationOffset = new Vector3(0, 0, 0);

		private Vector3 posAddShake;
		private Vector3 rotAddShake;
		private readonly List<CameraShakeInstance> cameraShakeInstances = new List<CameraShakeInstance>();

		private void Awake() {
			Instance = this;
			instanceList.Add(gameObject.name, this);
		}

		private void Update() {
			posAddShake = Vector3.zero;
			rotAddShake = Vector3.zero;

			for(int i = 0; i < cameraShakeInstances.Count; i++) {
				if(i >= cameraShakeInstances.Count) {
					break;
				}

				CameraShakeInstance c = cameraShakeInstances[i];

				if(c.CurrentState == CameraShakeState.Inactive && c.deleteOnInactive) {
					cameraShakeInstances.RemoveAt(i);
					i--;
				} else if(c.CurrentState != CameraShakeState.Inactive) {
					posAddShake += Game.MultiplyVectors(c.UpdateShake(), c.positionInfluence);
					rotAddShake += Game.MultiplyVectors(c.UpdateShake(), c.rotationInfluence);
				}
			}

			transform.localPosition = posAddShake + restPositionOffset;
			transform.localEulerAngles = rotAddShake + restRotationOffset;
		}

		public static CameraShake GetInstance(string name) {

			if(instanceList.TryGetValue(name, out CameraShake c)) {
				return c;
			}

			Debug.LogError("CameraShake " + name + " not found!");

			return null;
		}
		public CameraShakeInstance Shake(CameraShakeInstance shake) {
			cameraShakeInstances.Add(shake);
			return shake;
		}
		public CameraShakeInstance ShakeOnce(float magnitude, float roughness, float fadeInTime, float fadeOutTime) {
			CameraShakeInstance shake = new CameraShakeInstance(magnitude, roughness, fadeInTime, fadeOutTime) {
				positionInfluence = defaultPosInfluence,
				rotationInfluence = defaultRotInfluence
			};
			cameraShakeInstances.Add(shake);

			return shake;
		}
		public CameraShakeInstance ShakeOnce(float magnitude, float roughness, float fadeInTime, float fadeOutTime, Vector3 posInfluence, Vector3 rotInfluence) {
			CameraShakeInstance shake = new CameraShakeInstance(magnitude, roughness, fadeInTime, fadeOutTime) {
				positionInfluence = posInfluence,
				rotationInfluence = rotInfluence
			};
			cameraShakeInstances.Add(shake);

			return shake;
		}
		public CameraShakeInstance StartShake(float magnitude, float roughness, float fadeInTime) {
			CameraShakeInstance shake = new CameraShakeInstance(magnitude, roughness) {
				positionInfluence = defaultPosInfluence,
				rotationInfluence = defaultRotInfluence
			};
			shake.StartFadeIn(fadeInTime);
			cameraShakeInstances.Add(shake);
			return shake;
		}
		public CameraShakeInstance StartShake(float magnitude, float roughness, float fadeInTime, Vector3 posInfluence, Vector3 rotInfluence) {
			CameraShakeInstance shake = new CameraShakeInstance(magnitude, roughness) {
				positionInfluence = posInfluence,
				rotationInfluence = rotInfluence
			};
			shake.StartFadeIn(fadeInTime);
			cameraShakeInstances.Add(shake);
			return shake;
		}
		public List<CameraShakeInstance> ShakeInstances { get { return new List<CameraShakeInstance>(cameraShakeInstances); } }

		private void OnDestroy() {
			instanceList.Remove(gameObject.name);
		}
	}
	public enum CameraShakeState { FadingIn, FadingOut, Sustained, Inactive }

	public class CameraShakeInstance {
		public float magnitude;
		public float roughness;
		public Vector3 positionInfluence;
		public Vector3 rotationInfluence;
		public bool deleteOnInactive = true;

		private float roughMod = 1;
		private float magnMod = 1;
		private float fadeOutDuration;
		private float fadeInDuration;
		private bool sustain;
		private float currentFadeTime;
		private float tick = 0;
		private Vector3 amt;

		public CameraShakeInstance(float magnitude, float roughness, float fadeInTime, float fadeOutTime) {
			this.magnitude = magnitude;
			fadeOutDuration = fadeOutTime;
			fadeInDuration = fadeInTime;
			this.roughness = roughness;
			if(fadeInTime > 0) {
				sustain = true;
				currentFadeTime = 0;
			} else {
				sustain = false;
				currentFadeTime = 1;
			}

			tick = Random.Range(-100, 100);
		}
		public CameraShakeInstance(float magnitude, float roughness) {
			this.magnitude = magnitude;
			this.roughness = roughness;
			sustain = true;

			tick = Random.Range(-100, 100);
		}

		public Vector3 UpdateShake() {
			amt.x = Mathf.PerlinNoise(tick, 0) - 0.5f;
			amt.y = Mathf.PerlinNoise(0, tick) - 0.5f;
			amt.z = Mathf.PerlinNoise(tick, tick) - 0.5f;

			if(fadeInDuration > 0 && sustain) {
				if(currentFadeTime < 1) {
					currentFadeTime += Time.deltaTime / fadeInDuration;
				} else if(fadeOutDuration > 0) {
					sustain = false;
				}
			}

			if(!sustain) {
				currentFadeTime -= Time.deltaTime / fadeOutDuration;
			}

			if(sustain) {
				tick += Time.deltaTime * roughness * roughMod;
			} else {
				tick += Time.deltaTime * roughness * roughMod * currentFadeTime;
			}

			return amt * magnitude * magnMod * currentFadeTime;
		}
		public void StartFadeOut(float fadeOutTime) {
			if(fadeOutTime == 0) {
				currentFadeTime = 0;
			}
			fadeOutDuration = fadeOutTime;
			fadeInDuration = 0;
			sustain = false;
		}
		public void StartFadeIn(float fadeInTime) {
			if(fadeInTime == 0) {
				currentFadeTime = 1;
			}
			fadeInDuration = fadeInTime;
			fadeOutDuration = 0;
			sustain = true;
		}
		public float scaleRoughness {
			get { return roughMod; }
			set { roughMod = value; }
		}
		public float scaleMagnitude {
			get { return magnMod; }
			set { magnMod = value; }
		}
		public float normalizedFadeTime { get { return currentFadeTime; } }

		private bool isShaking { get { return currentFadeTime > 0 || sustain; } }

		private bool isFadingOut { get { return !sustain && currentFadeTime > 0; } }

		private bool isFadingIn { get { return currentFadeTime < 1 && sustain && fadeInDuration > 0; } }

		public CameraShakeState CurrentState {
			get {
				if(isFadingIn) {
					return CameraShakeState.FadingIn;
				} else if(isFadingOut) {
					return CameraShakeState.FadingOut;
				} else if(isShaking) {
					return CameraShakeState.Sustained;
				} else {
					return CameraShakeState.Inactive;
				}
			}
		}
	}
	public static class CameraShakePresets {
		public static CameraShakeInstance Bump => new CameraShakeInstance(2.5f, 4, 0.1f, 0.75f) {
			positionInfluence = Vector3.one * 0.15f,
			rotationInfluence = Vector3.one
		};

		public static CameraShakeInstance Explosion => new CameraShakeInstance(5f, 10, 0, 1.5f) {
			positionInfluence = Vector3.one * 0.25f,
			rotationInfluence = new Vector3(4, 1, 1)
		};

		public static CameraShakeInstance Earthquake => new CameraShakeInstance(0.6f, 3.5f, 2f, 10f) {
			positionInfluence = Vector3.one * 0.25f,
			rotationInfluence = new Vector3(1, 1, 4)
		};

		public static CameraShakeInstance BadTrip => new CameraShakeInstance(10f, 0.15f, 5f, 10f) {
			positionInfluence = new Vector3(0, 0, 0.15f),
			rotationInfluence = new Vector3(2, 1, 4)
		};

		public static CameraShakeInstance HandheldCamera => new CameraShakeInstance(1f, 0.25f, 5f, 10f) {
			positionInfluence = Vector3.zero,
			rotationInfluence = new Vector3(1, 0.5f, 0.5f)
		};

		public static CameraShakeInstance Vibration => new CameraShakeInstance(0.4f, 20f, 2f, 2f) {
			positionInfluence = new Vector3(0, 0.15f, 0),
			rotationInfluence = new Vector3(1.25f, 0, 4)
		};

		public static CameraShakeInstance RoughDriving => new CameraShakeInstance(1, 2f, 1f, 1f) {
			positionInfluence = Vector3.zero,
			rotationInfluence = Vector3.one
		};
	}
}
