using UnityEngine;

public class Building : MonoBehaviour
{
    [Header("Building Placement")]
    public bool placed;
    public bool canBePlaced;
    public bool prePlaced;
    private int gridSnap;
    private Vector2 trueMousePos;
    private GameController gameController;

    [Header("Building Stats")]
    public int cost;
    public float enviroscore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (prePlaced == false)
        {
            placed = false;
            canBePlaced = true;
        }
        else
        {
            placed = true;
            canBePlaced = false;
        }
        gameController = GameObject.Find("GameController").GetComponent<GameController>();
        gridSnap = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (canBePlaced == true && placed == false)
        {
            this.GetComponent<SpriteRenderer>().color = Color.green;
        }
        else if (canBePlaced == false && placed == false)
        {
            this.GetComponent<SpriteRenderer>().color = Color.red;
        }

        if (placed == false)
        {
            trueMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector2 (Mathf.Round(trueMousePos.x / gridSnap) * gridSnap, Mathf.Round(trueMousePos.y / gridSnap) * gridSnap);
            if (Input.GetMouseButtonDown(0))
            {
                if (canBePlaced == true)
                {
                    placed = true;
                    this.GetComponent<SpriteRenderer>().color = Color.white;
                    gameController.uiPause = false;
                    gameController.enviroscoreGain += enviroscore;
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Building"))
        {
            canBePlaced = false;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Building"))
        {
            canBePlaced = true;
        }
    }
}
