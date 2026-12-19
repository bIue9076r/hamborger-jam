using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Hamborger_Running {
	public class running : MonoBehaviour {
		public TextMeshProUGUI DifficultyText;
		public TextMeshProUGUI UIText;
		public AnimationCurve SpacePressesNeeded;
		public string winText;
		public Canvas parent;

		public AudioClip loopSound;
		public AudioClip winSound;
		public AudioClip sfxSound;
		private AudioSource sfx;

		private Map map;
		private Item player;
		private Item bowl;
		private Item ingredient_1;
		private Item ingredient_2;
		private Item ingredient_3;

		private float timer = 15f;
		private float walkspeed = 30f;
		private float turnspeed = 1.5f;
		private int player_status = 0; // default
		private float player_status_t = 0.0f;
		private int rays = 100;
		private float viewangle = 15f;

		private Image[] IScreen;
		private Image Floor;
		private Image Ceiling;
		private TextMeshProUGUI newUitext;

		private Image IB, I1, I2, I3;
		private bool DB = true;
		private bool D1 = true;
		private bool D2 = true;
		private bool D3 = true;
		
		private Rayhit rayCast(Item plr, float ang){
			float dx = Mathf.Cos(ang);
			float dy = Mathf.Sin(ang);
			int tile = 0;
			Rayhit r = new Rayhit(-1,tile);
			r.valid = false;

			float x = plr.x + dx;
			float y = plr.y + dy;

			int maxsteps = 50;
			while(maxsteps != 0){
				int X = this.map.WorldtoTileX(x);
				int Y = this.map.WorldtoTileY(y);
				if(Y >= 0 && Y < this.map.tilesy && X >= 0 && X < this.map.tilesx){
					tile = this.map.tiles[(Y * this.map.tilesx) + X];
					if(!(tile == 0)){
						r.valid = true;
						r.tile = tile;
						r.distance = Mathf.Abs(y - plr.y)/Mathf.Abs(dy);
						break;
					}
				}else{
					tile = 0;
				}

				x = x + dx;
				y = y + dy;
				maxsteps--;
			}

			return r;
		}

		private Rayhit rayCastItem(Item plr, float ang){
			float dx = Mathf.Cos(ang);
			float dy = Mathf.Sin(ang);
			Item it = this.player;
			Rayhit r = new Rayhit(-1,it);

			float x = plr.x + dx;
			float y = plr.y + dy;

			int maxsteps = 50;
			while(maxsteps != 0){
				if(this.bowl.rayCollide(x,y,0)){
					it = this.bowl;
					r.item = it;
					r.valid = true;
					r.distance = Mathf.Abs(y - plr.y)/Mathf.Abs(dy);
					break;
				}

				if(D1){
					if(this.ingredient_1.rayCollide(x,y,0)){
						it = this.ingredient_1;
						r.item = it;
						r.valid = true;
						r.distance = Mathf.Abs(y - plr.y)/Mathf.Abs(dy);
						break;
					}
				}

				if(D2){
					if(this.ingredient_2.rayCollide(x,y,0)){
						it = this.ingredient_2;
						r.item = it;
						r.valid = true;
						r.distance = Mathf.Abs(y - plr.y)/Mathf.Abs(dy);
						break;
					}
				}

				if(D3){
					if(this.ingredient_3.rayCollide(x,y,0)){
						it = this.ingredient_3;
						r.item = it;
						r.valid = true;
						r.distance = Mathf.Abs(y - plr.y)/Mathf.Abs(dy);
						break;
					}
				}
				
				x = x + dx;
				y = y + dy;
				maxsteps--;
			}

			return r;
		}

		private void ScreenCast(bool newi){
			if(newi){
				GameObject newImageObject1 = new GameObject("floor");
				newImageObject1.transform.SetParent(parent.transform, false);
				Image newImage1 = newImageObject1.AddComponent<Image>();
				Floor = newImage1;

				GameObject newImageObject2 = new GameObject("ceiling");
				newImageObject2.transform.SetParent(parent.transform, false);
				Image newImage2 = newImageObject2.AddComponent<Image>();
				Ceiling = newImage2;
			}

			// Draw Floor and Ceiling
			float sizex = Screen.width;
			float sizey = Screen.height;
			Floor.color = new Color(0.478431372549f, 0.380392156863f, 0.23137254902f);
			Floor.rectTransform.sizeDelta = new Vector2(sizex, (sizey/2f));
			Floor.transform.position = new Vector3((sizex/2f),(sizey/4f),0);

			Ceiling.color = new Color(0.83137254902f, 0.749019607843f, 0.5215686274510f);
			Ceiling.rectTransform.sizeDelta = new Vector2(sizex, (sizey/2f));
			Ceiling.transform.position = new Vector3((sizex/2f),(3*sizey/4f),0);

			// Draw Walls and Items with Rays
			sizex = Screen.width/(float)rays;
			sizey = Screen.height;

			bool bowlDrawn = false;
			bool I1Drawn = false;
			bool I2Drawn = false;
			bool I3Drawn = false;
			for(int i = 0; i < rays; i++){
				float t = (viewangle*0.0174532925199f)*((-1.0f)*(1 - ((float)i/rays)) + (1.0f)*(((float)i/rays))) + player.va;

				// Walls
				Rayhit n = rayCast(player,t);
				if(newi){
					GameObject newImageObject = new GameObject("bar");
					newImageObject.transform.SetParent(parent.transform, false);
					Image newImage = newImageObject.AddComponent<Image>();
					IScreen[i] = newImage;
				}

				if(n.valid){
					float z = n.distance/50f;
					float sy = (sizey)*(1f-z) + 0.25f*(sizey)*(z);

					IScreen[i].color = new Color(1f - z, 0f, 0f);
         			IScreen[i].rectTransform.sizeDelta = new Vector2(sizex, sy);
					IScreen[i].transform.position = new Vector3((i * sizex) + (sizex/2f),(sizey/2f),0);
				}else{
					IScreen[i].color = new Color(0f, 0f, 0f);
         			IScreen[i].rectTransform.sizeDelta = new Vector2(sizex, 0.25f*(sizey));
					IScreen[i].transform.position = new Vector3((i * sizex) + (sizex/2f),(sizey/2f),0);
				}

				// Items
				Rayhit m = rayCastItem(player,t);
				if(!newi){
					if(m.valid){
						float z = m.distance/40f;
						float sx = (225f)*(1f-z) + (sizex)*(z);

						// Hide Items
						if(m.distance > 5f){
							if(m.item == bowl){
								if(!bowlDrawn){
									bowlDrawn = true;
									m.item.img.color = new Color(0f, 1f - z, 0f);
									m.item.img.rectTransform.sizeDelta = new Vector2(sx, sx);
									m.item.img.transform.position = new Vector3((i * sizex) + (sizex/2f),(sizey/2f),0);
								}
							}

							if(m.item == ingredient_1){
								if(!I1Drawn){
									I1Drawn = true;
									m.item.img.color = new Color(1f - z, 0f, 1f - z);
									m.item.img.rectTransform.sizeDelta = new Vector2(sx, sx);
									m.item.img.transform.position = new Vector3((i * sizex) + (sizex/2f),(sizey/2f),0);
								}
							}

							if(m.item == ingredient_2){
								if(!I2Drawn){
									I2Drawn = true;
									m.item.img.color = new Color(0f, 0f, 1f - z);
									m.item.img.rectTransform.sizeDelta = new Vector2(sx, sx);
									m.item.img.transform.position = new Vector3((i * sizex) + (sizex/2f),(sizey/2f),0);
								}
							}

							if(m.item == ingredient_3){
								if(!I3Drawn){
									I3Drawn = true;
									m.item.img.color = new Color(0f, 1f - z, 1f - z);
									m.item.img.rectTransform.sizeDelta = new Vector2(sx, sx);
									m.item.img.transform.position = new Vector3((i * sizex) + (sizex/2f),(sizey/2f),0);
								}
							}
						}else{
							m.item.img.rectTransform.sizeDelta = new Vector2(1, 1);
							m.item.img.transform.position = new Vector3(-10,-10,0);
						}
					}else{
						if(!bowlDrawn){
							bowl.img.rectTransform.sizeDelta = new Vector2(0, 0);
							bowl.img.transform.position = new Vector3(-10,-10,0);
						}
						if(!I1Drawn){
							ingredient_1.img.rectTransform.sizeDelta = new Vector2(0, 0);
							ingredient_1.img.transform.position = new Vector3(-10,-10,0);
						}
						if(!I2Drawn){
							ingredient_2.img.rectTransform.sizeDelta = new Vector2(0, 0);
							ingredient_2.img.transform.position = new Vector3(-10,-10,0);
						}
						if(!I3Drawn){
							ingredient_3.img.rectTransform.sizeDelta = new Vector2(0, 0);
							ingredient_3.img.transform.position = new Vector3(-10,-10,0);
						}
					}
				}
			}
		}

		private void LookPlayer(int direction){
			player.va = player.va + Mathf.Sign(direction)*turnspeed*Time.deltaTime;
			ScreenCast(false);
		}

		private void MovePlayer(int direction){
			float dx = Mathf.Cos(player.va) * walkspeed;
			float dy = Mathf.Sin(player.va) * walkspeed;

			float x = player.x + Mathf.Sign(direction)*dx*Time.deltaTime;
			float y = player.y + Mathf.Sign(direction)*dy*Time.deltaTime;

			if(map.collideWorldBorder_X(x,player.w)){
				x = player.x;
			}

			if(map.collideWorldBorder_Y(y,player.h)){
				y = player.y;
			}

			if(player.collide(ingredient_1)){
				if(D1){
					sfx.PlayOneShot(sfxSound);
				}
				D1 = false;
			}

			if(player.collide(ingredient_2)){
				if(D2){
					sfx.PlayOneShot(sfxSound);
				}
				D2 = false;
			}

			if(player.collide(ingredient_3)){
				if(D3){
					sfx.PlayOneShot(sfxSound);
				}
				D3 = false;
			}

			if(!D1 && !D2 && !D3){
				// if(player.collide(bowl)){
					DB = false;
				// }
			}

			player.x = x;
			player.y = y;
			ScreenCast(false);
		}

		private void Start(){
			// Play Song
			AudioSource loop = Managers.AudioManager.CreateAudioSource();
			loop.loop = true;
			loop.clip = loopSound;
			loop.Play();

			sfx = Managers.AudioManager.CreateAudioSource();

			// Set Up World, Player, and Items
			map = new Map();
			bowl = new Item(10f,5f,0f,5f,5f,5f);
			ingredient_1 = new Item(35f,10f,0f,5f,5f,2.5f);
			ingredient_2 = new Item(35f,35f,0f,5f,5f,2.5f);
			ingredient_3 = new Item(10f,35f,0f,5f,5f,2.5f);

			player = new Item(10f,25f,0f,5f,5f,15f);
			player.va = 30f*(0.0174532925199f);

			// Create Screen Images
			IScreen = new Image[rays];
			ScreenCast(true);

			// Create Images for items
			GameObject newImageObjectb = new GameObject("bowl");
			newImageObjectb.transform.SetParent(parent.transform, false);
			Image newImageb = newImageObjectb.AddComponent<Image>();
			bowl.img = newImageb;

			GameObject newImageObject1 = new GameObject("ing1");
			newImageObject1.transform.SetParent(parent.transform, false);
			Image newImage1 = newImageObject1.AddComponent<Image>();
			ingredient_1.img = newImage1;

			GameObject newImageObject2 = new GameObject("ing2");
			newImageObject2.transform.SetParent(parent.transform, false);
			Image newImage2 = newImageObject2.AddComponent<Image>();
			ingredient_2.img = newImage2;

			GameObject newImageObject3 = new GameObject("ing3");
			newImageObject3.transform.SetParent(parent.transform, false);
			Image newImage3 = newImageObject3.AddComponent<Image>();
			ingredient_3.img = newImage3;

			bowl.img.rectTransform.sizeDelta = new Vector2(0, 0);
			bowl.img.transform.position = new Vector3(-10,-10,0);
			ingredient_1.img.rectTransform.sizeDelta = new Vector2(0, 0);
			ingredient_1.img.transform.position = new Vector3(-10,-10,0);
			ingredient_2.img.rectTransform.sizeDelta = new Vector2(0, 0);
			ingredient_2.img.transform.position = new Vector3(-10,-10,0);
			ingredient_3.img.rectTransform.sizeDelta = new Vector2(0, 0);
			ingredient_3.img.transform.position = new Vector3(-10,-10,0);

			// Create Text Object
			GameObject newUitextObj = new GameObject("text");
			newUitextObj.transform.SetParent(parent.transform, false);
			newUitext = newUitextObj.AddComponent<TextMeshProUGUI>();
			newUitext.rectTransform.sizeDelta = new Vector2((Screen.width/2), 50f);
			newUitext.transform.position = new Vector3((Screen.width/3),Screen.height - 35f,0);
			ScreenCast(false);
		}

		private void Update(){
			if(Input.GetAxis("Horizontal") > 0){
				LookPlayer(1);
			}else{
				if(Input.GetAxis("Horizontal") < 0){
					LookPlayer(-1);
				}
			}

			if(Input.GetAxis("Vertical") > 0){
				MovePlayer(1);
			}else{
				if(Input.GetAxis("Vertical") < 0){
					MovePlayer(-1);
				}
			}

			string d1 = "";
			string d2 = "";
			string d3 = "";

			if(!D1){
				d1 = "1";
			}

			if(!D2){
				d2 = "2";
			}

			if(!D3){
				d3 = "3";
			}

			newUitext.text = $"Find Ingredients: {d1} {d2} {d3}\nTime: {((int)(timer*10))/10.0f}";

			if(!DB){
				AudioSource win = Managers.AudioManager.CreateAudioSource();
				win.PlayOneShot(winSound);

				Managers.MinigamesManager.DeclareCurrentMinigameWon();
				Managers.MinigamesManager.EndCurrentMinigame(1f);
				this.enabled = false;
			}

			timer = timer - Time.deltaTime;

			if(timer <= 0){
				Managers.MinigamesManager.DeclareCurrentMinigameLost();
				Managers.MinigamesManager.EndCurrentMinigame(1f);
				this.enabled = false;
			}
		}
	}
}
