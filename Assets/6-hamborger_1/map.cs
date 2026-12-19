namespace Hamborger_Running{
	public class Map{
		public Item Objects;
		public float Max_X, Max_Y, Max_Z;
		public float Min_X, Min_Y, Min_Z;
		public int[] tiles = new int[36];
		public int tilesx = 6;
		public int tilesy = 6;
		public int tilesize = 10;

		public Map(){
			this.Max_X = this.tilesize*(this.tilesx - 1) - 6.5f;
			this.Max_Y = this.tilesize*(this.tilesy - 1) - 6.5f;
			this.Max_Z = 15f;
			this.Min_X = 6.5f;
			this.Min_Y = 6.5f;
			this.Min_Z = 0f;

			for(int y = 0; y < this.tilesy; y++){
				for(int x = 0; x < this.tilesx; x++){
					this.tiles[(y * tilesx) + x] = 0; // Empty

					if(x == 0 || y == 0){
						this.tiles[(y * tilesx) + x] = 1; // Wall
					}

					if(x == this.tilesx - 1 || y == this.tilesy - 1){
						this.tiles[(y * tilesx) + x] = 1; // Wall
					}
				}
			}
		}

		public bool collideWorldBorder_X(float tx, float tw){
			if(tx + tw > this.Max_X){ return true; }
			if(tx < this.Min_X){ return true; }

			return false;
		}

		public bool collideWorldBorder_Y(float ty, float th){
			if(ty + th > this.Max_Y){ return true; }
			if(ty < this.Min_Y){ return true; }

			return false;
		}

		public bool collideWorldBorder_Z(float tz, float td){
			if(tz + td > this.Max_Z){ return true; }
			if(tz < this.Min_Z){ return true; }

			return false;
		}

		public int WorldtoTileX(float tx){
			// Offset to have collision handled by world border
			return (int)(tx/tilesize) + 1;
		}

		public int WorldtoTileY(float ty){
			// Offset to have collision handled by world border
			return (int)(ty/tilesize) + 1;
		}
	}
}
