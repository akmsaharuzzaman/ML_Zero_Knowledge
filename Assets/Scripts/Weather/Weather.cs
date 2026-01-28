using UnityEngine;

public class Weather : MonoBehaviour
{
	public Light sun;
	public bool realtime = true;
	public float realTimeDayLength = 86400f;
	public float dayNightSpeed = 10f;
	[Range(0f, 1f)]
	public float timeOfDay;

	void Update()
	{
		UpdateTime();
		RotateSun();
	}

	void UpdateTime()
	{
		if (realtime)
		{
			timeOfDay += Time.deltaTime / realTimeDayLength;
		}
		else
		{
			timeOfDay += Time.deltaTime * dayNightSpeed / 360f;
		}

		if (timeOfDay >= 1f)
			timeOfDay = 0f;
	}

	void RotateSun()
	{
		float sunAngle = (timeOfDay * 360f) - 90f;
		sun.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);
	}
}
