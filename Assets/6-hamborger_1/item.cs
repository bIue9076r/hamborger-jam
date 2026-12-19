using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Hamborger_Running{
	public class Item{
		public float x, y, z, w, h, d;
		public float va = 0;
		public Image img;
		public bool doCollide = true;

		public Item(float x, float y, float z, float w, float h, float d, Image img){
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
			this.h = h;
			this.d = d;

			this.img = img;
		}

		public Item(float x, float y, float z, float w, float h, float d){
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
			this.h = h;
			this.d = d;
		}

		public void setX(float x){
			this.x = x;
			return;
		}

		public void setY(float y){
			this.y = y;
			return;
		}

		public void setZ(float z){
			this.z = z;
			return;
		}

		public void setWidth(float w){
			this.w = w;
			return;
		}

		public void setHeight(float h){
			this.h = h;
			return;
		}

		public void setDepth(float d){
			this.d = d;
			return;
		}

		public float getX(){
			return this.x;
		}

		public float getY(){
			return this.y;
		}

		public float getZ(){
			return this.z;
		}

		public float getWidth(){
			return this.w;
		}

		public float getHeight(){
			return this.h;
		}

		public float getDepth(){
			return this.d;
		}


		public void setView(float ang){
			this.va = ang;
			return;
		}

		public float getView(){
			return this.va;
		}

		public bool collide(float tx, float ty, float tz, Item obj){
			if(
				((tx + this.w) >= obj.x) && (tx <= (obj.x + obj.w)) &&
				((ty + this.h) >= obj.y) && (ty <= (obj.y + obj.h)) &&
				((tz + this.d) >= obj.z) && (tz <= (obj.z + obj.d))){
				return true;
			}

			return false;
		}

		public bool collide(Item obj){
			if(
				((this.x + this.w) >= obj.x) && (this.x <= (obj.x + obj.w)) &&
				((this.y + this.h) >= obj.y) && (this.y <= (obj.y + obj.h)) &&
				((this.z + this.d) >= obj.z) && (this.z <= (obj.z + obj.d))){
				return true;
			}

			return false;
		}

		public bool rayCollide(float tx, float ty, float tz){
			if(
				(tx >= this.x) && (tx <= (this.x + this.w)) &&
				(ty >= this.y) && (ty <= (this.y + this.h)) &&
				(tz >= this.z) && (tz <= (this.z + this.d))){
				return true;
			}

			return false;
		}

		public void move(){
			// this.img.transform.position = new Vector3(this.x,this.y,0);
			return;
		}
	}
}
