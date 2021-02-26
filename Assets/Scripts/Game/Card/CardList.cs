using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS {
	[CreateAssetMenu(fileName = "Card List Name", menuName = "Cards/New Card List")]
	public class CardList: ScriptableObject {
		public string listName;
		public List<Card> cards;
	}
}
