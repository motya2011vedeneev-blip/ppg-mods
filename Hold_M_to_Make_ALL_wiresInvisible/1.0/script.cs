using UnityEngine;

namespace Mod
{
	public class Mod
	{
		public static void Main()
		{
			ModAPI.OnWireCreated += (o, e) =>
			{
				if (Input.GetKey(KeyCode.M))
				{
					const float invisibleThickness = 0f;
					e.WireWidth = invisibleThickness;
					e.SetThickness(invisibleThickness);
				}

				if (Input.GetKey(KeyCode.K))
				{
					var c = e.WireColor;
					c.a = 0f;
					e.SetColor(c);
				}
			};

			ModAPI.OnPinCreated += (o, e) =>
			{
				if (Input.GetKey(KeyCode.M))
				{
					e.PinSpritePath = string.Empty;

					if (e.SpriteRenderer)
						e.SpriteRenderer.sprite = null;
				}

			};
		}
	}
}
