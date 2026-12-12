using UnityEngine;

public class interact : MonoBehaviour
{
    [SerializeField]
    MapObject whatObject;

    enum MapObject
    {
        garbage_can,
        bench
    }

    void garbage_can()
    {
        int ilosc_przedmiotow = Random.Range(1, 5);
        for (int i = 0; i < ilosc_przedmiotow; i++)
        {
            int id_przemiotu = Random.Range(1, 100);
            //spawn przedmiot o id
            Debug.Log("spawned item of id: " + id_przemiotu);
        }
    }
    public void Interact()
    {
        switch (whatObject)
        {
            case MapObject.garbage_can:
                garbage_can();
                break;
        }
    }
}