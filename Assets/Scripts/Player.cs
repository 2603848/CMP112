using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public class Player : MonoBehaviour
{
    static int Money = 0;

    public static void AddMoney(int amt)
    {
        Money += amt;
    }
    static bool CanPay(int amt)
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
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
