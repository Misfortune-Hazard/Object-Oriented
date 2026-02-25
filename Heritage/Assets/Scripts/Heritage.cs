using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heritage
{

    private List<Antique> antique;
    
    public Heritage (List<Antique> antiques)
    {
        this.antique = antiques;
    }

    public string BuyItem(int index, Budget budget)
    {
        if (index < 0 || index >= this.antique.Count) return "Invalid Index";

        Antique product = antique[index];

        if (!product.Availability())
        {
            return product.GetName() + " sold out.";
        }

        if (!budget.PuttingMoney(product.GetPrice()))
        {
            return "Not enough money.";
        }

        product.NoMore();
        budget.PuttingMoney(product.GetPrice());

        return product.GetName() + " bought for " + product.GetPrice() + ". Remaining money: " + budget.GetBalance();
    }

}
