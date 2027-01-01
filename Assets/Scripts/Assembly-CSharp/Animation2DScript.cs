using UnityEngine;

public class Animation2DScript : MonoBehaviour
{
	// 0xfb89c
	public float frameRate = 0.02f;

	protected int currentIndex;

	public Texture2D[] textures;

	public string texturePropertyName = "_MainTex";

	protected float deltaTime;

	// 0xfb8fc
	private void Start()
	{
	}

	// 0xfb928
	private void Update()
	{
		deltaTime += Time.deltaTime;
		if (deltaTime > frameRate)
		{
			deltaTime = 0f;
			currentIndex++;
			if (currentIndex >= textures.Length)
			{
				currentIndex = 0;
			}
			GetComponent<Renderer>().material.SetTexture(texturePropertyName, textures[currentIndex]);
		}
	}
}
