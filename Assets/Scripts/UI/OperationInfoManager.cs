using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CARDS.UserInterface {
	public class OperationInfoManager: MonoBehaviour {
		public GameObject prefab;
		public List<SingleOperationInfo> infos;

		public RectTransform rectTransform => transform as RectTransform;

		private void Start() {
			Clear();
		}

		public void AddInfo(Color color, string text) {
			SingleOperationInfo soi = Instantiate(prefab, this.transform).GetComponent<SingleOperationInfo>();
			soi.actualHeight = -110 * infos.Count - 10;
			soi.rectTransform.anchoredPosition = new Vector2(10, -rectTransform.sizeDelta.y - infos.Count * 10);
			soi.bg.color = color;
			soi.title.text = text;
			soi.manager = this;
			soi.time = 4;
			infos.Add(soi);
			if(infos.Count >= 6) {
				foreach(SingleOperationInfo item in infos) {
					item.time -= 1f;
				}
			}
		}
		public void RemoveInfo(SingleOperationInfo info) {
			info.actualHeight = 150;
			foreach(SingleOperationInfo item in infos) {
				item.actualHeight += 110;
			}
			infos.Remove(info);
			Destroy(info.gameObject, 2f);
		}
		public void Clear() {
			for(int i = 0; i < transform.childCount; i++) {
				Destroy(transform.GetChild(i).gameObject);
			}
		}
	}
}
