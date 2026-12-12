using UnityEngine;


public class Movement : MonoBehaviour
{
    float move_x;
    float move_y;
    [SerializeField]
    float speed;
    [SerializeField]
    Rigidbody2D player;
    [SerializeField]
    Camera cam;
    private bool moves_to_object;
    GameObject object_to_move_to;
    [SerializeField]
    LayerMask buildingsLayer;

    private void move_to_object(GameObject to_interact)
    {
        float move_to_x = 0;
        float move_to_y = 0;
        if (Mathf.Abs(to_interact.transform.position.x - player.position.x) <= 2 && Mathf.Abs(to_interact.transform.position.y - player.position.y) <= 2)
        {
            moves_to_object = false;
            player.linearVelocity = new Vector2(0, 0);
            to_interact.GetComponent<interact>().Interact();
        }
        // system wykrywania obiektów na œcie¿ce/przepisaæ na path finding
        if(moves_to_object == true)
        {
            if (player.position.x < (to_interact.transform.position.x - 0.1f))
            {
                move_to_x = speed;
            }
            else if (player.position.x > (to_interact.transform.position.x + 0.1f))
            {
                move_to_x = -1 * speed;
            }
            if (player.position.y < (to_interact.transform.position.y - 0.1f))
            {
                move_to_y = speed;
            }
            else if (player.position.y > (to_interact.transform.position.y + 0.1f))
            {
                move_to_y = -1 * speed;
            }
            player.linearVelocity = new Vector2(move_to_x, move_to_y);
        }
    }
    private void interact_with_object_pointed_at()
    {
        Ray mouseray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mouseray.origin, mouseray.direction, 100f, buildingsLayer);
        Debug.DrawRay(mouseray.origin, mouseray.direction * 100f, Color.red);
        
        if (hit && Input.GetMouseButtonDown(0))
        {
            Debug.Log("Wykryto obiekt: " + hit.collider.gameObject.name);
            Debug.Log("Tag obiektu: " + hit.collider.tag);
            if (hit.collider.CompareTag("interactable"))
            {
                moves_to_object = true;
                object_to_move_to = hit.collider.gameObject;
                player.linearVelocity = new Vector2(0, 0);
                move_x = 0;
                move_y = 0;
            }
        }
    }
    void Update()
    {
        interact_with_object_pointed_at();

        if (moves_to_object == true && move_x == 0 && move_y == 0)
        {
            move_to_object(object_to_move_to);
        }
        if(moves_to_object == false)
        {
            move_x = Input.GetAxis("Horizontal") * speed;
            move_y = Input.GetAxis("Vertical") * speed;
            player.linearVelocity = new Vector2(move_x, move_y);
        }
    }
}
