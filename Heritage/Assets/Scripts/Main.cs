using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Main : MonoBehaviour
{
    private Heritage pawnShop;
    private Budget userBudget;

    public float money = 50000f;

    private void Start()
    {
        Antique ring = new Antique("Gold Ring", 4, 1500f);
        Antique collar = new Antique("Pearl Collar", 19, 800f);
        Antique dress = new Antique("Royalty Dress", 1, 65000f);

        List<Antique> antiques = new List<Antique> { ring, collar, dress };

        pawnShop = new Heritage(antiques);

        userBudget = new Budget(money);

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            Debug.Log(pawnShop.BuyItem(0, userBudget));
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log(pawnShop.BuyItem(0, userBudget));
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Debug.Log(pawnShop.BuyItem(0, userBudget));
        }
    }

}
