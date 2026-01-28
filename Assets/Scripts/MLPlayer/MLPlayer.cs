using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Learned
{
	public string name;
	public string description;
}

public class MLPlayer : MonoBehaviour
{
	public static MLPlayer instance { get; set; }
    public float movementSpeed;

	public float detectionDistance = 3f;
	[UnityEngine.Range(0, 180)]
	public float detectionAngle = 120f;
	//public LayerMask detectionLayer;

	[Header("Message")]
	[TextArea(1,10)]public string[] ideaText;
	public TextMeshProUGUI message;

	[Header("Learned")]
	public List<Learned> learnedList;

	public UnityEvent<GameObject> detectedEvent;

	private Rigidbody rigidbody;
	private Coroutine co_ShowMessage;
	private bool fridge;

	private void Awake()
	{
		instance = this;
	}

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
		fridge = false;
		learnedList = new List<Learned>();
		rigidbody = GetComponent<Rigidbody>();
    }

	// Update is called once per frame

	private void LateUpdate()
	{
		if (message != null)
		{
			message.transform.LookAt(Camera.main.transform.position);
			Vector3 rot = message.transform.eulerAngles;
			rot.y -= 180f;
			message.transform.eulerAngles = rot;
		}
	}

	void Update()
    {
		
		Detect();

		if (!fridge)
		{
			rigidbody.MovePosition(rigidbody.transform.position + transform.TransformDirection(Vector3.forward) * movementSpeed * Time.deltaTime);
		}
	}

	void Detect()
	{
		Collider[] hits = Physics.OverlapSphere(
			transform.position,
			detectionDistance);
		foreach (Collider hit in hits)
		{
			Vector3 dirToTarget = (hit.transform.position - transform.position).normalized;
			float angle = Vector3.Angle(transform.forward, dirToTarget);
			if (angle <= detectionAngle / 2f)
			{
				if (hit.tag != "Player")
				{
					detectedEvent?.Invoke(hit.gameObject);
				}
				/*if (hit.GetComponent<Collider>().CompareTag("Wall"))
				{
					ShowingMessage("");
					transform.Rotate(0f, 180f, 0f);
				}*/
			}
		}
	}
	void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(transform.position, detectionDistance);
		Vector3 leftDir = Quaternion.Euler(0, -detectionAngle / 2f, 0) * transform.forward;
		Vector3 rightDir = Quaternion.Euler(0, detectionAngle / 2f, 0) * transform.forward;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(transform.position, transform.position + leftDir * detectionDistance);
		Gizmos.DrawLine(transform.position, transform.position + rightDir * detectionDistance);
	}

	public void StopShowingMessage()
	{
		if (co_ShowMessage != null) { StopCoroutine(co_ShowMessage); }
		message.text = "";
	}

	public void ShowingMessage(string s, bool reset,string description = "")
	{
		if (co_ShowMessage != null) { StopCoroutine(co_ShowMessage); }
		co_ShowMessage = StartCoroutine(ShowMessage(s, reset, description));
	}

	IEnumerator ShowMessage(string s,bool reset, string description = "")
	{
		if (!reset)
		{
			fridge = true;
		}
		if (description != "")
		{
			message.text = $"Its a {s}. \n {description}";
		}
		else
		{
			message.text = s;
		}
		yield return new WaitForSeconds(3f);
		message.text = "";
		if (!reset)
		{
			fridge = false;
		}
		if (reset)
		{
			Vector3 backPos = transform.position - transform.forward * (detectionDistance + 2f);
			transform.position = backPos;
			fridge = false;
			Debug.Log("reset: " + reset);
		}
	}

	public bool IsKnowledge(string text)
	{
		if(learnedList.Count > 0)
		{
			if(learnedList.Any(data => data.name == text))
			{
				return true;
			}
		}
		return false;
	}

	public void KnowledgeUpdate(string text, string description)
	{
		if (learnedList == null)
		{
			learnedList = new List<Learned>();
		}
		if (learnedList.Count > 0)
		{
			if (learnedList.Any(data => data.name != text))
			{
				learnedList.Add(new Learned
				{
					name = text,
					description = description
				});
			}
		}
		else
		{
			learnedList.Add(new Learned
			{
				name = text,
				description = description
			});
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if(collision.collider != null)
		{
			if (collision.collider.gameObject.GetComponent<Indenty>())
			{
				fridge = true;
				KnowledgeUpdate(collision.collider.gameObject.GetComponent<Indenty>().tagName, collision.collider.gameObject.GetComponent<Indenty>().description);
				ShowingMessage(ideaText[Random.Range(0, ideaText.Length - 1)],true);
			}
		}
	}


}
