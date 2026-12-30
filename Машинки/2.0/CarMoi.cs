using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarMod
{
	public class CarMod : MonoBehaviour
	{
		public static void Main()
		{

		ModAPI.Register(
	 new Modification()
	 {
		OriginalItem = ModAPI.FindSpawnable("Car"),
		NameOverride = "Lamborghini Aventador",
		NameToOrderByOverride = "!",
		DescriptionOverride = "730 horsepower... <color=yellow>WAAAAAAA",
		CategoryOverride = ModAPI.FindCategory("Vehicles"),
		ThumbnailOverride = ModAPI.LoadSprite("Cars/Lamborghini/Aventador S/Thumb.png"),
		AfterSpawn = (Instance) =>
		{
		        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
			Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Lamborghini/Aventador S/Boby.png"),
                                };
			Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Lamborghini/Aventador S/Door.png"),
                                };
			Instance.transform.Find("BackDoor").gameObject.SetActive(false);
			Instance.transform.Find("Bonnet").gameObject.SetActive(false);
			Instance.transform.Find("Boot").gameObject.SetActive(false);
			                         
			Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Aventador S/wheel.png", 1f);
            Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Aventador S/wheel.png", 1f);

			foreach (var wheel in Instance.transform.Find("Body").GetComponents<WheelJoint2D>())
			{
				if (wheel.connectedBody.gameObject.name == "Wheel1")
				{
					wheel.anchor = new Vector2(-2.001f, -0.8f);
				}
				else
				{
					wheel.anchor = new Vector2(2.2f, -0.8f);
				}
			}		
			
						Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Aventador S/Background.png");
						
                        Instance.transform.Find("Engine").transform.localPosition = new Vector2(2f, -0.46f);
			   }
		    }
	     );

		ModAPI.Register(
	 new Modification()
	 {
		OriginalItem = ModAPI.FindSpawnable("Car"),
		NameOverride = "Lamborghini Huracan EVO",
		NameToOrderByOverride = "!",
		DescriptionOverride = "630 horsepower... <color=yellow>WAAAAAAA",
		CategoryOverride = ModAPI.FindCategory("Vehicles"),
		ThumbnailOverride = ModAPI.LoadSprite("Cars/Lamborghini/Huracan EVO/Thumb.png"),
		AfterSpawn = (Instance) =>
		{
		        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
			Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Lamborghini/Huracan EVO/Boby.png"),
                                };
			Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Lamborghini/Huracan EVO/Door.png"),
                                };
			Instance.transform.Find("BackDoor").gameObject.SetActive(false);
			Instance.transform.Find("Bonnet").gameObject.SetActive(false);
			Instance.transform.Find("Boot").gameObject.SetActive(false);

			Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Huracan EVO/wheel.png", 1f);
            Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Huracan EVO/wheel.png", 1f);                   
                        
						Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Huracan EVO/Background.png");
						
                        Instance.transform.Find("Engine").transform.localPosition = new Vector2(2f, -0.46f);
			   }
		    }
	     );

		ModAPI.Register(
	 new Modification()
	 {
		OriginalItem = ModAPI.FindSpawnable("Car"),
		NameOverride = "Lamborghini Countach",
		NameToOrderByOverride = "!",
		DescriptionOverride = "630 horsepower... <color=yellow>WAAAAAAA",
		CategoryOverride = ModAPI.FindCategory("Vehicles"),
		ThumbnailOverride = ModAPI.LoadSprite("Cars/Lamborghini/Countach/Thumb.png"),
		AfterSpawn = (Instance) =>
		{
		        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
			Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Lamborghini/Countach/Boby.png"),
                                };
			Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Lamborghini/Countach/Door.png"),
                                };
			Instance.transform.Find("BackDoor").gameObject.SetActive(false);
			Instance.transform.Find("Bonnet").gameObject.SetActive(false);
			Instance.transform.Find("Boot").gameObject.SetActive(false);

			Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Countach/wheel.png", 1f);
            Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Countach/wheel.png", 1f);                   				

						Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Lamborghini/Countach/Background.png");
						
                        Instance.transform.Find("Engine").transform.localPosition = new Vector2(2f, -0.46f);
			   }
		    }
	     );

		ModAPI.Register(
	 new Modification()
	 {
		OriginalItem = ModAPI.FindSpawnable("Car"),
		NameOverride = "Banana Car",
		NameToOrderByOverride = "!",
		DescriptionOverride = "000 horsepower... <color=yellow>WAAAAAAA",
		CategoryOverride = ModAPI.FindCategory("Vehicles"),
		ThumbnailOverride = ModAPI.LoadSprite("Cars/Funny/Banana/Thumb.png"),
		AfterSpawn = (Instance) =>
		{
		        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
			Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Funny/Banana/Boby.png"),
                                };
			Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Funny/Banana/Door.png"),
                                };
            Instance.transform.Find("BackDoor").gameObject.SetActive(false);
            Instance.transform.Find("Bonnet").gameObject.SetActive(false);
            Instance.transform.Find("Boot").gameObject.SetActive(false);

            Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Funny/Banana/wheel1.png", 1f);
            Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Funny/Banana/wheel.png", 1f);                   
                        
						Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Funny/Banana/Background.png");
						
                        Instance.transform.Find("Engine").transform.localPosition = new Vector2(1.5f, -0.265f);
                        Instance.transform.Find("Gastank").transform.localPosition = new Vector2(-1.4f, -0.36f);
			   }
		    }
	     );

		ModAPI.Register(
	 new Modification()
	 {
		OriginalItem = ModAPI.FindSpawnable("Car"),
		NameOverride = "Suki's Honda S2000",
		NameToOrderByOverride = "!",
		DescriptionOverride = "350 horsepower... <color=yellow>WAAAAAAA",
		CategoryOverride = ModAPI.FindCategory("Vehicles"),
		ThumbnailOverride = ModAPI.LoadSprite("Cars/FaF/Honda/S2000/Thumb.png"),
		AfterSpawn = (Instance) =>
		{
		        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
			Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/FaF/Honda/S2000/Boby.png"),
                                };
			Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/FaF/Honda/S2000/Door.png"),
                                };
            Instance.transform.Find("BackDoor").gameObject.SetActive(false);
            Instance.transform.Find("Bonnet").gameObject.SetActive(false);
            Instance.transform.Find("Boot").gameObject.SetActive(false);

            Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/FaF/Honda/S2000/wheel.png", 1f);
            Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/FaF/Honda/S2000/wheel.png", 1f);                   
                     
			foreach (var wheel in Instance.transform.Find("Body").GetComponents<WheelJoint2D>())
			{
				if (wheel.connectedBody.gameObject.name == "Wheel1")
				{
					wheel.anchor = new Vector2(-2.00046f, -0.78f);
				}
				else
				{
					wheel.anchor = new Vector2(2.236f, -0.78f);
				}
			}				

						Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/FaF/Honda/S2000/Background.png");
						
                        Instance.transform.Find("Engine").transform.localPosition = new Vector2(2f, -0.46f);
			   }
		    }
	     );

		ModAPI.Register(
	 new Modification()
	 {
		OriginalItem = ModAPI.FindSpawnable("Car"),
		NameOverride = "Brian O'Conner's Mitsubishi Eclipse",
		NameToOrderByOverride = "!",
		DescriptionOverride = "210 horsepower... <color=yellow>WAAAAAAA",
		CategoryOverride = ModAPI.FindCategory("Vehicles"),
		ThumbnailOverride = ModAPI.LoadSprite("Cars/FaF/Mitsubishi/Eclipse/Thumb.png"),
		AfterSpawn = (Instance) =>
		{
		        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
			Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/FaF/Mitsubishi/Eclipse/Boby.png"),
                                };
			Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/FaF/Mitsubishi/Eclipse/Door.png"),
                                };
            Instance.transform.Find("BackDoor").gameObject.SetActive(false);
            Instance.transform.Find("Bonnet").gameObject.SetActive(false);
            Instance.transform.Find("Boot").gameObject.SetActive(false);

            Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/FaF/Mitsubishi/Eclipse/wheel.png", 1f);
            Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/FaF/Mitsubishi/Eclipse/wheel.png", 1f);                   
                        
			foreach (var wheel in Instance.transform.Find("Body").GetComponents<WheelJoint2D>())
			{
				if (wheel.connectedBody.gameObject.name == "Wheel1")
				{
					wheel.anchor = new Vector2(-2.00046f, -0.78f);
				}
				else
				{
					wheel.anchor = new Vector2(2.15f, -0.78f);
				}
			}	

						Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/FaF/Mitsubishi/Eclipse/Background.png");
						
                        Instance.transform.Find("Engine").transform.localPosition = new Vector2(2f, -0.46f);
			   }
		    }
	     ); 

		ModAPI.Register(
	 new Modification()
	 {
		OriginalItem = ModAPI.FindSpawnable("Car"),
		NameOverride = "Bugatti Veyron",
		NameToOrderByOverride = "!",
		DescriptionOverride = "1,200 horsepower... <color=yellow>WAAAAAAA",
		CategoryOverride = ModAPI.FindCategory("Vehicles"),
		ThumbnailOverride = ModAPI.LoadSprite("Cars/Bugatti/Veyron/Thumb.png"),
		AfterSpawn = (Instance) =>
		{
		        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
			Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Bugatti/Veyron/Boby.png"),
                                };
			Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Bugatti/Veyron/Door.png"),
                                };
            Instance.transform.Find("BackDoor").gameObject.SetActive(false);
            Instance.transform.Find("Bonnet").gameObject.SetActive(false);
            Instance.transform.Find("Boot").gameObject.SetActive(false);

            Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Bugatti/Veyron/wheel.png", 1f);
            Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Bugatti/Veyron/wheel.png", 1f);                   
                  
			foreach (var wheel in Instance.transform.Find("Body").GetComponents<WheelJoint2D>())
			{
				if (wheel.connectedBody.gameObject.name == "Wheel1")
				{
					wheel.anchor = new Vector2(-2.00046f, -0.78f);
				}
				else
				{
					wheel.anchor = new Vector2(2.249f, -0.78f);
				}
			}				

						Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Bugatti/Veyron/Background.png");
						
                        Instance.transform.Find("Engine").transform.localPosition = new Vector2(2f, -0.46f);
			   }
		    }
	     );

		ModAPI.Register(
	 new Modification()
	 {
		OriginalItem = ModAPI.FindSpawnable("Car"),
		NameOverride = "Ford Mustang Boss 429",
		NameToOrderByOverride = "!",
		DescriptionOverride = "280 horsepower... <color=yellow>WAAAAAAA",
		CategoryOverride = ModAPI.FindCategory("Vehicles"),
		ThumbnailOverride = ModAPI.LoadSprite("Cars/Ford/Mustang Boss 429/Thumb.png"),
		AfterSpawn = (Instance) =>
		{
		        Destroy(Instance.GetComponentInChildren<RandomCarTextureBehaviour>());
			Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Ford/Mustang Boss 429/Boby.png"),
                                };
			Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                {
                                    ModAPI.LoadSprite("Cars/Ford/Mustang Boss 429/Door.png"),
                                };
			Instance.transform.Find("BackDoor").gameObject.SetActive(false);
			Instance.transform.Find("Bonnet").gameObject.SetActive(false);
			Instance.transform.Find("Boot").gameObject.SetActive(false);

			Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Ford/Mustang Boss 429/wheel.png", 1f);
            Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Ford/Mustang Boss 429/wheel.png", 1f);                   
                        
			foreach (var wheel in Instance.transform.Find("Body").GetComponents<WheelJoint2D>())
			{
				if (wheel.connectedBody.gameObject.name == "Wheel1")
				{
					wheel.anchor = new Vector2(-2.00045f, -0.78f);
				}
				else
				{
					wheel.anchor = new Vector2(2.458f, -0.78f);
				}
			}

						Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Cars/Ford/Mustang Boss 429/Background.png");
						
                        Instance.transform.Find("Engine").transform.localPosition = new Vector2(2f, -0.46f);
			   }
		    }
	     );
	  }
   }
}
