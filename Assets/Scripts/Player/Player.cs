using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public class Player : MonoBehaviour
{
    static int _Money = 0;

    static int Money { 
        get {
            return _Money; 
        } 
        set { 
            _Money = value; 
            HUD.UpdateMoney(_Money); 
        }
    }

    public static List<Slot> slots;
    public GameObject slotParent;

    public static void AddMoney(int amt)
    {
        Money += amt;
    }
    public static bool CanPay(int amt)
    {
        return (Money >= amt);
    }
    public static bool Pay(int amt)
    {
        if (CanPay(amt))
        {
            Money -= amt;
            return true;
        }
        else
            return false;
    }
    // Start is called before the first frame update
    void Start()
    {
        Money = 0;

        // Gather all the Slots together into a list so we can iterate over them for the shop interface
        slots = new List<Slot>();
        for (int i = 0; i < slotParent.transform.childCount; i++)
        {
            GameObject g = slotParent.transform.GetChild(i).gameObject;
            Slot s = g.GetComponent<Slot>();

            if (s != null)
            {
                slots.Add(s);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
}
