using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public class LettersManager: MonoBehaviour {
		public static LettersManager Instance;

		public GameObject[] all;

		public GameObject[] symbols;

		private void Awake() {
			Instance = this;
		}

		public static GameObject[] ConvertString(string s) {
			List<GameObject> result = new List<GameObject>();
			for(int i = 0; i < s.Length; i++) {
				result.Add(GetLetter(s[i]));
			}
			return result.ToArray();
		}

		public static GameObject GetLetter(char c) {
			switch(c) {
				case '0': return Instance.all[0];
				case '1': return Instance.all[1];
				case '2': return Instance.all[2];
				case '3': return Instance.all[3];
				case '4': return Instance.all[4];
				case '5': return Instance.all[5];
				case '6': return Instance.all[6];
				case '7': return Instance.all[7];
				case '8': return Instance.all[8];
				case '9': return Instance.all[9];

				case 'a': return Instance.all[10];
				case 'A': return Instance.all[10];
				case 'b': return Instance.all[11];
				case 'B': return Instance.all[11];
				case 'c': return Instance.all[12];
				case 'C': return Instance.all[12];
				case 'd': return Instance.all[13];
				case 'D': return Instance.all[13];
				case 'e': return Instance.all[14];
				case 'E': return Instance.all[14];
				case 'f': return Instance.all[15];
				case 'F': return Instance.all[15];
				case 'g': return Instance.all[16];
				case 'G': return Instance.all[16];
				case 'h': return Instance.all[17];
				case 'H': return Instance.all[17];
				case 'i': return Instance.all[18];
				case 'I': return Instance.all[18];
				case 'j': return Instance.all[19];
				case 'J': return Instance.all[19];
				case 'k': return Instance.all[20];
				case 'K': return Instance.all[20];
				case 'l': return Instance.all[21];
				case 'L': return Instance.all[21];
				case 'm': return Instance.all[22];
				case 'M': return Instance.all[22];
				case 'n': return Instance.all[23];
				case 'N': return Instance.all[23];
				case 'o': return Instance.all[24];
				case 'O': return Instance.all[24];
				case 'p': return Instance.all[25];
				case 'P': return Instance.all[25];
				case 'q': return Instance.all[26];
				case 'Q': return Instance.all[26];
				case 'r': return Instance.all[27];
				case 'R': return Instance.all[27];
				case 's': return Instance.all[28];
				case 'S': return Instance.all[28];
				case 't': return Instance.all[29];
				case 'T': return Instance.all[29];
				case 'u': return Instance.all[30];
				case 'U': return Instance.all[30];
				case 'v': return Instance.all[31];
				case 'V': return Instance.all[31];
				case 'w': return Instance.all[32];
				case 'W': return Instance.all[32];
				case 'x': return Instance.all[33];
				case 'X': return Instance.all[33];
				case 'y': return Instance.all[34];
				case 'Y': return Instance.all[34];
				case 'z': return Instance.all[35];
				case 'Z': return Instance.all[35];

				case ':': return Instance.symbols[0];

				case ' ': return null;
				default:
					Debug.LogWarning("unknown character");
					return null;
			}
		}
	}
}
