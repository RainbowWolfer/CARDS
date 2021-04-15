using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.Games.CombinedKeysController {
	public static class CombinedKeysController {
		public static Coroutine Current { get; private set; }

		public static bool IsListening { get; private set; }

		private static List<Keys> keys;

		public static void PrintAllKeys() {
			string result = "";
			foreach(Keys k in keys) {
				for(int i = 0; i < k.target.Count; i++) {
					result += k.target[i] + ":" + k.check[i] + " _ ";
				}
				result += '\n';
			}
			Debug.LogWarning(result);
		}

		public static void StartListening() {
			IsListening = true;
			keys = new List<Keys>();
			Current = Game.Instance.StartCoroutine(Start());
		}

		public static KeysResult Register(string content) {
			List<char> cs = new List<char>();
			foreach(char c in content) {
				cs.Add(c);
			}
			return Register(cs.ToArray());
		}
		public static KeysResult Register(params char[] cs) {
			for(int i = 0; i < cs.Length; i++) {
				cs[i] = char.ToLower(cs[i]);
			}
			var k = new Keys(cs.ToList());
			keys.Add(k);
			return new KeysResult(k);
		}

		private static IEnumerator Start() {
			while(IsListening) {
				if(Input.GetKeyDown(KeyCode.Tab)) {
					PrintAllKeys();
				}
				if(!string.IsNullOrEmpty(Input.inputString)) {
					char c = Input.inputString[0];
					//Debug.Log(c);
					foreach(Keys k in keys) {
						k.Receive(c);
					}
				}
				yield return null;
			}
		}
		public class KeysResult {
			private readonly Keys keys;
			public bool Complete() => keys.AllTrue();

			private bool once;

			public bool CompleteOnce() {
				if(Complete() && !once) {
					once = true;
					return true;
				}
				return false;
			}
			public void ResetOnce() {
				keys.ResetCheck();
				once = false;
			}

			public KeysResult(Keys k) {
				this.keys = k;
			}
		}
		public class Keys {
			//public List<(char, bool)> check;

			public List<char> target;
			public List<bool> check;

			public bool RepeatInput { get; private set; }

			public Keys(List<char> target, bool repeatInput = true) {
				this.target = target;
				this.RepeatInput = repeatInput;
				//check = (target.Select(item => false)).ToList();
				ResetCheck();
			}

			public bool Receive(char receive) {
				if(HasNoTrue()) {
					if(target[0] == receive) {
						check[0] = true;
					} else {
						ResetCheck();
					}
					return true;
				} else if(AllTrue()) {
					if(RepeatInput) {
						ResetCheck();
						if(receive == target[0]) {
							check[0] = true;
						}
					}
					return false;
				} else {
					for(int i = check.Count - 1; i >= 0; i--) {
						bool b = check[i];
						if(b) {
							if(target[i + 1] == receive) {
								check[i + 1] = true;
								break;
							} else {
								ResetCheck();
								if(receive == target[0]) {
									check[0] = true;
								}
							}
						}
					}
					return true;
				}
			}
			public void ResetCheck() {
				check = (from item in target select false).ToList();
			}
			private bool HasNoTrue() {
				bool result = true;
				foreach(bool b in check) {
					result &= !b;
				}
				return result;
			}
			public bool AllTrue() {
				bool result = true;
				foreach(bool b in check) {
					if(!b) {
						result = false;
						break;
					}
				}
				return result;
			}
		}
	}
}