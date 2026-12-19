namespace Hamborger_Running{
	public class Rayhit{
		public float distance;
		public int tile;
		public Item item;
		public bool valid = false;

		public Rayhit(float d, int t){
			this.distance = d;
			this.tile = t;
		}

		public Rayhit(float d, Item i){
			this.distance = d;
			this.item = i;
		}

		public void setValid(bool val){
			this.valid = val;
		}
	}
}
