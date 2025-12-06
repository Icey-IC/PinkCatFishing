using UnityEngine;

public class BGAnimation : MonoBehaviour
{
    public GameObject Boat;
    public GameObject FarTree1;
    public GameObject FarTree2;


    int frame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MeshRenderer renderer1 = FarTree1.GetComponent<MeshRenderer>();
        MeshRenderer renderer2 = FarTree2.GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        frame++;
        if (frame == 300)
        {
            Boat.transform.position = new Vector3(Boat.transform.position.x, Boat.transform.position.y + 0.1f, Boat.transform.position.z);
            FarTree2.SetActive(true);
            FarTree1.SetActive(false);

}
if (frame == 600)
        {
            frame = 0;
            Boat.transform.position = new Vector3(Boat.transform.position.x, Boat.transform.position.y - 0.1f, Boat.transform.position.z);
            FarTree1.SetActive(true);
            FarTree2.SetActive(false);

        }
    }
}
