using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryManager : MonoBehaviour
{
    // public static readonly List<String> collectedFruits = new List<String>();
    static public int fruitsCollected = 0;
    private float health;
    public float startHealth;

    public TextMeshProUGUI fruitDisplay;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Update is called once per frame
    void Update()
    {
        health = startHealth;
        fruitDisplay.text = fruitsCollected.ToString();

    

    }
    public void PlayerTakesDamage(float damageAmount)
    {
        health -= damageAmount;

        if(health <= 0f)
        {
            Death();
        }
    }
    void Death()
    {
        SceneManager.LoadScene("Menu");
    }
}
