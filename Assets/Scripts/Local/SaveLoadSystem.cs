using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	public static class SaveLoadSystem {
		public static string url_levels = Application.persistentDataPath + "/CardsLevels.level";
		public static void SaveLevels() {
			BinaryFormatter formatter = new BinaryFormatter();
			FileStream stream = new FileStream(url_levels, FileMode.OpenOrCreate);
			formatter.Serialize(stream, Game.Instance.levels.ToArray());
			stream.Close();
		}


		public static Level[] LoadLevels() {
			Debug.Log(url_levels);
			Level[] levels = Array.Empty<Level>();

			BinaryFormatter formatter = new BinaryFormatter();

			if(File.Exists(url_levels)) {
				FileStream stream = new FileStream(url_levels, FileMode.Open);
				levels = formatter.Deserialize(stream) as Level[];
				stream.Close();
				Debug.Log("exist");
			} else {
				levels = new Level[] { Game.NewDefaultLevel("Default Level") };
				Game.Instance.levels = levels.ToList();
				SaveLevels();
			}
			return levels;
		}
	}
}
