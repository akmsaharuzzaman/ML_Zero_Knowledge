using UnityEngine;

public class Indenty : MonoBehaviour
{
    public string tagName;
	public string description;
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        this.tag = tagName;
        if (MLPlayer.instance)
        {
            MLPlayer.instance.detectedEvent.AddListener(Detected);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Detected(GameObject g)
    {
		if (g.GetComponent<Indenty>())
        {
            Indenty i = g.GetComponent<Indenty>();
            if(i.tagName == tagName)
            {
                if (MLPlayer.instance)
                {
                    if (MLPlayer.instance.IsKnowledge(tagName))
                    {
						MLPlayer.instance.GetComponent<Rigidbody>().MoveRotation(Quaternion.Euler(0f,MLPlayer.instance.transform.eulerAngles.y + 180f,0f));
						MLPlayer.instance.ShowingMessage(tag,false,description);
                    }
                }
            }
		}
    }
}
