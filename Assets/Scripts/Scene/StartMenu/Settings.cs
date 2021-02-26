using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace CARDS.Scene {
	public class Settings: Page {
		[Range(0, 5)]
		public int masterVolume;
		[Range(0, 5)]
		public int effectVolume;
		[Range(0, 5)]
		public int musicVolume;

		private void SetValue(ref int source, int target) {
			if(target > 5 || target < 0) {
				throw new Exception("target number out of range");
			}
			source = target;
			SetEachProperty(SettingType.Audio);
			SetEachProperty(SettingType.Graphics);
		}

		public bool vsyncEnabled;

		public SettingType current;
		public Coroutine swapCoroutine;

		public CollideHitObject settings;
		public CollideHitObject audioBtn;
		public CollideHitObject graphicsBtn;

		#region Audio Section
		public GameObject audioParent;

		public CollideHitObject au_master;
		public CollideHitObject au_r1_1;
		public CollideHitObject au_r1_2;
		public CollideHitObject au_r1_3;
		public CollideHitObject au_r1_4;
		public CollideHitObject au_r1_5;
		public Transform[] au_r1s => new Transform[] { au_r1_1.transform, au_r1_2.transform, au_r1_3.transform, au_r1_4.transform, au_r1_5.transform };

		public CollideHitObject au_effect;
		public CollideHitObject au_r2_1;
		public CollideHitObject au_r2_2;
		public CollideHitObject au_r2_3;
		public CollideHitObject au_r2_4;
		public CollideHitObject au_r2_5;
		public Transform[] au_r2s => new Transform[] { au_r2_1.transform, au_r2_2.transform, au_r2_3.transform, au_r2_4.transform, au_r2_5.transform };

		public CollideHitObject au_music;
		public CollideHitObject au_r3_1;
		public CollideHitObject au_r3_2;
		public CollideHitObject au_r3_3;
		public CollideHitObject au_r3_4;
		public CollideHitObject au_r3_5;
		public Transform[] au_r3s => new Transform[] { au_r3_1.transform, au_r3_2.transform, au_r3_3.transform, au_r3_4.transform, au_r3_5.transform };

		public Transform[] audioObjects => new Transform[] { au_master.transform, au_r1_1.transform, au_r1_2.transform, au_r1_3.transform, au_r1_4.transform, au_r1_5.transform, au_effect.transform, au_r2_1.transform, au_r2_2.transform, au_r2_3.transform, au_r2_4.transform, au_r2_5.transform, au_music.transform, au_r3_1.transform, au_r3_2.transform, au_r3_3.transform, au_r3_4.transform, au_r3_5.transform };
		#endregion

		#region Graphics Section
		public GameObject graphicsParent;

		public CollideHitObject gr_vsync;
		public CollideHitObject gr_r1_yes;
		public CollideHitObject gr_r1_no;
		public Transform[] graphicsObjects => new Transform[] { gr_vsync.transform, gr_r1_yes.transform, gr_r1_no.transform };
		#endregion



		public override T[] GetList<T>() {
			if(typeof(T) == typeof(Transform)) {
				if(current == SettingType.Audio) {
					return new Transform[] { settings.transform, audioBtn.transform, graphicsBtn.transform, au_master.transform, au_r1_1.transform, au_r1_2.transform, au_r1_3.transform, au_r1_4.transform, au_r1_5.transform, au_effect.transform, au_r2_1.transform, au_r2_2.transform, au_r2_3.transform, au_r2_4.transform, au_r2_5.transform, au_music.transform, au_r3_1.transform, au_r3_2.transform, au_r3_3.transform, au_r3_4.transform, au_r3_5.transform } as T[];
				} else if(current == SettingType.Graphics) {
					return new Transform[] { settings.transform, audioBtn.transform, graphicsBtn.transform, gr_vsync.transform, gr_r1_yes.transform, gr_r1_no.transform } as T[];
				} else {
					throw new Exception("Type not found");
				}
			} else if(typeof(T) == typeof(CollideHitObject)) {
				if(current == SettingType.Audio) {
					return new CollideHitObject[] { settings, audioBtn, graphicsBtn, au_master, au_r1_1, au_r1_2, au_r1_3, au_r1_4, au_r1_5, au_effect, au_r2_1, au_r2_2, au_r2_3, au_r2_4, au_r2_5, au_music, au_r3_1, au_r3_2, au_r3_3, au_r3_4, au_r3_5 } as T[];
				} else if(current == SettingType.Graphics) {
					return new CollideHitObject[] { settings, audioBtn, graphicsBtn, gr_vsync, gr_r1_yes, gr_r1_no } as T[];
				} else {
					throw new Exception("Type not found");
				}
			} else {
				throw new Exception("Type T in GetLits is not found");
			}
		}

		protected override void Awake() {
			base.Awake();
			hasBackButton = true;

			audioBtn.clickedAction += () => {
				Debug.Log("Audio Button");
				SwapSection(SettingType.Audio);
			};

			graphicsBtn.clickedAction += () => {
				Debug.Log("graphics Button");
				SwapSection(SettingType.Graphics);
			};

			au_master.clickedAction += () => {
				SetValue(ref masterVolume, 0);
			};
			au_effect.clickedAction += () => {
				SetValue(ref effectVolume, 0);
			};
			au_music.clickedAction += () => {
				SetValue(ref musicVolume, 0);
			};
			gr_vsync.clickedAction += () => {

			};

			au_r1_1.clickedAction += () => {
				SetValue(ref masterVolume, 1);
			};
			au_r1_2.clickedAction += () => {
				SetValue(ref masterVolume, 2);
			};
			au_r1_3.clickedAction += () => {
				SetValue(ref masterVolume, 3);
			};
			au_r1_4.clickedAction += () => {
				SetValue(ref masterVolume, 4);
			};
			au_r1_5.clickedAction += () => {
				SetValue(ref masterVolume, 5);
			};

			au_r2_1.clickedAction += () => {
				SetValue(ref effectVolume, 1);
			};
			au_r2_2.clickedAction += () => {
				SetValue(ref effectVolume, 2);
			};
			au_r2_3.clickedAction += () => {
				SetValue(ref effectVolume, 3);
			};
			au_r2_4.clickedAction += () => {
				SetValue(ref effectVolume, 4);
			};
			au_r2_5.clickedAction += () => {
				SetValue(ref effectVolume, 5);
			};

			au_r3_1.clickedAction += () => {
				SetValue(ref musicVolume, 1);
			};
			au_r3_2.clickedAction += () => {
				SetValue(ref musicVolume, 2);
			};
			au_r3_3.clickedAction += () => {
				SetValue(ref musicVolume, 3);
			};
			au_r3_4.clickedAction += () => {
				SetValue(ref musicVolume, 4);
			};
			au_r3_5.clickedAction += () => {
				SetValue(ref musicVolume, 5);
			};

		}
		private void SwapSection(SettingType type) {
			if(swapCoroutine != null) {
				return;
			}
			SetEachProperty(type);
			switch(type) {
				case SettingType.Audio:
					audioObjects.ToList().ForEach((o) => o.gameObject.SetActive(true));
					graphicsObjects.ToList().ForEach((o) => o.gameObject.SetActive(false));
					swapCoroutine = StartCoroutine(SwapSectionAsync(graphicsObjects, audioObjects));
					break;
				case SettingType.Graphics:
					audioObjects.ToList().ForEach((o) => o.gameObject.SetActive(false));
					graphicsObjects.ToList().ForEach((o) => o.gameObject.SetActive(true));
					swapCoroutine = StartCoroutine(SwapSectionAsync(audioObjects, graphicsObjects));
					break;
				default:
					throw new Exception("WTF");
			}
			this.current = type;
		}
		private void SetEachProperty(SettingType type) {
			void Set(Transform[] ts, int target) {
				for(int i = 0; i < 5; i++) {
					var v = ts[i].GetComponent<CollideHitObject>();
					if(i < target) {
						v.SetMaterialNormal();
					} else {
						v.SetMaterialClicked();
					}
				}
			}
			switch(type) {
				case SettingType.Audio:
					Set(au_r1s, masterVolume);
					Set(au_r2s, effectVolume);
					Set(au_r3s, musicVolume);
					break;
				case SettingType.Graphics:
					//vsyncEnabled
					break;
				default:
					throw new Exception("WTF");
			}
		}
		private IEnumerator SwapSectionAsync(Transform[] outs, Transform[] ins) {
			yield return StartCoroutine(StartMenu.AwayAsync(outs));
			yield return StartCoroutine(StartMenu.StartDroppingAsync(1f, ins));
			swapCoroutine = null;
		}

		public override void SetActive(bool b) {
			base.SetActive(b);
			if(b) {
				SetEachProperty(current);
			}
		}
	}
	public enum SettingType {
		Audio, Graphics
	}
}
